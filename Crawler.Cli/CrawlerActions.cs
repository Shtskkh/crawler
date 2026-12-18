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

        var failed = await crawler.CrawlAsync(urls, cancellationToken);

        Console.WriteLine($"Failed: {failed}");
    }

    public static async Task RunCrawlerWithStatistics(string[] urls, Strategy strategy,
        CancellationToken cancellationToken)
    {
        using var httpClient = new HttpClient();
        var crawler = new WebCrawler(httpClient, strategy);

        var stopWatch = Stopwatch.StartNew();

        var failed = await crawler.CrawlAsync(urls, cancellationToken);

        stopWatch.Stop();

        Console.WriteLine($"Failed: {failed}");

        Console.WriteLine($"Done in {stopWatch.Elapsed.TotalSeconds:F1}s");
    }
}