using Microsoft.Extensions.Logging;

using OfferSampleProject.Core.Communication.Sms.Abstractions;
using OfferSampleProject.Core.Communication.Sms.Models;

using System.Text;
using System.Text.Json;

namespace OfferSampleProject.Core.Communication.Sms;

public class SmsService : ISmsService
{
    private readonly HttpClient _httpClient;
    private readonly SmsSettings _settings;
    private readonly ILogger<SmsService> _logger;

    public SmsService(HttpClient httpClient, SmsSettings settings, ILogger<SmsService> logger)
    {
        _httpClient = httpClient;
        _settings = settings;
        _logger = logger;
    }

    public async Task<SmsResult> SendMultiAsync(MultiSmsRequest request, CancellationToken cancellationToken = default)
    {
        if (request.Messages == null || !request.Messages.Any())
            return Fail("Mesaj listesi boş olamaz.");

        // Karakter sayısına göre type belirlenir
        var maxLength = request.Messages.Max(m => m.MesgBody?.Length ?? 0);
        var type = maxLength <= 70 ? "6" : "7";

        var payload = new
        {
            JsonMultiSMS = new
            {
                Messages = request.Messages.Select(m => new
                {
                    Mesgbody = m.MesgBody,
                    m.Number,
                    SDate = m.SDate ?? string.Empty,
                    EDate = m.EDate ?? string.Empty,
                }),
                _settings.UserName,
                _settings.PassWord,
                _settings.CompanyCode,
                Type = type,
                _settings.Developer,
                _settings.Originator,
                _settings.Version,
                SDate = request.SDate ?? string.Empty,
                EDate = request.EDate ?? string.Empty,
            }
        };

        try
        {
            var json = JsonSerializer.Serialize(payload);
            var encoding = Encoding.GetEncoding("ISO-8859-9");
            var content = new StringContent(json, encoding, "application/json");

            var response = await _httpClient.PostAsync(_settings.BaseUrl, content, cancellationToken);
            var rawResponse = await response.Content.ReadAsStringAsync(cancellationToken);

            _logger.LogInformation("SMS yanıtı: {Response}", rawResponse);

            // Başarılı dönüş "ID:1234567" formatında
            if (rawResponse.Contains("ID:", StringComparison.OrdinalIgnoreCase))
            {
                var messageId = rawResponse.Split("ID:").LastOrDefault()?.Trim();
                return new SmsResult { IsSuccess = true, MessageId = messageId };
            }

            return Fail($"SMS gönderilemedi: {rawResponse}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "SMS gönderimi sırasında hata oluştu.");
            return Fail(ex.Message);
        }
    }

    private static SmsResult Fail(string message) =>
        new SmsResult { IsSuccess = false, ErrorMessage = message };
}
