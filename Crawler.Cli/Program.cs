using System.CommandLine;
using Crawler.Cli;

var rootCommand = new RootCommand("Crawl URLs from a file.")
{
    CrawlerArguments.PathArgument,
    CrawlerArguments.StrategyOption,
    CrawlerArguments.StatisticOption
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
    var statistic = parseResult.GetValue(CrawlerArguments.StatisticOption);

    if (!statistic)
        await CrawlerActions.RunCrawler(urls, strategy, cancellationToken);
    else
        await CrawlerActions.RunCrawlerWithStatistics(urls, strategy, cancellationToken);

    return 0;
});

var parseResult = rootCommand.Parse(args);

return await parseResult.InvokeAsync();