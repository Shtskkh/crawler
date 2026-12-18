namespace Crawler.Core.Interfaces;

/// <summary>
/// Загрузчик.
/// </summary>
public interface IFetcher
{
    Task FetchAsync(string url, CancellationToken cancellationToken);
}