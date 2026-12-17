using System.CommandLine;
using System.Diagnostics;
using Crawler.Cli;
using Crawler.Core;
using Crawler.Core.Strategies;

var rootCommand = new RootCommand("Crawl URLs from a file.")
{
    CrawlerArgument.PathArgument
};

rootCommand.SetAction(async (parseResult, cancellationToken) =>
{
    var fileInfo = parseResult.GetRequiredValue(CrawlerArgument.PathArgument);

    var path = fileInfo.FullName;

    var urls = (await File.ReadAllLinesAsync(path, cancellationToken))
        .Where(url => !string.IsNullOrWhiteSpace(url))
        .ToArray();

    Console.WriteLine($"Found {urls.Length} URLs.");

    using var httpClient = new HttpClient();
    var strategy = new SequentialStrategy(new Fetcher(httpClient));

    var stopWatch = Stopwatch.StartNew();

    await strategy.RunAsync(urls, 1, cancellationToken);

    stopWatch.Stop();

    Console.WriteLine($"Done in {stopWatch.Elapsed.TotalSeconds:F1}s");

    return 0;
});

var parseResult = rootCommand.Parse(args);

return await parseResult.InvokeAsync();