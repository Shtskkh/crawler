using Crawler.Core.Interfaces;

namespace Crawler.Core.Strategies.Sequential;

/// <summary>
/// Стратегия последовательной обработки каждого URL.
/// </summary>
public sealed class SequentialStrategy(IFetcher fetcher) : IFetchStrategy
{
    public async Task<int> RunAsync(IReadOnlyList<string> urls, CancellationToken cancellationToken)
    {
        var failed = 0;

        foreach (var url in urls)
        {
            try
            {
                await fetcher.FetchAsync(url, cancellationToken);
            }
            catch (HttpRequestException)
            {
                failed++;
            }
        }

        return failed;
    }
}