namespace Crawler.Core.Interfaces;

/// <summary>
/// Стратегия загрузки.
/// </summary>
public interface IFetchStrategy
{
    Task<int> RunAsync(IReadOnlyList<string> urls, CancellationToken cancellationToken);
}