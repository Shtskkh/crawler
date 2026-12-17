using System.CommandLine;

namespace Crawler.Cli;

public static class CrawlerOptions
{
    public static readonly Option<FileInfo> PathOption = new("--path")
    {
        Description = "The path to a file to read URLs from.",
        Required = true
    };

    static CrawlerOptions()
    {
        PathOption.AcceptExistingOnly();
    }
}