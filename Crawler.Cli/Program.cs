using System.CommandLine;
using Crawler.Cli;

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

    return 0;
});

var parseResult = rootCommand.Parse(args);

return await parseResult.InvokeAsync();