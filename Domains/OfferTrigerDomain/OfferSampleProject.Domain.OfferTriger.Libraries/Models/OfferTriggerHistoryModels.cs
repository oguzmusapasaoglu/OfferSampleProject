using OfferSampleProject.Core.Common.Base;

namespace OfferSampleProject.Domain.OfferTriger.Libraries.Models;

public class OfferTriggerHistoryModel : BaseModel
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
public class OfferTriggerHistoryFilterModel : BaseFilterModel
{
    public DateTime? TriggeredStart { get; set; } = null;
    public DateTime? TriggeredEnd { get; set; } = null;
    public string? QuotationNo { get; set; } = null;
    public bool? EmailSuccess { get; set; } = null;
    public bool? SmsSuccess { get; set; } = null;
    public bool? WhatsAppSuccess { get; set; } = null;
}
