using OfferSampleProject.Core.Communication.Sms.Models;

namespace OfferSampleProject.Core.Communication.Sms.Abstractions;

public interface ISmsService
{
    Task<SmsResult> SendMultiAsync(MultiSmsRequest request, CancellationToken cancellationToken = default);
}
