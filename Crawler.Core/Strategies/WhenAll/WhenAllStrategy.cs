using Crawler.Core.Interfaces;

namespace Crawler.Core.Strategies.WhenAll;

public sealed class WhenAllStrategy(IFetcher fetcher) : IFetchStrategy
{
    public async Task<int> RunAsync(IReadOnlyList<string> urls, CancellationToken cancellationToken)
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

        return failed;
    }
}