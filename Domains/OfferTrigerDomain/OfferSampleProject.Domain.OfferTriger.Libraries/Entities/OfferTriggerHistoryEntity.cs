using OfferSampleProject.Core.Infrastructure.Mongo.Attributes;
using OfferSampleProject.Core.Infrastructure.Mongo.Configuration;
using OfferSampleProject.Core.Infrastructure.Mongo.Entities;

namespace OfferSampleProject.Domain.OfferTriger.Libraries.Entities;

[MongoConnection(MongoDbKey.Core)]
[Collection("OfferTriggerHistory")]
public class OfferTriggerHistoryEntity : MongoBaseEntity
{
    public string OfferId { get; set; }
    public string QuotationNo { get; set; }
    public DateTime TriggeredAt { get; set; }
    public bool? EmailSuccess { get; set; }
    public string? EmailError { get; set; }
    public bool? SmsSuccess { get; set; }
    public string? SmsError { get; set; }
    public bool? WhatsAppSuccess { get; set; }
    public string? WhatsAppError { get; set; }
}
