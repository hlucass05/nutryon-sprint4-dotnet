using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Nutryon.Infrastructure.Mongo;

public class RefeicaoLogDocument
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonElement("idRefeicao")]
    public long IdRefeicao { get; set; }

    [BsonElement("idUsuario")]
    public long IdUsuario { get; set; }

    [BsonElement("acao")]
    public string Acao { get; set; } = string.Empty;

    [BsonElement("dataHoraUtc")]
    public DateTime DataHoraUtc { get; set; }
}
