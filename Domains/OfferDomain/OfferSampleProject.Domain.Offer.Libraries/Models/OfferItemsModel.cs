namespace OfferSampleProject.Domain.Offer.Libraries.Models;

public class OfferItemsModel
{
    public decimal Quantity { get; set; }
    public string Unit { get; set; } = default!;
    public string Description { get; set; } = default!;
    public string Currency { get; set; } = default!;
    public decimal UnitPrice { get; set; }
    public decimal LineTotal { get; set; }
}