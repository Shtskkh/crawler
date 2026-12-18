using System.CommandLine;
using System.Diagnostics;
using Crawler.Cli;
using Crawler.Core;

var rootCommand = new RootCommand("Crawl URLs from a file.")
{
    CrawlerArguments.PathArgument,
    CrawlerArguments.StrategyOption
};

rootCommand.SetAction(async (parseResult, cancellationToken) =>
{
    var fileInfo = parseResult.GetRequiredValue(CrawlerArguments.PathArgument);
    var path = fileInfo.FullName;

    var urls = (await File.ReadAllLinesAsync(path, cancellationToken))
        .Where(url => !string.IsNullOrWhiteSpace(url))
        .ToArray();

    Console.WriteLine($"Found {urls.Length} URLs.");

    var strategy = parseResult.GetRequiredValue(CrawlerArguments.StrategyOption);
    using var httpClient = new HttpClient();

    var crawler = new WebCrawler(httpClient, strategy);

    var stopWatch = Stopwatch.StartNew();

    await crawler.CrawlAsync(urls, cancellationToken);

    stopWatch.Stop();

    Console.WriteLine($"Done in {stopWatch.Elapsed.TotalSeconds:F1}s");

    return 0;
});

var parseResult = rootCommand.Parse(args);

return await parseResult.InvokeAsync();