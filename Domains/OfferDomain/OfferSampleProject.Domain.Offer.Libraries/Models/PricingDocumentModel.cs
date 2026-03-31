namespace OfferSampleProject.Domain.Offer.Libraries.Models;
public class PricingDocumentModel
{
    public decimal ListPrice { get; set; }
    public decimal DiscountRate { get; set; }
    public decimal DiscountedPrice { get; set; }
    public decimal VatRate { get; set; }
    public bool VatIncluded { get; set; }
    //KDV hariç toplam
    public decimal TotalAmount { get; set; }
    //KDV tutarı
    public decimal VatAmount { get; set; }
    //KDV dahil toplam
    public decimal GrandTotal { get; set; }
}