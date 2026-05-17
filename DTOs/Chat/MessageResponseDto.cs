namespace smartElevage_api.DTOs.Chat;

public record MessageResponseDto(
    Guid Id,
    Guid ConversationId,
    Guid SenderId,
    string SenderName,
    string Content,
    bool IsRead,
    DateTime SentAt
);