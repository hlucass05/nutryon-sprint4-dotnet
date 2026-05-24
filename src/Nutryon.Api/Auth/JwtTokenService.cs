using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace Nutryon.Api.Auth;

public class JwtTokenService
{
    private readonly IConfiguration _configuration;

    public JwtTokenService(IConfiguration configuration) => _configuration = configuration;

    public string GerarToken(string usuario, string perfil)
    {
        var chave = _configuration["Jwt:Key"] ?? "chave-super-secreta-nutryon-sprint4-1234567890";
        var issuer = _configuration["Jwt:Issuer"] ?? "Nutryon.Api";
        var audience = _configuration["Jwt:Audience"] ?? "Nutryon.Client";
        var claims = new[] { new Claim(ClaimTypes.Name, usuario), new Claim(ClaimTypes.Role, perfil) };
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(chave));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(issuer: issuer, audience: audience, claims: claims, expires: DateTime.UtcNow.AddHours(2), signingCredentials: credentials);
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
