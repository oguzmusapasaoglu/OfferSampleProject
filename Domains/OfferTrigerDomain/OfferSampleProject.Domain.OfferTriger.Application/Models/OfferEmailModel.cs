namespace OfferSampleProject.Domain.OfferTriger.Application.Models;
public class OfferEmailModel
{
    public string NameSurname { get; set; }
    public string Date { get; set; }
    public string OfferNo { get; set; }

    public string CompanyTitle { get; set; }
    public string OfferDate { get; set; }
    public string OfferSubject { get; set; }
    public string ValidityDate { get; set; }

    public string SenderName { get; set; }

    public decimal TotalAmount { get; set; }
    public decimal VatAmount { get; set; }
    public decimal GrandTotal { get; set; }

    public string Currency { get; set; }

    public List<OfferItemModel> Items { get; set; } = [];
}
