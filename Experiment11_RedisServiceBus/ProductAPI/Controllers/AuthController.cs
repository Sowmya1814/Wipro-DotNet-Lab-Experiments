using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ProductAPI.DTOs;
using ProductAPI.Services;

namespace ProductAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IConfiguration _configuration;
    private readonly JwtTokenService _tokenService;
    private readonly IWebHostEnvironment _environment;

    public AuthController(
        IConfiguration configuration,
        JwtTokenService tokenService,
        IWebHostEnvironment environment)
    {
        _configuration = configuration;
        _tokenService = tokenService;
        _environment = environment;
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public IActionResult Login(LoginDto dto)
    {
        // Demo authentication is development-only.
        if (!_environment.IsDevelopment())
            return NotFound();

        string? role = dto.Username.ToLowerInvariant() switch
        {
            "admin" => "Admin",
            "manager" => "Manager",
            "user" => "User",
            _ => null
        };

        if (role == null)
            return Unauthorized(new
            {
                message = "Invalid credentials"
            });

        var expectedPassword =
            _configuration[$"DemoUsers:{role}"];

        if (string.IsNullOrEmpty(expectedPassword) ||
            dto.Password != expectedPassword)
        {
            return Unauthorized(new
            {
                message = "Invalid credentials"
            });
        }

        var token = _tokenService.GenerateToken(
            dto.Username, role);

        return Ok(new
        {
            message = "Login successful",
            username = dto.Username,
            role = role,
            token = token,
            expiresInMinutes =
                _configuration.GetValue<int>(
                    "Jwt:ExpiryMinutes")
        });
    }
}