namespace OfferSampleProject.Core.Communication.WhatsApp.Models;

public sealed class WhatsAppMessage
{
    public string Phone { get; set; } = default!;
    public string Text { get; set; } = default!;
}