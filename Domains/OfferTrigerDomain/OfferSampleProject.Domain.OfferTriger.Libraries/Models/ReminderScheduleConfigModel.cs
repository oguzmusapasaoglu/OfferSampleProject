namespace OfferSampleProject.Domain.OfferTriger.Libraries.Models;

public class ReminderScheduleConfigModel
{
    public string CronExpression { get; set; }
    public List<TriggerStepOption> Steps { get; set; }
    public List<string> Channels { get; set; } = new();
}

public class TriggerStepOption
{
    public int Order { get; set; }
    public int DaysAfterQuotation { get; set; }
}