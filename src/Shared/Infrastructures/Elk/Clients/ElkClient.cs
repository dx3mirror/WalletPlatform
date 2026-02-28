using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Options;
using WalletPlatform.Shared.Infrastructures.Elk.Options;

namespace WalletPlatform.Shared.Infrastructures.Elk.Clients;

internal sealed class ElkClient : IElkClient
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    private readonly HttpClient _httpClient;
    private readonly string _indexPrefix;

    public ElkClient(HttpClient httpClient, IOptions<ElkOptions> options)
    {
        _httpClient = httpClient;
        string configuredPrefix = options.Value.IndexPrefix.Trim().ToLowerInvariant();
        _indexPrefix = configuredPrefix.TrimEnd('-');
    }

    public async Task IndexAsync<TDocument>(
        string index,
        TDocument document,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(index);
        ArgumentNullException.ThrowIfNull(document);

        var content = JsonSerializer.Serialize(document, JsonOptions);
        using var request = new HttpRequestMessage(HttpMethod.Post, $"{NormalizeIndex(index)}/_doc")
        {
            Content = new StringContent(content, Encoding.UTF8, "application/json")
        };

        using HttpResponseMessage response = await _httpClient.SendAsync(request, cancellationToken).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
    }

    public async Task BulkIndexAsync<TDocument>(
        string index,
        IReadOnlyCollection<TDocument> documents,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(index);
        ArgumentNullException.ThrowIfNull(documents);

        if (documents.Count == 0)
        {
            return;
        }

        string fullIndex = NormalizeIndex(index);
        string payload = BuildBulkPayload(fullIndex, documents);

        using var request = new HttpRequestMessage(HttpMethod.Post, "_bulk")
        {
            Content = new StringContent(payload, Encoding.UTF8, "application/x-ndjson")
        };

        using HttpResponseMessage response = await _httpClient.SendAsync(request, cancellationToken).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
    }

    private string NormalizeIndex(string index)
    {
        string normalized = index.Trim().ToLowerInvariant();
        return normalized.StartsWith($"{_indexPrefix}-", StringComparison.Ordinal)
            ? normalized
            : $"{_indexPrefix}-{normalized}";
    }

    private static string BuildBulkPayload<TDocument>(string fullIndex, IReadOnlyCollection<TDocument> documents)
    {
        var sb = new StringBuilder(capacity: Math.Max(documents.Count * 80, 256));

        foreach (TDocument document in documents)
        {
            sb.Append("{\"index\":{\"_index\":\"")
                .Append(fullIndex)
                .Append("\"}}")
                .Append('\n')
                .Append(JsonSerializer.Serialize(document, JsonOptions))
                .Append('\n');
        }

        return sb.ToString();
    }
}
