using Crawler.Core.Interfaces;
using Crawler.Core.Strategies;
using Crawler.Core.Strategies.Sequential;
using Crawler.Core.Strategies.WhenAll;

namespace Crawler.Core;

public class WebCrawler(HttpClient httpClient, Strategy strategy)
{
    private static readonly IReadOnlyDictionary<Strategy, Func<IFetcher, IFetchStrategy>> FetchStrategies =
        new Dictionary<Strategy, Func<IFetcher, IFetchStrategy>>
        {
            [Strategy.Sequential] = fetcher => new SequentialStrategy(fetcher),
            [Strategy.WhenAll] = fetcher => new WhenAllStrategy(fetcher)
        };

    private readonly IFetchStrategy _strategy = FetchStrategies[strategy](new Fetcher(httpClient));

    public async Task<int> CrawlAsync(string[] urls, CancellationToken cancellationToken)
    {
        return await _strategy.RunAsync(urls, cancellationToken);
    }
}