using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

using OfferSampleProject.Core.Communication.Email;
using OfferSampleProject.Core.Communication.Email.Abstractions;
using OfferSampleProject.Core.Communication.Sms;
using OfferSampleProject.Core.Communication.Sms.Abstractions;
using OfferSampleProject.Core.Communication.Sms.Models;

using System.Text;

public static class CommunicationDependency
{
    public static void CommunicationDependencyRegister(this IServiceCollection services, IConfiguration configuration)
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

        services.AddScoped<IEmailServices, EmailServices>();
        services.Configure<SmsSettings>(
        configuration.GetSection("SmsSettings"));
        services.AddHttpClient<ISmsService, SmsService>();
        services.AddScoped<ISmsService, SmsService>(sp =>
        {
            var settings = sp.GetRequiredService<IOptions<SmsSettings>>().Value;
            var httpClient = sp.GetRequiredService<IHttpClientFactory>().CreateClient();
            var logger = sp.GetRequiredService<ILogger<SmsService>>();
            return new SmsService(httpClient, settings, logger);
        });
    }
}