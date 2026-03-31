namespace OfferSampleProject.Core.Communication.Sms.Models;

public class SmsSettings
{
    public string UserName { get; set; } = default!;
    public string PassWord { get; set; } = default!;
    public string CompanyCode { get; set; } = default!;
    public string Originator { get; set; } = default!;
    public string Developer { get; set; } = "xVer.2016";
    public string Version { get; set; } = "2";
    public string BaseUrl { get; set; } = "https://gateway.3gbilisim.com/BulkWebService.asmx/JsonMultiSMS";
}