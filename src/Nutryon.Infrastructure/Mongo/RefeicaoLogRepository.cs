using MongoDB.Driver;
using Nutryon.Domain.Abstractions;

namespace Nutryon.Infrastructure.Mongo;

public class RefeicaoLogRepository : IRefeicaoLogRepository
{
    private readonly IMongoCollection<RefeicaoLogDocument> _collection;

    public RefeicaoLogRepository(IMongoDatabase database, MongoSettings settings)
    {
        _collection = database.GetCollection<RefeicaoLogDocument>(settings.RefeicaoLogCollection);
    }

    public async Task RegistrarAsync(long idRefeicao, long idUsuario, string acao, CancellationToken ct)
    {
        var doc = new RefeicaoLogDocument
        {
            IdRefeicao = idRefeicao,
            IdUsuario = idUsuario,
            Acao = acao,
            DataHoraUtc = DateTime.UtcNow
        };

        await _collection.InsertOneAsync(doc, cancellationToken: ct);
    }

    public async Task<IReadOnlyList<RefeicaoLogEntry>> ListarAsync(CancellationToken ct)
    {
        var docs = await _collection
            .Find(FilterDefinition<RefeicaoLogDocument>.Empty)
            .SortByDescending(d => d.DataHoraUtc)
            .ToListAsync(ct);

        return docs
            .Select(d => new RefeicaoLogEntry(
                d.Id ?? string.Empty,
                d.IdRefeicao,
                d.IdUsuario,
                d.Acao,
                d.DataHoraUtc))
            .ToList();
    }
}
