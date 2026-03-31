using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

using OfferSampleProject.Domain.OfferTriger.Application.Abstractions;
using OfferSampleProject.Domain.OfferTriger.Application.Models;
using OfferSampleProject.Domain.OfferTriger.Application.Templates;

using OfferSampleProject.Core.Common.Configuration;
using OfferSampleProject.Core.Common.Helper;
using OfferSampleProject.Core.Communication.Email.Abstractions;
using OfferSampleProject.Core.Communication.Email.Models;
using OfferSampleProject.Core.Communication.Sms.Abstractions;
using OfferSampleProject.Core.Communication.Sms.Models;
using OfferSampleProject.Domain.OfferTriger.Repositories.Abractions;
using OfferSampleProject.Domain.Offer.Repositories.Abractions;
using OfferSampleProject.Domain.Users.Application.Cache.Abractions;
using OfferSampleProject.Domain.OfferTriger.Libraries.Models;
using OfferSampleProject.Domain.OfferTriger.Libraries.Entities;
using OfferSampleProject.Domain.Offer.Libraries.Entities;

namespace OfferSampleProject.Domain.OfferTriger.Application.Services;

public class OfferTriggerApplication : IOfferTriggerApplication
{
    private readonly IOfferTriggerRepository _triggerRepo;
    private readonly IOfferRepository _quotationRepo;
    private readonly IOfferTriggerHistoryRepository _historyRepo;
    private readonly IUsersCache _usersCache;
    private readonly ISmsService _smsService;
    private readonly IEmailServices _emailService;
    private readonly ILogger<OfferTriggerApplication> _logger;
    private readonly IOptions<ReminderScheduleConfigModel> _scheduleConfig;
    private readonly string _emailTemplatePath;

    public OfferTriggerApplication(
        IOfferTriggerRepository triggerRepo,
        IOfferTriggerHistoryRepository historyRepo,
        IOfferRepository quotationRepo,
        ISmsService smsService,
        IEmailServices emailService,
        IUsersCache usersCache,
        IOptions<ReminderScheduleConfigModel> scheduleConfig,
        ILogger<OfferTriggerApplication> logger)
    {
        _triggerRepo = triggerRepo;
        _quotationRepo = quotationRepo;
        _historyRepo = historyRepo;
        _smsService = smsService;
        _emailService = emailService;
        _usersCache = usersCache;
        _logger = logger;
        _scheduleConfig = scheduleConfig;
        _emailTemplatePath = ConfigurationHelper.GetValue("TemplatePath");
    }

    public async Task ProcessDailyTriggersAsync(CancellationToken ct)
    {
        // 1️⃣ Trigger çek
        var triggers = await _triggerRepo.GetDueTodayAsync(DateTimeHelper.Today, ct);

        if (triggers.DataIsNullOrEmpty())
        {
            _logger.LogInformation("Bugün gönderilecek trigger yok.");
            return;
        }

        // 2️⃣ Teklifleri çek
        var pairs = new List<(OfferTriggerEntity trigger, OfferEntity quotation)>();

        foreach (var trigger in triggers)
        {
            var quotation = await _quotationRepo
                .GetQuotationByIdAsync(trigger.OfferId, ct);

            if (quotation == null)
            {
                _logger.LogWarning("Quotation bulunamadı. OfferId: {OfferId}", trigger.OfferId);
                continue;
            }

            pairs.Add((trigger, quotation));
        }

        if (pairs.Count == 0)
            return;

        // 3️⃣ SMS toplu hazırla
        await SendSmsBulkAsync(pairs, ct);

        // 4️⃣ Email gönder (tek tek)
        await SendEmailsAsync(pairs, ct);

        // 5️⃣ Trigger state update
        await UpdateTriggerStateAsync(triggers, ct);
    }

    private async Task UpdateTriggerStateAsync(IEnumerable<OfferTriggerEntity> triggers, CancellationToken ct)
    {
        foreach (var item in triggers)
        {
            var orderIndex = item.CurrentOrder + 1;
            var nextAfterDay = _scheduleConfig.Value.Steps.FirstOrDefault(q => q.Order == orderIndex)
                ?.DaysAfterQuotation ?? 0;
            if (nextAfterDay > 0)
            {
                item.CurrentOrder = orderIndex;
                item.NextTriggerDate = DateOnly.FromDateTime(
                    item.LastTriggeredAt?
                    .AddDays(nextAfterDay)
                    ?? DateTime.UtcNow.AddDays(nextAfterDay));
                item.LastTriggeredAt = DateTime.UtcNow;
            }
            else
                item.IsCompleted = true;
            await _triggerRepo.SaveOrUpdateAsync(item, ct);
        }
    }

