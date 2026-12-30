using System.ComponentModel.DataAnnotations;

namespace tourismplaces.Dtos;

public class RegisterRequest
{
    [Required, StringLength(50, MinimumLength = 3)]
    [RegularExpression("^[a-zA-Z0-9_.-]+$")]
    public string Username { get; init; } = string.Empty;

    [Required, EmailAddress, StringLength(254)]
    public string Email { get; init; } = string.Empty;

    [Required, StringLength(128, MinimumLength = 8)]
    public string Password { get; init; } = string.Empty;

    [Required]
    [RegularExpression("^(Male|Female|Other|Prefer not to say)$")]
    public string Gender { get; init; } = string.Empty;
}

public sealed class AdminRegisterRequest : RegisterRequest
{
    [Required]
    public string AdminCode { get; init; } = string.Empty;
}

public sealed class LoginRequest
{
    [Required]
    public string Username { get; init; } = string.Empty;

    [Required]
    public string Password { get; init; } = string.Empty;
}

public sealed record AuthResponse(string AccessToken, DateTime ExpiresAtUtc, string Username, string Role);
