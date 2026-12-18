using System.Diagnostics;
using Crawler.Core;
using Crawler.Core.Strategies;

namespace Crawler.Cli;

public static class CrawlerActions
{
    public static async Task RunCrawler(string[] urls, Strategy strategy, CancellationToken cancellationToken)
    {
        using var httpClient = new HttpClient();
        var crawler = new WebCrawler(httpClient, strategy);

        await crawler.CrawlAsync(urls, cancellationToken);
    }

    public static async Task RunCrawlerWithStatistics(string[] urls, Strategy strategy,
        CancellationToken cancellationToken)
    {
        using var httpClient = new HttpClient();
        var crawler = new WebCrawler(httpClient, strategy);

        var stopWatch = Stopwatch.StartNew();

        await crawler.CrawlAsync(urls, cancellationToken);

        stopWatch.Stop();

        Console.WriteLine($"Done in {stopWatch.Elapsed.TotalSeconds:F1}s");
    }
}