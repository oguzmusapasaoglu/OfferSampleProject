using MailKit.Net.Smtp;
using MailKit.Security;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

using MimeKit;

using OfferSampleProject.Core.Communication.Email.Abstractions;
using OfferSampleProject.Core.Communication.Email.Models;

using OfferSampleProject.Core.Common.Configuration;
using OfferSampleProject.Core.Common.Extensions.Helper;

namespace OfferSampleProject.Core.Communication.Email;

public class EmailServices : IEmailServices
{
    private readonly ILogger<EmailServices> _logger;
    private readonly EmailConfiguration emailConfig;
    public EmailServices()
    {
        emailConfig = ConfigurationHelper.GetConfig<EmailConfiguration>("EmailConfiguration");
    }
    public async Task<bool> SendSystemEmail(
        SystemMailSenderModel emailData,
        CancellationToken ct,
        bool isHtml = false)
    {
        try
        {
            var mm = new MimeMessage();

            mm.From.Add(new MailboxAddress(
                emailConfig.SenderName,
                emailConfig.SenderAddress));

            mm.To.Add(new MailboxAddress(
                emailData.EmailToName,
                emailData.EmailTo));

            mm.Subject = emailData.EmailSubject;

            var bodyBuilder = new BodyBuilder();

            if (isHtml)
            {
                bodyBuilder.HtmlBody = emailData.EmailBody;
            }
            else
            {
                bodyBuilder.TextBody = emailData.EmailBody;
            }

            mm.Body = bodyBuilder.ToMessageBody();

            using (var client = new SmtpClient())
            {
                if (emailConfig.EnableImplicitTls)
                    await client.ConnectAsync(
                        emailConfig.Host,
                        emailConfig.Port,
                        SecureSocketOptions.SslOnConnect,
                        ct);
                else
                    await client.ConnectAsync(
                        emailConfig.Host,
                        emailConfig.Port,
                        SecureSocketOptions.StartTls,
                        ct);

                await client.AuthenticateAsync(
                    emailConfig.Username,
                    emailConfig.Password,
                    ct);

                await client.SendAsync(mm, ct);
                await client.DisconnectAsync(true, ct);
            }

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "System email send failed. To={To}, Subject={Subject}",
                emailData.EmailTo,
                emailData.EmailSubject);

            return false;
        }
    }
}