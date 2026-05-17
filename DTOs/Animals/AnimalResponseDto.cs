namespace smartElevage_api.DTOs.Animals;

public record AnimalResponseDto(
    Guid Id,
    string Species,
    string? Name,
    string? Breed,
    int? AgeMonths,
    decimal? WeightKg,
    string? Gender,
    string City,
    decimal Price,
    string Status,
    string? Description,
    string FarmerName,
    string? QrCodeUrl,
    List<string> PhotoUrls,
    DateTime CreatedAt
);