using OfferSampleProject.Core.Communication.Email.Models;

namespace OfferSampleProject.Core.Communication.Email.Abstractions;

public interface IEmailServices
{
    Task<bool> SendSystemEmail(SystemMailSenderModel emailData, CancellationToken ct, bool isHtml = false);
}
