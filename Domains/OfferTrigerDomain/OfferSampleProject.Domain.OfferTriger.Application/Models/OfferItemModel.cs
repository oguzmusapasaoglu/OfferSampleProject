namespace OfferSampleProject.Domain.OfferTriger.Application.Models;

public class OfferItemModel
{
    public decimal Quantity { get; set; }
    public string Unit { get; set; }
    public string Description { get; set; }
    public string Currency { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineTotal { get; set; }
}
