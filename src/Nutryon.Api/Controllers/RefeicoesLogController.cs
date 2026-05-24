using Microsoft.AspNetCore.Mvc;
using Nutryon.Domain.Abstractions;

namespace Nutryon.Api.Controllers;

[ApiController]
[Route("api/refeicoes-log")]
public class RefeicoesLogController : ControllerBase
{
    private readonly IRefeicaoLogRepository _log;

    public RefeicoesLogController(IRefeicaoLogRepository log) => _log = log;

    [HttpGet]
    public async Task<IActionResult> Listar(CancellationToken ct)
        => Ok(await _log.ListarAsync(ct));

    [HttpPost]
    public async Task<IActionResult> Registrar([FromBody] RefeicaoLogCreateDto dto, CancellationToken ct)
    {
        await _log.RegistrarAsync(dto.IdRefeicao, dto.IdUsuario, dto.Acao, ct);
        return Created(string.Empty, new { mensagem = "Log registrado no MongoDB" });
    }
}

public record RefeicaoLogCreateDto(long IdRefeicao, long IdUsuario, string Acao);
