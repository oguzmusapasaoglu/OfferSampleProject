namespace OfferSampleProject.Core.Communication.WhatsApp.Models;
public sealed class WhatsAppItemResultModel
{
    public string Phone { get; set; } = default!;
    public bool Success { get; set; }
    public string? Error { get; set; }
}
