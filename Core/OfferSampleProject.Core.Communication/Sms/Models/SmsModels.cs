namespace OfferSampleProject.Core.Communication.Sms.Models;

public class SmsMessage
{
    public string Number { get; set; }
    public string MesgBody { get; set; }
    public string? SDate { get; set; } // ddMMyyyyHHmm
    public string? EDate { get; set; }
}

public class MultiSmsRequest
{
    public List<SmsMessage> Messages { get; set; } = new();
    public string? SDate { get; set; }
    public string? EDate { get; set; }
}

public class SmsResult
{
    public bool IsSuccess { get; set; }
    public string? MessageId { get; set; }
    public string? ErrorMessage { get; set; }
}