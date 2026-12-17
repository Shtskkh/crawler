namespace Crawler.Core.Interfaces;

/// <summary>
/// Стратегия загрузки.
/// </summary>
public interface IFetchStrategy
{
    Task RunAsync(IReadOnlyList<string> urls, int maxConcurrency, CancellationToken cancellationToken);
}