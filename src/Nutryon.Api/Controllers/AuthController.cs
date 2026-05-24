using Microsoft.AspNetCore.Mvc;
using Nutryon.Api.Auth;

namespace Nutryon.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly JwtTokenService _jwt;

    public AuthController(JwtTokenService jwt) => _jwt = jwt;

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginDto dto)
    {
        if (dto.Usuario == "admin" && dto.Senha == "admin123")
        {
            var token = _jwt.GerarToken(dto.Usuario, "Admin");
            return Ok(new { token });
        }
        if (dto.Usuario == "user" && dto.Senha == "user123")
        {
            var token = _jwt.GerarToken(dto.Usuario, "User");
            return Ok(new { token });
        }
        return Unauthorized(new { mensagem = "Usuario ou senha invalidos" });
    }
}

public record LoginDto(string Usuario, string Senha);
