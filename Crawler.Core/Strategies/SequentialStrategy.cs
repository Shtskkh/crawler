using Crawler.Core.Interfaces;

namespace Crawler.Core.Strategies;

/// <summary>
/// Стратегия последовательной обработки каждого URL.
/// </summary>
public sealed class SequentialStrategy(IFetcher fetcher) : IFetchStrategy
{
    public async Task RunAsync(IReadOnlyList<string> urls, int maxConcurrency, CancellationToken cancellationToken)
    {
        var failed = 0;
        foreach (var url in urls)
        {
            try
            {
                await fetcher.FetchAsync(url, cancellationToken);
            }
            catch (HttpRequestException e)
            {
                failed++;
            }
        }

        Console.WriteLine($"Failed: {failed}");
    }
}