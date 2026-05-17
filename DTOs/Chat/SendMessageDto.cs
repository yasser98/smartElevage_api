namespace smartElevage_api.DTOs.Chat;

public record SendMessageDto(
    Guid ConversationId,
    string Content
);