namespace smartElevage_api.DTOs.Chat;

public record ConversationResponseDto(
    Guid Id,
    Guid AnimalId,
    string AnimalName,
    string OtherPartyName,
    string? LastMessage,
    DateTime? LastMessageAt,
    int UnreadCount
);