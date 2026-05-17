
namespace smartElevage_api.DTOs.Animals;

public record UpdateAnimalDto(
    string? Name,
    string? Breed,
    int? AgeMonths,
    decimal? WeightKg,
    string? Gender,
    string? City,
    decimal? Price,
    string? Description,
    string? Status
);