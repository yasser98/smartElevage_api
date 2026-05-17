namespace smartElevage_api.DTOs.Auth;

public record RegisterDto(
    string Email,
    string Password,
    string Role,          // "farmer" or "buyer"
    string FullName,
    string? Phone,
    string? City
);