using OfferSampleProject.Core.Infrastructure.Mongo.Attributes;
using OfferSampleProject.Core.Infrastructure.Mongo.Configuration;
using OfferSampleProject.Core.Infrastructure.Mongo.Entities;

namespace OfferSampleProject.Domain.OfferTriger.Libraries.Entities;

[MongoConnection(MongoDbKey.Core)]
[Collection("OfferTrigger")]
public class OfferTriggerEntity : ExtendMongoBaseEntity
{
    public string OfferId { get; set; }
    public DateTime QuotationDate { get; set; }
    public int CurrentOrder { get; set; }
    public DateOnly NextTriggerDate { get; set; }
    public DateTime? LastTriggeredAt { get; set; }
    public bool IsCompleted { get; set; }
}