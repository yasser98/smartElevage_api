using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using smartElevage_api.Data;
using smartElevage_api.DTOs.Orders;
using smartElevage_api.Entities;

namespace smartElevage_api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrdersController(AppDbContext db) : ControllerBase
{
    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    // GET /api/orders — buyer sees their orders, farmer sees their sales
    [HttpGet]
    public async Task<IActionResult> GetMyOrders()
    {
        var role = User.FindFirstValue(ClaimTypes.Role);

        var query = db.Orders
            .Include(o => o.Animal)
            .Include(o => o.Buyer)
            .Include(o => o.Farmer)
            .Include(o => o.Delivery)
            .AsQueryable();

        query = role == "farmer"
            ? query.Where(o => o.FarmerId == CurrentUserId)
            : query.Where(o => o.BuyerId == CurrentUserId);

        var orders = await query
            .OrderByDescending(o => o.OrderedAt)
            .Select(o => ToDto(o))
            .ToListAsync();

        return Ok(orders);
    }

    // GET /api/orders/{id}
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var order = await db.Orders
            .Include(o => o.Animal)
            .Include(o => o.Buyer)
            .Include(o => o.Farmer)
            .Include(o => o.Delivery)
            .FirstOrDefaultAsync(o => o.Id == id &&
                (o.BuyerId == CurrentUserId || o.FarmerId == CurrentUserId));

        if (order is null) return NotFound();
        return Ok(ToDto(order));
    }

    // POST /api/orders — buyer creates an order
    [HttpPost]
    [Authorize(Roles = "buyer")]
    public async Task<IActionResult> Create(CreateOrderDto dto)
    {
        var animal = await db.Animals
            .FirstOrDefaultAsync(a => a.Id == dto.AnimalId
                && a.Status == "available");

        if (animal is null)
            return BadRequest(new { message = "Animal not available." });

        if (animal.FarmerId == CurrentUserId)
            return BadRequest(new { message = "You cannot buy your own animal." });

        var order = new Order
        {
            Id = Guid.NewGuid(),
            AnimalId = dto.AnimalId,
            BuyerId = CurrentUserId,
            FarmerId = animal.FarmerId,
            Amount = animal.Price,
            Status = "pending",
            PaymentMethod = dto.PaymentMethod,
            PaymentStatus = "unpaid",
            OrderedAt = DateTime.UtcNow
        };

        // create delivery record
        order.Delivery = new Delivery
        {
            Id = Guid.NewGuid(),
            OrderId = order.Id,
            ScheduledDate = dto.DeliveryDate,
            TimeSlot = dto.DeliveryTimeSlot,
            Address = dto.DeliveryAddress,
            Status = "scheduled"
        };

        // mark animal as reserved
        animal.Status = "reserved";

        db.Orders.Add(order);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById),
            new { id = order.Id }, ToDto(order));
    }

    // PATCH /api/orders/{id}/confirm — farmer confirms the order
    [HttpPatch("{id:guid}/confirm")]
    [Authorize(Roles = "farmer")]
    public async Task<IActionResult> Confirm(Guid id)
    {
        var order = await db.Orders.FirstOrDefaultAsync(
            o => o.Id == id && o.FarmerId == CurrentUserId);

        if (order is null) return NotFound();
        if (order.Status != "pending")
            return BadRequest(new { message = "Order is not pending." });

        order.Status = "confirmed";
        await db.SaveChangesAsync();
        return NoContent();
    }

    // PATCH /api/orders/{id}/complete — farmer marks as completed
    [HttpPatch("{id:guid}/complete")]
    [Authorize(Roles = "farmer")]
    public async Task<IActionResult> Complete(Guid id)
    {
        var order = await db.Orders
            .Include(o => o.Animal)
            .Include(o => o.Delivery)
            .FirstOrDefaultAsync(o => o.Id == id
                && o.FarmerId == CurrentUserId);

        if (order is null) return NotFound();
        if (order.Status != "confirmed")
            return BadRequest(new { message = "Order must be confirmed first." });

        order.Status = "completed";
        order.PaymentStatus = "paid";
        order.Animal.Status = "sold";

        if (order.Delivery != null)
        {
            order.Delivery.Status = "delivered";
            order.Delivery.DeliveredAt = DateTime.UtcNow;
        }

        await db.SaveChangesAsync();
        return NoContent();
    }

    // PATCH /api/orders/{id}/cancel — buyer or farmer can cancel
    [HttpPatch("{id:guid}/cancel")]
    public async Task<IActionResult> Cancel(Guid id)
    {
        var order = await db.Orders
            .Include(o => o.Animal)
            .FirstOrDefaultAsync(o => o.Id == id &&
                (o.BuyerId == CurrentUserId || o.FarmerId == CurrentUserId));

        if (order is null) return NotFound();
        if (order.Status is "completed" or "cancelled")
            return BadRequest(new { message = "Order cannot be cancelled." });

        order.Status = "cancelled";
        order.Animal.Status = "available"; // release the animal back
        await db.SaveChangesAsync();
        return NoContent();
    }

    // PATCH /api/orders/{id}/delivery — update delivery status
    [HttpPatch("{id:guid}/delivery")]
    [Authorize(Roles = "farmer")]
    public async Task<IActionResult> UpdateDelivery(Guid id, [FromBody] string status)
    {
        var order = await db.Orders
            .Include(o => o.Delivery)
            .FirstOrDefaultAsync(o => o.Id == id
                && o.FarmerId == CurrentUserId);

        if (order is null || order.Delivery is null) return NotFound();

        order.Delivery.Status = status;
        if (status == "delivered")
            order.Delivery.DeliveredAt = DateTime.UtcNow;

        await db.SaveChangesAsync();
        return NoContent();
    }

    private static OrderResponseDto ToDto(Order o) => new(
        o.Id,
        o.AnimalId,
        o.Animal?.Name ?? o.Animal?.Species ?? "",
        o.Animal?.Species ?? "",
        o.Farmer?.FullName ?? "",
        o.Buyer?.FullName ?? "",
        o.Amount,
        o.Status,
        o.PaymentMethod ?? "",
        o.PaymentStatus,
        o.OrderedAt,
        o.Delivery is null ? null : new DeliveryDto(
            o.Delivery.Id,
            o.Delivery.ScheduledDate,
            o.Delivery.TimeSlot,
            o.Delivery.Address,
            o.Delivery.Status)
    );
}