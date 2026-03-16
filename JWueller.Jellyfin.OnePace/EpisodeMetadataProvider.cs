using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MediaBrowser.Controller.Entities.TV;
using MediaBrowser.Controller.Providers;
using MediaBrowser.Model.Providers;
using Microsoft.Extensions.Logging;

namespace JWueller.Jellyfin.OnePace;

/// <summary>
/// Provides episode-level metadata.
///
/// 10.11 compatibility notes:
///   - EpisodeInfo.Path still works for filename-based parsing.
///   - EpisodeInfo.IndexNumber / ParentIndexNumber unchanged.
///   - PersonInfo.set_Type was removed in 10.9; we never set it here so no impact.
/// </summary>
public class EpisodeMetadataProvider : IRemoteMetadataProvider<Episode, EpisodeInfo>
{
    private readonly WebRepository _repository;
    private readonly ILogger<EpisodeMetadataProvider> _logger;

    public string Name => Plugin.StaticName;

    public EpisodeMetadataProvider(WebRepository repository, ILogger<EpisodeMetadataProvider> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<MetadataResult<Episode>> GetMetadata(EpisodeInfo info, CancellationToken ct)
    {
        var result = new MetadataResult<Episode>();

        var fileName = Path.GetFileNameWithoutExtension(info.Path);
        if (string.IsNullOrEmpty(fileName)) return result;

        int arcPart, episodePart;

        // Strategy 1: parse both parts from filename
        if (!OnePaceFilenameParser.TryParseEpisodeParts(fileName, out arcPart, out episodePart))
        {
            // Strategy 2: arc from filename + episode from Jellyfin's IndexNumber
            if (!OnePaceFilenameParser.TryParseArcRef(fileName, out arcPart))
                return result;

            episodePart = info.IndexNumber ?? 0;
            if (episodePart == 0) return result;
        }

        var episode = await _repository.FindEpisodeAsync(arcPart, episodePart, ct).ConfigureAwait(false);
        if (episode is null) return result;

        var translation = episode.GetBestTranslation(info.MetadataLanguage);

        // Parse release year
        int? releaseYear = null;
        if (episode.Released is { Length: >= 4 } &&
            int.TryParse(episode.Released[..4], out var year))
            releaseYear = year;

        var item = new Episode
        {
            Name = translation?.Title ?? episode.InvariantTitle ?? $"Episode {episode.Part}",
            Overview = translation?.Description,
            IndexNumber = episode.Part,
            ParentIndexNumber = arcPart,
            ProviderIds = new Dictionary<string, string>
            {
                [OnePaceExternalId.ProviderKey] = $"episode:{arcPart}:{episode.Part}"
            }
        };

        // 10.11: PremiereDate / ProductionYear unchanged
        if (episode.Released is not null &&
            DateTimeOffset.TryParse(episode.Released, out var aired))
        {
            item.PremiereDate = aired.UtcDateTime;
            item.ProductionYear = aired.Year;
        }
        else if (releaseYear.HasValue)
        {
            item.ProductionYear = releaseYear;
        }

        if (episode.Runtime.HasValue)
            item.RunTimeTicks = TimeSpan.FromMinutes(episode.Runtime.Value).Ticks;

        result.HasMetadata = true;
        result.Item = item;

        return result;
    }

    public async Task<IEnumerable<RemoteSearchResult>> GetSearchResults(EpisodeInfo searchInfo, CancellationToken ct)
        => Array.Empty<RemoteSearchResult>();

    public Task<HttpResponseMessage> GetImageResponse(string url, CancellationToken ct)
        => throw new NotImplementedException();
}
