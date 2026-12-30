using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using tourismplaces.Dtos;
using tourismplaces.Services;

namespace tourismplaces.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(AuthService authService, IConfiguration configuration) : ControllerBase
{
    [HttpPost("register/user")]
    [ProducesResponseType<AuthResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> RegisterUser(RegisterRequest request, CancellationToken cancellationToken)
    {
        var response = await authService.RegisterAsync(request, "User", cancellationToken);
        return response is null ? Conflict(new ProblemDetails { Title = "Username or email is already registered." }) : StatusCode(StatusCodes.Status201Created, response);
    }

    [HttpPost("register/admin")]
    [ProducesResponseType<AuthResponse>(StatusCodes.Status201Created)]
    public async Task<IActionResult> RegisterAdmin(AdminRegisterRequest request, CancellationToken cancellationToken)
    {
        var expected = configuration["Authentication:AdminRegistrationCode"]
            ?? throw new InvalidOperationException("Admin registration code is missing from backend configuration.");
        var providedBytes = Encoding.UTF8.GetBytes(request.AdminCode);
        var expectedBytes = Encoding.UTF8.GetBytes(expected);
        if (providedBytes.Length != expectedBytes.Length || !CryptographicOperations.FixedTimeEquals(providedBytes, expectedBytes))
        {
            return Unauthorized(new ProblemDetails { Title = "Invalid admin registration code." });
        }

        var response = await authService.RegisterAsync(request, "Admin", cancellationToken);
        return response is null ? Conflict(new ProblemDetails { Title = "Username or email is already registered." }) : StatusCode(StatusCodes.Status201Created, response);
    }

    [HttpPost("login/user")]
    [ProducesResponseType<AuthResponse>(StatusCodes.Status200OK)]
    public async Task<IActionResult> LoginUser(LoginRequest request, CancellationToken cancellationToken)
    {
        var response = await authService.LoginAsync(request, "User", cancellationToken);
        return response is null ? Unauthorized(new ProblemDetails { Title = "Invalid username or password." }) : Ok(response);
    }

    [HttpPost("login/admin")]
    [ProducesResponseType<AuthResponse>(StatusCodes.Status200OK)]
    public async Task<IActionResult> LoginAdmin(LoginRequest request, CancellationToken cancellationToken)
    {
        var response = await authService.LoginAsync(request, "Admin", cancellationToken);
        return response is null ? Unauthorized(new ProblemDetails { Title = "Invalid username or password." }) : Ok(response);
    }
}
