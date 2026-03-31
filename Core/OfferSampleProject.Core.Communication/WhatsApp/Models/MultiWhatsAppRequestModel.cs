namespace OfferSampleProject.Core.Communication.WhatsApp.Models;
public sealed class MultiWhatsAppRequestModel
{
    public List<WhatsAppMessage> Messages { get; set; } = new();
}