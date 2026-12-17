using System.CommandLine;

namespace Crawler.Cli;

public static class CrawlerArgument
{
    public static readonly Argument<FileInfo> PathArgument = new("path")
    {
        Description = "The path to a file to read URLs from."
    };

    static CrawlerArgument()
    {
        PathArgument.AcceptExistingOnly();
    }
}