    // ───────────────── SMS ─────────────────
    private async Task SendSmsBulkAsync(
        List<(OfferTriggerEntity trigger, OfferEntity quotation)> pairs,
        CancellationToken ct)
    {
        try
        {
            var request = new MultiSmsRequest
            {
                Messages = pairs.Select(p => new SmsMessage
                {
                    Number = p.quotation.Customer.Phone,
                    MesgBody = BuildSmsText(p.quotation)
                }).ToList()
            };

            var result = await _smsService.SendMultiAsync(request, ct);

            foreach (var (trigger, quotation) in pairs)
            {
                var history = new OfferTriggerHistoryEntity
                {
                    OfferId = trigger.OfferId,
                    QuotationNo = quotation.QuotationNo,
                    TriggeredAt = DateTime.UtcNow,
                    SmsSuccess = result.IsSuccess,
                    SmsError = result.IsSuccess ? null : result.ErrorMessage
                };

                await _historyRepo.AddAsync(history, ct);
            }

            if (!result.IsSuccess)
                _logger.LogCritical("SMS gönderimi başarısız: {Error}", result.ErrorMessage);
        }
        catch (Exception ex)
        {
            _logger.LogCritical(ex, ex.Message);
        }
    }

    // ───────────────── EMAIL ─────────────────
    private async Task SendEmailsAsync(
        List<(OfferTriggerEntity trigger, OfferEntity quotation)> pairs,
        CancellationToken ct)
    {
        try
        {
            foreach (var (trigger, quotation) in pairs)
            {
                var history = new OfferTriggerHistoryEntity
                {
                    OfferId = trigger.OfferId,
                    QuotationNo = quotation.QuotationNo,
                    TriggeredAt = DateTime.UtcNow
                };

                try
                {
                    var model = BuildEmailModel(quotation, _usersCache);

                    var html = await HtmlTemplateRenderer.RenderAsync(_emailTemplatePath, model);

                    var mail = new SystemMailSenderModel
                    {
                        EmailTo = quotation.Customer.Email,
                        EmailToName = quotation.Customer.ContactName,
                        EmailSubject = $"Teklifiniz Hakkında - {quotation.QuotationNo}",
                        EmailBody = html
                    };

                    var result = await _emailService.SendSystemEmail(mail, ct, true);

                    history.EmailSuccess = result;

                    if (!result)
                        history.EmailError = "Email service returned false";
                }
                catch (Exception ex)
                {
                    history.EmailSuccess = false;
                    history.EmailError = ex.Message;
                    _logger.LogCritical(ex, "Email gönderilemedi. OfferId: {OfferId}", trigger.OfferId);
                }

                await _historyRepo.AddAsync(history, ct);
            }
        }
        catch (Exception ex)
        {
            _logger.LogCritical(ex, ex.Message);
        }
    }

    // ───────────────── SMS TEMPLATE ─────────────────
    private static string BuildSmsText(OfferEntity q)
    {
        return SmsTemplates.OfferReminder
            .Replace("{NameSurname}", q.Customer.ContactName)
            .Replace("{Date}", q.QuotationDate.ToString("dd.MM.yyyy"))
            .Replace("{OfferNo}", q.QuotationNo)
            .Replace("{SenderName}", "Teklif.Com");
    }

    // ───────────────── EMAIL MODEL ─────────────────
    private static OfferEmailModel BuildEmailModel(OfferEntity q, IUsersCache parmUsersCache)
    {
        var user = parmUsersCache.GetByIdAsync(q.UserId).GetAwaiter().GetResult();
        return new OfferEmailModel
        {
            NameSurname = q.Customer.ContactName,
            Date = q.QuotationDate.ToString("dd.MM.yyyy"),
            OfferNo = q.QuotationNo,
            CompanyTitle = q.Customer.CompanyName,
            OfferDate = q.QuotationDate.ToString("dd.MM.yyyy"),
            OfferSubject = q.QuotationSubject ?? "",
            ValidityDate = q.ValidUntil.ToString("dd.MM.yyyy"),
            SenderName = user.NameSurname,

            TotalAmount = q.Pricing.TotalAmount,
            VatAmount = q.Pricing.VatAmount,
            GrandTotal = q.Pricing.GrandTotal,
            Currency = q.Currency.ToString(),

            Items = q.Items.Select(i => new OfferItemModel
            {
                Quantity = i.Quantity,
                Unit = i.Unit,
                Description = i.Description,
                UnitPrice = i.UnitPrice,
                LineTotal = i.LineTotal,
                Currency = q.Currency.ToString()
            }).ToList()
        };
    }
}