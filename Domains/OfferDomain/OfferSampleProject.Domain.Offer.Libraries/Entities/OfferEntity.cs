using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

using OfferSampleProject.Domain.Offer.Libraries.Other;

using OfferSampleProject.Core.Infrastructure.Mongo.Attributes;
using OfferSampleProject.Core.Infrastructure.Mongo.Configuration;
using OfferSampleProject.Core.Infrastructure.Mongo.Entities;

namespace OfferSampleProject.Domain.Offer.Libraries.Entities;

[MongoConnection(MongoDbKey.Core)]
[Collection("Offers")]
public class OfferEntity : ExtendMongoBaseEntity
{
    public string UserId { get; set; }
    public string QuotationNo { get; set; } = default!;
    public string? QuotationSubject { get; set; }
    public DateTime QuotationDate { get; set; }
    public DateTime ValidUntil { get; set; }

    [BsonRepresentation(BsonType.String)]
    public CurrencyEnum Currency { get; set; }

    [BsonRepresentation(BsonType.String)]
    public QuotationStatusEnum QuotationStatus { get; set; }
    public CustomerDocument Customer { get; set; } = new();
    public PricingDocument Pricing { get; set; } = new();
    public PaymentTermsDocument PaymentTerms { get; set; } = new();
    public DeliveryDocument Delivery { get; set; } = new();
    public WarrantyDocument Warranty { get; set; } = new();
    public IEnumerable<OfferItems> Items { get; set; }
}