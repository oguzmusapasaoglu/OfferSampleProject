using Microsoft.Extensions.Configuration;

using MongoDB.Driver;

using OfferSampleProject.Core.Infrastructure.Mongo.Attributes;
using OfferSampleProject.Core.Infrastructure.Mongo.Configuration;
using OfferSampleProject.Core.Infrastructure.Mongo.Entities;

using System.Reflection;

namespace OfferSampleProject.Core.Infrastructure.Mongo.Context;

public sealed class MongoContext
{
    private readonly Dictionary<MongoDbKey, IMongoDatabase> _databases = new();

    //public MongoContext(IOptions<MongoDbConnectionsOptions> options)
    //{
    //    foreach (var (key, cfg) in options.Value.Connections)
    //    {
    //        var client = new MongoClient(cfg.ConnectionString);
    //        var dbName = Enum.Parse<MongoDbKey>(key);
    //        _databases[dbName] = client.GetDatabase(cfg.DatabaseName);
    //    }
    //}
    public MongoContext(IConfiguration configuration, string sectionName = "MongoDbConnections")
    {
        var section = configuration.GetSection(sectionName);

        foreach (var child in section.GetChildren()) // child.Key = "Core", child.Value yok
        {
            var key = Enum.Parse<MongoDbKey>(child.Key);

            var cfg = child.Get<MongoDbConnectionConfig>(); // binding direkt JSON'dan
            var client = new MongoClient(cfg.ConnectionString);
            _databases[key] = client.GetDatabase(cfg.DatabaseName);
        }
    }

    //public IMongoDatabase GetDatabase(MongoDbKey key)
    //    => _databases.TryGetValue(key, out var db) ? db : throw new InvalidOperationException($"Database for key {key} not found.");

    public IMongoDatabase GetDatabase(MongoDbKey key)
    {
        if (!_databases.TryGetValue(key, out var db))
            throw new InvalidOperationException($"Mongo database '{key}' not configured");

        return db;
    }

    public IMongoCollection<TEntity> GetCollection<TEntity>()
        where TEntity : MongoBaseEntity
    {
        var entityType = typeof(TEntity);

        var connAttr = entityType.GetCustomAttribute<MongoConnectionAttribute>()
            ?? throw new InvalidOperationException(
                $"{entityType.Name} has no MongoConnection attribute");

        var collectionName = CollectionAttributeHelper.GetCollectionName(entityType);
        var db = GetDatabase(connAttr.DbKey);

        return db.GetCollection<TEntity>(collectionName);
    }
}