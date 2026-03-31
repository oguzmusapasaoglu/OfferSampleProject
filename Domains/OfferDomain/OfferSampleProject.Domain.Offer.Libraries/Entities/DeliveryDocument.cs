namespace OfferSampleProject.Domain.Offer.Libraries.Entities;

public class DeliveryDocument
{
    public string DeliveryLocation { get; set; } = default!;
    public int DeliveryTimeMinWeek { get; set; }
    public int DeliveryTimeMaxWeek { get; set; }
}