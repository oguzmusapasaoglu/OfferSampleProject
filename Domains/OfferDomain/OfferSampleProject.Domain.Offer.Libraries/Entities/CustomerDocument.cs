namespace OfferSampleProject.Domain.Offer.Libraries.Entities;

public class CustomerDocument
{
    public string CompanyName { get; set; } = default!;
    public string? ContactName { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
}