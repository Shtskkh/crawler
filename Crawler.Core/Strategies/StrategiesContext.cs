using Crawler.Core.Interfaces;

namespace Crawler.Core.Strategies;

public static class StrategiesContext
{
    public static readonly IReadOnlyDictionary<Strategy, Func<IFetcher, IFetchStrategy>> FetchStrategies =
        new Dictionary<Strategy, Func<IFetcher, IFetchStrategy>>
        {
            [Strategy.Sequential] = fetcher => new SequentialStrategy(fetcher),
            [Strategy.WhenAll] = fetcher => new WhenAllStrategy(fetcher)
        };
}