using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using smartElevage_api.Data;
using smartElevage_api.DTOs.Chat;
using smartElevage_api.Entities;

namespace smartElevage_api.Hubs;

[Authorize]
public class ChatHub(AppDbContext db) : Hub
{
    private Guid CurrentUserId =>
        Guid.Parse(Context.User!.FindFirstValue(ClaimTypes.NameIdentifier)!);

    // called when client joins — subscribe to their conversations
    public override async Task OnConnectedAsync()
    {
        var userId = CurrentUserId;
        var conversationIds = await db.Conversations
            .Where(c => c.FarmerId == userId || c.BuyerId == userId)
            .Select(c => c.Id.ToString())
            .ToListAsync();

        foreach (var id in conversationIds)
            await Groups.AddToGroupAsync(Context.ConnectionId, id);

        await base.OnConnectedAsync();
    }

    // client calls this to send a message
    public async Task SendMessage(SendMessageDto dto)
    {
        var userId = CurrentUserId;

        var conversation = await db.Conversations
            .FirstOrDefaultAsync(c => c.Id == dto.ConversationId &&
                (c.FarmerId == userId || c.BuyerId == userId));

        if (conversation is null) return;

        var sender = await db.Users.FindAsync(userId);

        var message = new Message
        {
            Id = Guid.NewGuid(),
            ConversationId = dto.ConversationId,
            SenderId = userId,
            Content = dto.Content,
            IsRead = false,
            SentAt = DateTime.UtcNow
        };

        conversation.LastMessageAt = message.SentAt;
        db.Messages.Add(message);
        await db.SaveChangesAsync();

        var response = new MessageResponseDto(
            message.Id,
            message.ConversationId,
            message.SenderId,
            sender?.FullName ?? "",
            message.Content,
            message.IsRead,
            message.SentAt);

        // broadcast to everyone in the conversation group
        await Clients.Group(dto.ConversationId.ToString())
            .SendAsync("ReceiveMessage", response);
    }

    // client calls this to mark messages as read
    public async Task MarkAsRead(Guid conversationId)
    {
        var userId = CurrentUserId;

        var unread = await db.Messages
            .Where(m => m.ConversationId == conversationId
                && m.SenderId != userId
                && !m.IsRead)
            .ToListAsync();

        unread.ForEach(m => m.IsRead = true);
        await db.SaveChangesAsync();

        await Clients.Group(conversationId.ToString())
            .SendAsync("MessagesRead", conversationId, userId);
    }
}