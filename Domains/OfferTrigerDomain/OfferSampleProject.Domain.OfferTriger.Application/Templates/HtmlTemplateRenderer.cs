using OfferSampleProject.Domain.OfferTriger.Application.Models;

using System.Text;

namespace OfferSampleProject.Domain.OfferTriger.Application.Templates;

public class HtmlTemplateRenderer
{
    public static async Task<string> RenderAsync(string templatePath, OfferEmailModel model)
    {
        var html = await File.ReadAllTextAsync(templatePath);

        html = html.Replace("{{CompanyName}}", "Teklif.Com");
        html = html.Replace("{{NameSurname}}", model.NameSurname);
        html = html.Replace("{{Date}}", model.Date);
        html = html.Replace("{{OfferNo}}", model.OfferNo);
        html = html.Replace("{{CompanyTitle}}", model.CompanyTitle);
        html = html.Replace("{{OfferDate}}", model.OfferDate);
        html = html.Replace("{{OfferSubject}}", model.OfferSubject);
        html = html.Replace("{{ValidityDate}}", model.ValidityDate);
        html = html.Replace("{{SenderName}}", model.SenderName);

        html = html.Replace("{{TotalAmount}}", model.TotalAmount.ToString("N2"));
        html = html.Replace("{{VatAmount}}", model.VatAmount.ToString("N2"));
        html = html.Replace("{{GrandTotal}}", model.GrandTotal.ToString("N2"));
        html = html.Replace("{{Currency}}", model.Currency);

        html = ReplaceItems(html, model.Items);

        return html;
    }

    private static string ReplaceItems(string html, List<OfferItemModel> items)
    {
        var rowStart = html.IndexOf("<!-- ÜRÜN SATIRI");
        var rowEnd = html.IndexOf("<!-- /ÜRÜN SATIRI");

        var templateRow = html.Substring(rowStart, rowEnd - rowStart);

        var builder = new StringBuilder();

        foreach (var item in items)
        {
            var row = templateRow
                .Replace("{{Item.Quantity}}", item.Quantity.ToString())
                .Replace("{{Item.Unit}}", item.Unit)
                .Replace("{{Item.Description}}", item.Description)
                .Replace("{{Item.Currency}}", item.Currency)
                .Replace("{{Item.UnitPrice}}", item.UnitPrice.ToString("N2"))
                .Replace("{{Item.LineTotal}}", item.LineTotal.ToString("N2"));

            builder.Append(row);
        }

        return html.Replace(templateRow, builder.ToString());
    }
}