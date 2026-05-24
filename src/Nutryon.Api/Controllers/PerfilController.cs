using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;

namespace Nutryon.Api.Controllers;

[ApiController]
[Route("api/perfil")]
public class PerfilController : ControllerBase
{
    [HttpGet]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public IActionResult MeuPerfil()
    {
        var usuario = User.Identity?.Name ?? "desconhecido";
        var perfil = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value ?? "sem-perfil";
        return Ok(new { usuario, perfil, mensagem = "Acesso autorizado via JWT" });
    }
}
