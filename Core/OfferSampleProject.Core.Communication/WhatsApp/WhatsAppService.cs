using OfferSampleProject.Core.Communication.WhatsApp.Abstractions;
using OfferSampleProject.Core.Communication.WhatsApp.Models;

namespace OfferSampleProject.Core.Communication.WhatsApp;

public class WhatsAppService : IWhatsAppService
{
    public Task<WhatsAppResultModel> SendMultiAsync(MultiWhatsAppRequestModel request, CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }
}