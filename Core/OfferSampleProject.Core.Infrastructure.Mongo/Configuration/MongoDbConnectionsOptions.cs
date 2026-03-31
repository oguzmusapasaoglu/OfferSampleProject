namespace OfferSampleProject.Core.Infrastructure.Mongo.Configuration;

/// <summary>
/// Tek bir Mongo bağlantısının konfigürasyonu
/// </summary>
public sealed class MongoDbConnectionsOptions
{
    public Dictionary<string, MongoDbConnectionConfig> Connections { get; set; } = new();
}

public sealed class MongoDbConnectionConfig
{
    public string ConnectionString { get; set; } = null!;
    public string DatabaseName { get; set; } = null!;
}
