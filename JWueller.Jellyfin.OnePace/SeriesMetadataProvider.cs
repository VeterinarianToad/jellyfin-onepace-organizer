using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MediaBrowser.Controller.Entities.TV;
using MediaBrowser.Controller.Providers;
using MediaBrowser.Model.Providers;
using Microsoft.Extensions.Logging;

namespace JWueller.Jellyfin.OnePace;

/// <summary>
/// Provides series-level metadata for a One Pace library item.
/// 10.11 compatibility: IRemoteMetadataProvider signature unchanged.
/// </summary>
public class SeriesMetadataProvider : IRemoteMetadataProvider<Series, SeriesInfo>
{
    private readonly WebRepository _repository;
    private readonly ILogger<SeriesMetadataProvider> _logger;

    public string Name => Plugin.StaticName;

    public SeriesMetadataProvider(WebRepository repository, ILogger<SeriesMetadataProvider> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<MetadataResult<Series>> GetMetadata(SeriesInfo info, CancellationToken ct)
    {
        var result = new MetadataResult<Series>();

        // Only handle items whose name looks like One Pace
        if (!IsOnePaceSeries(info.Name)) return result;

        result.HasMetadata = true;
        result.Item = new Series
        {
            Name = "One Pace",
            Overview = "One Pace is a fan project that re-edits the One Piece anime to remove filler and " +
                       "padding, making it more faithful to the manga by Eiichiro Oda.",
            Genres = new[] { "Animation", "Action", "Adventure" },
            Tags = new[] { "One Piece", "Anime", "One Pace" },
            // 10.11: ProviderIds works the same way
            ProviderIds = new Dictionary<string, string>
            {
                [OnePaceExternalId.ProviderKey] = "onepace"
            }
        };

        return result;
    }

    public async Task<IEnumerable<RemoteSearchResult>> GetSearchResults(SeriesInfo searchInfo, CancellationToken ct)
    {
        var results = new List<RemoteSearchResult>();

        if (!IsOnePaceSeries(searchInfo.Name)) return results;

        results.Add(new RemoteSearchResult
        {
            Name = "One Pace",
            SearchProviderName = Name,
            ProviderIds = new Dictionary<string, string>
            {
                [OnePaceExternalId.ProviderKey] = "onepace"
            }
        });

        return results;
    }

    public Task<HttpResponseMessage> GetImageResponse(string url, CancellationToken ct)
        => throw new NotImplementedException();

    private static bool IsOnePaceSeries(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) return false;
        var n = name.Trim();
        return n.Equals("One Pace", StringComparison.OrdinalIgnoreCase) ||
               n.StartsWith("One Pace", StringComparison.OrdinalIgnoreCase);
    }
}
