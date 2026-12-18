using System.CommandLine;
using Crawler.Core.Strategies;

namespace Crawler.Cli;

public static class CrawlerArguments
{
    public static readonly Argument<FileInfo> PathArgument = new("path")
    {
        Description = "The path to a file to read URLs from."
    };

    public static readonly Option<Strategy> StrategyOption = new("--strategy")
    {
        Description = "The option for which to read URLs from.",
        Required = true
    };

    public static readonly Option<bool> StatisticOption = new("--stats")
    {
        Description = "The option for enable statistics of crawling."
    };

    static CrawlerArguments()
    {
        PathArgument.AcceptExistingOnly();
    }
}