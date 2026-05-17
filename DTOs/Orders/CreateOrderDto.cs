namespace smartElevage_api.DTOs.Orders;

public record CreateOrderDto(
    Guid AnimalId,
    string PaymentMethod,    // "cmi" | "stripe" | "cash"
    DateOnly DeliveryDate,
    string? DeliveryTimeSlot, // e.g. "09:00-12:00"
    string DeliveryAddress
);