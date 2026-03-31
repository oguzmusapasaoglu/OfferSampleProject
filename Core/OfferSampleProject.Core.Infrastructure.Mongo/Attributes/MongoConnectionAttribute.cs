using OfferSampleProject.Core.Infrastructure.Mongo.Configuration;

namespace OfferSampleProject.Core.Infrastructure.Mongo.Attributes;

[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class MongoConnectionAttribute : Attribute
{
    public MongoDbKey DbKey { get; }

    public MongoConnectionAttribute(MongoDbKey dbKey)
    {
        DbKey = dbKey;
    }
}