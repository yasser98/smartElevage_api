using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using smartElevage_api.Data;

namespace smartElevage_api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "admin")]
public class AdminController(AppDbContext db) : ControllerBase
{
    // GET /api/admin/stats
    [HttpGet("stats")]
    public async Task<IActionResult> GetStats()
    {
        var totalUsers = await db.Users.CountAsync();
        var totalFarmers = await db.Users.CountAsync(u => u.Role == "farmer");
        var totalBuyers = await db.Users.CountAsync(u => u.Role == "buyer");
        var totalAnimals = await db.Animals.CountAsync();
        var available = await db.Animals.CountAsync(a => a.Status == "available");
        var sold = await db.Animals.CountAsync(a => a.Status == "sold");
        var totalOrders = await db.Orders.CountAsync();
        var pendingOrders = await db.Orders.CountAsync(o => o.Status == "pending");
        var totalRevenue = await db.Orders
            .Where(o => o.Status == "completed")
            .SumAsync(o => (decimal?)o.Amount) ?? 0;

        return Ok(new
        {
            totalUsers,
            totalFarmers,
            totalBuyers,
            totalAnimals,
            available,
            sold,
            totalOrders,
            pendingOrders,
            totalRevenue
        });
    }

    // GET /api/admin/users
    [HttpGet("users")]
    public async Task<IActionResult> GetUsers(
        [FromQuery] string? role,
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var query = db.Users.AsQueryable();

        if (!string.IsNullOrEmpty(role))
            query = query.Where(u => u.Role == role);
        if (!string.IsNullOrEmpty(search))
            query = query.Where(u =>
                u.FullName.ToLower().Contains(search.ToLower()) ||
                u.Email.ToLower().Contains(search.ToLower()));

        var total = await query.CountAsync();
        var users = await query
            .OrderByDescending(u => u.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(u => new {
                u.Id,
                u.Email,
                u.FullName,
                u.Role,
                u.Phone,
                u.City,
                u.IsVerified,
                u.CreatedAt
            })
            .ToListAsync();

        return Ok(new { total, page, pageSize, users });
    }

    // PATCH /api/admin/users/{id}/verify
    [HttpPatch("users/{id:guid}/verify")]
    public async Task<IActionResult> VerifyUser(Guid id)
    {
        var user = await db.Users.FindAsync(id);
        if (user is null) return NotFound();
        user.IsVerified = true;
        await db.SaveChangesAsync();
        return NoContent();
    }

    // PATCH /api/admin/users/{id}/role
    [HttpPatch("users/{id:guid}/role")]
    public async Task<IActionResult> ChangeRole(Guid id, [FromBody] string role)
    {
        var user = await db.Users.FindAsync(id);
        if (user is null) return NotFound();
        if (!new[] { "farmer", "buyer", "admin" }.Contains(role))
            return BadRequest(new { message = "Invalid role." });
        user.Role = role;
        await db.SaveChangesAsync();
        return NoContent();
    }

    // DELETE /api/admin/users/{id}
    [HttpDelete("users/{id:guid}")]
    public async Task<IActionResult> DeleteUser(Guid id)
    {
        var user = await db.Users.FindAsync(id);
        if (user is null) return NotFound();
        db.Users.Remove(user);
        await db.SaveChangesAsync();
        return NoContent();
    }

    // GET /api/admin/animals
    [HttpGet("animals")]
    public async Task<IActionResult> GetAnimals(
        [FromQuery] string? status,
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var query = db.Animals
            .Include(a => a.Farmer)
            .AsQueryable();

        if (!string.IsNullOrEmpty(status))
            query = query.Where(a => a.Status == status);
        if (!string.IsNullOrEmpty(search))
            query = query.Where(a =>
                (a.Name != null && a.Name.ToLower().Contains(search.ToLower())) ||
                a.Species.ToLower().Contains(search.ToLower()) ||
                a.City.ToLower().Contains(search.ToLower()));

        var total = await query.CountAsync();
        var animals = await query
            .OrderByDescending(a => a.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(a => new {
                a.Id,
                a.Name,
                a.Species,
                a.Breed,
                a.City,
                a.Price,
                a.Status,
                a.CreatedAt,
                FarmerName = a.Farmer.FullName,
                FarmerEmail = a.Farmer.Email
            })
            .ToListAsync();

        return Ok(new { total, page, pageSize, animals });
    }

    // DELETE /api/admin/animals/{id}
    [HttpDelete("animals/{id:guid}")]
    public async Task<IActionResult> DeleteAnimal(Guid id)
    {
        var animal = await db.Animals.FindAsync(id);
        if (animal is null) return NotFound();
        db.Animals.Remove(animal);
        await db.SaveChangesAsync();
        return NoContent();
    }

    // GET /api/admin/orders
    [HttpGet("orders")]
    public async Task<IActionResult> GetOrders(
        [FromQuery] string? status,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var query = db.Orders
            .Include(o => o.Animal)
            .Include(o => o.Buyer)
            .Include(o => o.Farmer)
            .AsQueryable();

        if (!string.IsNullOrEmpty(status))
            query = query.Where(o => o.Status == status);

        var total = await query.CountAsync();
        var orders = await query
            .OrderByDescending(o => o.OrderedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(o => new {
                o.Id,
                o.Amount,
                o.Status,
                o.PaymentMethod,
                o.PaymentStatus,
                o.OrderedAt,
                AnimalName = o.Animal.Name ?? o.Animal.Species,
                BuyerName = o.Buyer.FullName,
                FarmerName = o.Farmer.FullName
            })
            .ToListAsync();

        return Ok(new { total, page, pageSize, orders });
    }
}