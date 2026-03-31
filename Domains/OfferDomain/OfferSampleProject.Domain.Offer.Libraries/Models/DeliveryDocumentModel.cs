namespace OfferSampleProject.Domain.Offer.Libraries.Models;

public class DeliveryDocumentModel
{
    public string DeliveryLocation { get; set; } = default!;
    public int DeliveryTimeMinWeek { get; set; }
    public int DeliveryTimeMaxWeek { get; set; }
}