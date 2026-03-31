using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

using OfferSampleProject.Core.Common.Helper;

namespace OfferSampleProject.Core.Infrastructure.Mongo.Entities;

public class MongoBaseEntity : IEntity<string>
{
    [BsonRepresentation(BsonType.ObjectId)]
    [BsonId]
    [BsonElement(Order = 0)]
    public string Id { get; set; }

    [BsonRepresentation(BsonType.String)]
    public ActivationStatusEnum ActivationStatus { get; set; } = ActivationStatusEnum.Active;
}
public class ExtendMongoBaseEntity : MongoBaseEntity
{
    [BsonRepresentation(BsonType.DateTime)]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime CreatedDate { get; set; }

    [BsonRepresentation(BsonType.DateTime)]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime? UpdateDate { get; set; }
}