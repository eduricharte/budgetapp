using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace BudgetApp.Api.Controllers;

public class LoginRequest
{
    public string Password { get; set; } = string.Empty;
}

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IConfiguration _config;

    public AuthController(IConfiguration config) => _config = config;

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        var passwordHash = Environment.GetEnvironmentVariable("APP_PASSWORD_HASH");
        if (string.IsNullOrEmpty(passwordHash))
            return StatusCode(500, new { message = "APP_PASSWORD_HASH no configurado" });

        if (!BCrypt.Net.BCrypt.Verify(request.Password, passwordHash))
            return Unauthorized(new { message = "Contraseña incorrecta" });

        var token = GenerateJwt();
        return Ok(new { token });
    }

    private string GenerateJwt()
    {
        var secret = Environment.GetEnvironmentVariable("JWT_SECRET")
            ?? throw new InvalidOperationException("JWT_SECRET no configurado");

        var claims = new[] { new Claim(ClaimTypes.Name, "owner") };
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            claims: claims,
            expires: DateTime.UtcNow.AddDays(7),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
