using Crawler.Core.Interfaces;

namespace Crawler.Core.Strategies;

public sealed class WhenAllStrategy(IFetcher fetcher) : IFetchStrategy
{
    public async Task RunAsync(IReadOnlyList<string> urls, int maxConcurrency, CancellationToken cancellationToken)
    {
        var failed = 0;

        var tasks = urls.Select(async url =>
        {
            try
            {
                await fetcher.FetchAsync(url, cancellationToken);
            }
            catch (HttpRequestException)
            {
                failed++;
            }
        });

        await Task.WhenAll(tasks);

        Console.WriteLine($"Failed: {failed}");
    }
}