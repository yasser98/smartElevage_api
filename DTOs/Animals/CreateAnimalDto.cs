namespace smartElevage_api.DTOs.Animals;

public record CreateAnimalDto(
    string Species,
    string? Name,
    string? Breed,
    int? AgeMonths,
    decimal? WeightKg,
    string? Gender,
    string City,
    decimal Price,
    string? Description
);