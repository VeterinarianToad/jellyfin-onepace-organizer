using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace JWueller.Jellyfin.OnePace;

/// <summary>
/// Fetches and caches metadata from the One Pace GraphQL API.
/// Compatible with Jellyfin 10.11.x (IHttpClientFactory injection, no breaking API changes here).
/// </summary>
public class WebRepository
{
    private const string ApiUrl = "https://onepace.net/api/graphql";
    private const string CacheKey = "onepace_metadata";
    private static readonly TimeSpan CacheDuration = TimeSpan.FromHours(6);

    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IMemoryCache _memoryCache;
    private readonly ILogger<WebRepository> _logger;

    public WebRepository(
        IHttpClientFactory httpClientFactory,
        IMemoryCache memoryCache,
        ILogger<WebRepository> logger)
    {
        _httpClientFactory = httpClientFactory;
        _memoryCache = memoryCache;
        _logger = logger;
    }

    // ── Public accessors ─────────────────────────────────────────────────────

    public async Task<IReadOnlyList<Arc>> GetArcsAsync(CancellationToken ct)
    {
        var data = await FetchMetadataAsync(ct).ConfigureAwait(false);
        return data.Arcs ?? Array.Empty<Arc>();
    }

    public async Task<IReadOnlyList<Episode>> GetEpisodesAsync(CancellationToken ct)
    {
        var data = await FetchMetadataAsync(ct).ConfigureAwait(false);
        return data.Episodes ?? Array.Empty<Episode>();
    }

    public async Task<Arc?> FindArcAsync(int part, CancellationToken ct)
    {
        foreach (var arc in await GetArcsAsync(ct).ConfigureAwait(false))
            if (arc.Part == part) return arc;
        return null;
    }

    public async Task<Episode?> FindEpisodeAsync(int arcPart, int episodePart, CancellationToken ct)
    {
        foreach (var ep in await GetEpisodesAsync(ct).ConfigureAwait(false))
            if (ep.ArcRef?.Part == arcPart && ep.Part == episodePart) return ep;
        return null;
    }

    // ── Internal fetcher ─────────────────────────────────────────────────────

    private async Task<GraphQlData> FetchMetadataAsync(CancellationToken ct)
    {
        return await _memoryCache.GetOrCreateAsync(CacheKey, async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = CacheDuration;

            try
            {
                var client = _httpClientFactory.CreateClient(nameof(WebRepository));

                const string query = """
                    {
                      arcs {
                        part
                        invariant_title
                        cover_image { src }
                        translations {
                          language_code
                          title
                          description
                        }
                      }
                      episodes {
                        part
                        invariant_title
                        manga_chapters
                        released
                        runtime
                        cover_image { src }
                        translations {
                          language_code
                          title
                          description
                        }
                        arc { part }
                      }
                    }
                    """;

                var payload = JsonSerializer.Serialize(new { query });
                using var content = new StringContent(payload, Encoding.UTF8, "application/json");
                using var response = await client.PostAsync(ApiUrl, content, ct).ConfigureAwait(false);
                response.EnsureSuccessStatusCode();

                var result = await response.Content
                    .ReadFromJsonAsync<GraphQlResponse>(cancellationToken: ct)
                    .ConfigureAwait(false);

                if (result?.Data is null)
                {
                    _logger.LogError(
                        "Could not find the One Pace metadata. Please report a bug at " +
                        "https://github.com/jwueller/jellyfin-plugin-onepace if this happened on the latest version");
                    return new GraphQlData(Array.Empty<Arc>(), Array.Empty<Episode>());
                }

                return result.Data;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Could not find the One Pace metadata. Please report a bug at " +
                    "https://github.com/jwueller/jellyfin-plugin-onepace if this happened on the latest version");
                return new GraphQlData(Array.Empty<Arc>(), Array.Empty<Episode>());
            }
        }).ConfigureAwait(false) ?? new GraphQlData(null, null);
    }
}
