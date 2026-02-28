using Microsoft.Extensions.Options;
using System.Text;
using WalletPlatform.Shared.Infrastructures.ClickHouse.Options;

namespace WalletPlatform.Shared.Infrastructures.ClickHouse.Clients;

internal sealed class ClickHouseClient : IClickHouseClient
{
    private readonly HttpClient _httpClient;
    private readonly ClickHouseOptions _options;

    public ClickHouseClient(HttpClient httpClient, IOptions<ClickHouseOptions> options)
    {
        _httpClient = httpClient;
        _options = options.Value;
    }

    public async Task<int> ExecuteAsync(string sql, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sql);

        using var request = new HttpRequestMessage(HttpMethod.Post, BuildSqlUri())
        {
            Content = new StringContent(sql, Encoding.UTF8)
        };

        using HttpResponseMessage response = await _httpClient.SendAsync(request, cancellationToken).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();

        return (int)response.StatusCode;
    }

    public async Task<string> QueryRawAsync(string sql, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sql);

        using var request = new HttpRequestMessage(HttpMethod.Post, BuildSqlUri())
        {
            Content = new StringContent(sql, Encoding.UTF8)
        };

        using HttpResponseMessage response = await _httpClient.SendAsync(request, cancellationToken).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
    }

    private Uri BuildSqlUri()
    {
        string separator = _httpClient.BaseAddress!.Query.Length == 0 ? "?" : "&";
        return new Uri($"{_httpClient.BaseAddress}{separator}database={Uri.EscapeDataString(_options.Database)}");
    }
}
