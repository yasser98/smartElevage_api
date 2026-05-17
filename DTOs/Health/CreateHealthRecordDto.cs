namespace smartElevage_api.DTOs.Health;

public record CreateHealthRecordDto(
    Guid AnimalId,
    string RecordType,      // "vaccine" | "treatment" | "checkup" | "other"
    string Title,
    string? Notes,
    DateOnly RecordDate,
    DateOnly? NextDueDate
);