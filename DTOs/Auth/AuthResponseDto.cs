// DTOs/Auth/AuthResponseDto.cs
namespace smartElevage_api.DTOs.Auth;

public record AuthResponseDto(
    string Token,
    string Role,
    string FullName,
    Guid UserId
);