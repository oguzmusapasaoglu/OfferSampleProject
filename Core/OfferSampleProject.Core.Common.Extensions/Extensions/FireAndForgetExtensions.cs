using Microsoft.Extensions.Logging;

public static  class FireAndForgetExtensions
{
    public static void FireAndForget(this Task task, ILogger logger)
    {
        task.ContinueWith(t =>
        {
            if (t.Exception != null)
                logger.LogError(t.Exception, "Fire-and-forget task failed.");
        }, TaskContinuationOptions.OnlyOnFaulted);
    }
}
