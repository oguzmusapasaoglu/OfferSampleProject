namespace OfferSampleProject.Domain.Offer.Libraries.Models;

public class CustomerDocumentModel
{
    public string CompanyName { get; set; } = default!;
    public string? ContactName { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
}