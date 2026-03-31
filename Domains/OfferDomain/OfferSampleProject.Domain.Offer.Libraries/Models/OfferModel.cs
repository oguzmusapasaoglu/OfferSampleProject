using OfferSampleProject.Domain.Offer.Libraries.Other;

using OfferSampleProject.Core.Common.Base;

namespace OfferSampleProject.Domain.Offer.Libraries.Models;

public class OfferModel : ExtendBaseModel
{
    public string UserId { get; set; }
    public string QuotationNo { get; set; } = default!;
    public string? QuotationSubject { get; set; }
    public DateTime QuotationDate { get; set; }
    public DateTime ValidUntil { get; set; }
    public CurrencyEnum Currency { get; set; }
    public QuotationStatusEnum QuotationStatus { get; set; }
    public CustomerDocumentModel Customer { get; set; } = new();
    public PricingDocumentModel Pricing { get; set; } = new();
    public PaymentTermsDocumentModel PaymentTerms { get; set; } = new();
    public DeliveryDocumentModel Delivery { get; set; } = new();
    public WarrantyDocumentModel Warranty { get; set; } = new();
    public IEnumerable<OfferItemsModel> Items { get; set; }
}
public class OfferCreateOrUpdateModel
{
    public string? UserId { get; set; } = null;
    public string QuotationNo { get; set; } = default!;
    public string? QuotationSubject { get; set; }
    public DateTime QuotationDate { get; set; }
    public DateTime ValidUntil { get; set; }
    public CurrencyEnum Currency { get; set; }
    public QuotationStatusEnum QuotationStatus { get; set; }
    public CustomerDocumentModel Customer { get; set; } = new();
    public PricingDocumentModel Pricing { get; set; } = new();
    public PaymentTermsDocumentModel PaymentTerms { get; set; } = new();
    public DeliveryDocumentModel Delivery { get; set; } = new();
    public WarrantyDocumentModel Warranty { get; set; } = new();
    public IEnumerable<OfferItemsModel> Items { get; set; }
}
public class OfferFilterModel : BaseFilterModel
{
    public string QuotationNo { get; set; } = default!;
    public string? QuotationSubject { get; set; }
    public DateTime? QuotationDateStart { get; set; } = null;
    public DateTime? QuotationDateEnd { get; set; } = null;
    public QuotationStatusEnum? QuotationStatus { get; set; } = null;
    public string? CompanyName { get; set; } = null;
}
public class OfferListModel : OfferModel
{
    public string UserFullName { get; set; }
}