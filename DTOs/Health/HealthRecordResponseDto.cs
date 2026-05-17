namespace smartElevage_api.DTOs.Health;

public record HealthRecordResponseDto(
    Guid Id,
    Guid AnimalId,
    string RecordType,
    string Title,
    string? Notes,
    DateOnly RecordDate,
    DateOnly? NextDueDate
);