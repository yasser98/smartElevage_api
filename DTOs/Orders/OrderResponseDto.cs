namespace smartElevage_api.DTOs.Orders;

public record OrderResponseDto(
    Guid Id,
    Guid AnimalId,
    string AnimalName,
    string AnimalSpecies,
    string FarmerName,
    string BuyerName,
    decimal Amount,
    string Status,
    string PaymentMethod,
    string PaymentStatus,
    DateTime OrderedAt,
    DeliveryDto? Delivery
);

public record DeliveryDto(
    Guid Id,
    DateOnly ScheduledDate,
    string? TimeSlot,
    string Address,
    string Status
);