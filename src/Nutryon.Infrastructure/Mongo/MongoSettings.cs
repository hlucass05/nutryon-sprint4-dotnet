namespace Nutryon.Infrastructure.Mongo;

public class MongoSettings
{
    public string ConnectionString { get; set; } = "mongodb://localhost:27017";
    public string Database { get; set; } = "nutryon";
    public string RefeicaoLogCollection { get; set; } = "refeicao_logs";
}
