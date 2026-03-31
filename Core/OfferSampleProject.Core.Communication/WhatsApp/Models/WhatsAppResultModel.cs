namespace OfferSampleProject.Core.Communication.WhatsApp.Models;

public sealed class WhatsAppResultModel
{
    public bool IsSuccess { get; set; }
    public string? Error { get; set; }
    public List<WhatsAppItemResultModel>? Results { get; set; }
}
