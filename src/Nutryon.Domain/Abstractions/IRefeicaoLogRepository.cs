namespace Nutryon.Domain.Abstractions;

public interface IRefeicaoLogRepository
{
    Task RegistrarAsync(long idRefeicao, long idUsuario, string acao, CancellationToken ct);
    Task<IReadOnlyList<RefeicaoLogEntry>> ListarAsync(CancellationToken ct);
}

public record RefeicaoLogEntry(
    string Id,
    long IdRefeicao,
    long IdUsuario,
    string Acao,
    DateTime DataHoraUtc);
