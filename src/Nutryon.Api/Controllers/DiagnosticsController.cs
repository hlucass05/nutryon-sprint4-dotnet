using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Nutryon.Api.Controllers;

[ApiController]
[Route("api/diagnostics")]
public class DiagnosticsController : ControllerBase
{
    [HttpGet("secure")]
    [Authorize]
    public IActionResult SecurePing()
        => Ok(new { message = "Endpoint protegido acessado com sucesso." });
}
