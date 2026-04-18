using Microsoft.AspNetCore.Mvc;
using minimal.Application.Services;

namespace minimal.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(AuthService authService) : ControllerBase
{
    private readonly AuthService _authService = authService;

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        var token = _authService.Login(request.Email, request.Password);

        return Ok(new { token });
    }
}

public record LoginRequest(string Email, string Password);