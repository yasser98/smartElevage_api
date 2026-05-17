using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using smartElevage_api.Data;
using smartElevage_api.DTOs.Chat;
using smartElevage_api.Entities;

namespace smartElevage_api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ConversationsController(AppDbContext db) : ControllerBase
{
    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    // GET /api/conversations — list all conversations for current user
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var userId = CurrentUserId;

        var conversations = await db.Conversations
            .Include(c => c.Animal)
            .Include(c => c.Farmer)
            .Include(c => c.Buyer)
            .Include(c => c.Messages)
            .Where(c => c.FarmerId == userId || c.BuyerId == userId)
            .OrderByDescending(c => c.LastMessageAt)
            .ToListAsync();

        var result = conversations.Select(c =>
        {
            var isFarmer = c.FarmerId == userId;
            var otherParty = isFarmer ? c.Buyer : c.Farmer;
            var lastMsg = c.Messages.OrderByDescending(m => m.SentAt).FirstOrDefault();
            var unread = c.Messages.Count(m => m.SenderId != userId && !m.IsRead);

            return new ConversationResponseDto(
                c.Id,
                c.AnimalId,
                c.Animal?.Name ?? c.Animal?.Species ?? "",
                otherParty?.FullName ?? "",
                lastMsg?.Content,
                c.LastMessageAt,
                unread);
        });

        return Ok(result);
    }

    // GET /api/conversations/{id}/messages
    [HttpGet("{id:guid}/messages")]
    public async Task<IActionResult> GetMessages(Guid id)
    {
        var userId = CurrentUserId;

        var conversation = await db.Conversations
            .FirstOrDefaultAsync(c => c.Id == id &&
                (c.FarmerId == userId || c.BuyerId == userId));

        if (conversation is null) return NotFound();

        var messages = await db.Messages
            .Include(m => m.Sender)
            .Where(m => m.ConversationId == id)
            .OrderBy(m => m.SentAt)
            .Select(m => new MessageResponseDto(
                m.Id,
                m.ConversationId,
                m.SenderId,
                m.Sender.FullName,
                m.Content,
                m.IsRead,
                m.SentAt))
            .ToListAsync();

        return Ok(messages);
    }

    // POST /api/conversations — buyer starts a conversation about an animal
    [HttpPost]
    [Authorize(Roles = "buyer")]
    public async Task<IActionResult> StartConversation([FromBody] Guid animalId)
    {
        var buyerId = CurrentUserId;

        var animal = await db.Animals.FindAsync(animalId);
        if (animal is null) return NotFound();

        // return existing conversation if one already exists
        var existing = await db.Conversations.FirstOrDefaultAsync(
            c => c.AnimalId == animalId && c.BuyerId == buyerId);

        if (existing is not null)
            return Ok(new { conversationId = existing.Id });

        var conversation = new Conversation
        {
            Id = Guid.NewGuid(),
            AnimalId = animalId,
            FarmerId = animal.FarmerId,
            BuyerId = buyerId,
            LastMessageAt = DateTime.UtcNow
        };

        db.Conversations.Add(conversation);
        await db.SaveChangesAsync();

        return Ok(new { conversationId = conversation.Id });
    }
}