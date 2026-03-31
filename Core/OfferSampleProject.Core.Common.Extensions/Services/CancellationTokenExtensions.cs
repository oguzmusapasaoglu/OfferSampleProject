namespace OfferSampleProject.Core.Common.Extensions.Services;

public class CancellationTokenExtensions
{
    public static CancellationToken GetCancellationToken(int timeMs = 100)
    {
        CancellationTokenSource source = new CancellationTokenSource(timeMs);
        CancellationToken cancellationToken = source.Token;
        return cancellationToken;
    }
}
