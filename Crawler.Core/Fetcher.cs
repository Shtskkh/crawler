using Crawler.Core.Interfaces;

namespace Crawler.Core;

public sealed class Fetcher(HttpClient httpClient) : IFetcher
{
    public async Task FetchAsync(string url, CancellationToken cancellationToken)
    {
        using var response =
            await httpClient.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
        response.EnsureSuccessStatusCode();

        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        await stream.CopyToAsync(Stream.Null, cancellationToken);
    }
}