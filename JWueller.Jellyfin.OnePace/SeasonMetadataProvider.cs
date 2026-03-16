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
/// Provides arc-level (season) metadata.
///
/// 10.11 compatibility note:
///   SeasonInfo.Path is still available. We derive the arc part from the folder name,
///   which has not changed between 10.9 and 10.11.
/// </summary>
public class SeasonMetadataProvider : IRemoteMetadataProvider<Season, SeasonInfo>
{
    private readonly WebRepository _repository;
    private readonly ILogger<SeasonMetadataProvider> _logger;

    public string Name => Plugin.StaticName;

    public SeasonMetadataProvider(WebRepository repository, ILogger<SeasonMetadataProvider> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<MetadataResult<Season>> GetMetadata(SeasonInfo info, CancellationToken ct)
    {
        var result = new MetadataResult<Season>();

        var folderName = Path.GetFileName(info.Path?.TrimEnd(Path.DirectorySeparatorChar));
        if (string.IsNullOrEmpty(folderName)) return result;

        if (!OnePaceFilenameParser.TryParseArcPart(folderName, out var arcPart))
            return result;

        var arc = await _repository.FindArcAsync(arcPart, ct).ConfigureAwait(false);
        if (arc is null) return result;

        var translation = arc.GetBestTranslation(info.MetadataLanguage);

        result.HasMetadata = true;
        result.Item = new Season
        {
            Name = translation?.Title ?? arc.InvariantTitle ?? $"Arc {arc.Part}",
            Overview = translation?.Description,
            IndexNumber = arc.Part,
            ProviderIds = new Dictionary<string, string>
            {
                [OnePaceExternalId.ProviderKey] = $"arc:{arc.Part}"
            }
        };

        return result;
    }

    public async Task<IEnumerable<RemoteSearchResult>> GetSearchResults(SeasonInfo searchInfo, CancellationToken ct)
        => Array.Empty<RemoteSearchResult>();

    public Task<HttpResponseMessage> GetImageResponse(string url, CancellationToken ct)
        => throw new NotImplementedException();
}
