using OfferSampleProject.Core.Communication.WhatsApp.Models;

namespace OfferSampleProject.Core.Communication.WhatsApp.Abstractions;

public interface IWhatsAppService
{
    Task<WhatsAppResultModel> SendMultiAsync(MultiWhatsAppRequestModel request, CancellationToken ct = default);
}