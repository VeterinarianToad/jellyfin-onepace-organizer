using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MediaBrowser.Controller.Entities;
using MediaBrowser.Controller.Entities.TV;
using MediaBrowser.Controller.Providers;
using MediaBrowser.Model.Entities;
using MediaBrowser.Model.Providers;
using Microsoft.Extensions.Logging;

namespace JWueller.Jellyfin.OnePace;

// ── Series Image Provider ────────────────────────────────────────────────────

/// <summary>
/// Series-level image provider (poster / thumb).
/// 10.11 note: IRemoteImageProvider interface unchanged.
/// </summary>
public class SeriesImageProvider : IRemoteImageProvider
{
    private readonly IHttpClientFactory _httpClientFactory;

    public string Name => Plugin.StaticName;

    public SeriesImageProvider(IHttpClientFactory httpClientFactory)
        => _httpClientFactory = httpClientFactory;

    public bool Supports(BaseItem item) => item is Series;

    public IEnumerable<ImageType> GetSupportedImages(BaseItem item)
        => new[] { ImageType.Primary };

    public Task<IEnumerable<RemoteImageInfo>> GetImages(BaseItem item, CancellationToken ct)
        => Task.FromResult<IEnumerable<RemoteImageInfo>>(Array.Empty<RemoteImageInfo>());

    public Task<HttpResponseMessage> GetImageResponse(string url, CancellationToken ct)
        => _httpClientFactory.CreateClient(nameof(SeriesImageProvider)).GetAsync(url, ct);
}

// ── Season (Arc) Image Provider ──────────────────────────────────────────────

/// <summary>
/// Arc-level cover art provider.
/// </summary>
public class SeasonImageProvider : IRemoteImageProvider
{
    private readonly WebRepository _repository;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<SeasonImageProvider> _logger;

    public string Name => Plugin.StaticName;

    public SeasonImageProvider(
        WebRepository repository,
        IHttpClientFactory httpClientFactory,
        ILogger<SeasonImageProvider> logger)
    {
        _repository = repository;
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    public bool Supports(BaseItem item) => item is Season;

    public IEnumerable<ImageType> GetSupportedImages(BaseItem item)
        => new[] { ImageType.Primary };

    public async Task<IEnumerable<RemoteImageInfo>> GetImages(BaseItem item, CancellationToken ct)
    {
        var results = new List<RemoteImageInfo>();

        if (item is not Season season) return results;

        var folderName = Path.GetFileName(
            (season.Path ?? string.Empty).TrimEnd(Path.DirectorySeparatorChar));

        if (!OnePaceFilenameParser.TryParseArcPart(folderName, out var arcPart))
            return results;

        var arc = await _repository.FindArcAsync(arcPart, ct).ConfigureAwait(false);
        if (arc?.CoverImage?.Src is { } src)
        {
            results.Add(new RemoteImageInfo
            {
                ProviderName = Name,
                Type = ImageType.Primary,
                Url = src
            });
        }

        return results;
    }

    public Task<HttpResponseMessage> GetImageResponse(string url, CancellationToken ct)
        => _httpClientFactory.CreateClient(nameof(SeasonImageProvider)).GetAsync(url, ct);
}

// ── Episode Image Provider ───────────────────────────────────────────────────

/// <summary>
/// Episode-level thumbnail provider.
/// </summary>
public class EpisodeImageProvider : IRemoteImageProvider
{
    private readonly WebRepository _repository;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<EpisodeImageProvider> _logger;

    public string Name => Plugin.StaticName;

    public EpisodeImageProvider(
        WebRepository repository,
        IHttpClientFactory httpClientFactory,
        ILogger<EpisodeImageProvider> logger)
    {
        _repository = repository;
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    public bool Supports(BaseItem item) => item is Episode;

    public IEnumerable<ImageType> GetSupportedImages(BaseItem item)
        => new[] { ImageType.Primary };

    public async Task<IEnumerable<RemoteImageInfo>> GetImages(BaseItem item, CancellationToken ct)
    {
        var results = new List<RemoteImageInfo>();

        if (item is not Episode episode) return results;

        var fileName = Path.GetFileNameWithoutExtension(episode.Path ?? string.Empty);

        int arcPart, episodePart;

        if (!OnePaceFilenameParser.TryParseEpisodeParts(fileName, out arcPart, out episodePart))
        {
            if (!OnePaceFilenameParser.TryParseArcRef(fileName, out arcPart))
                return results;
            episodePart = episode.IndexNumber ?? 0;
            if (episodePart == 0) return results;
        }

        var ep = await _repository.FindEpisodeAsync(arcPart, episodePart, ct).ConfigureAwait(false);
        if (ep?.CoverImage?.Src is { } src)
        {
            results.Add(new RemoteImageInfo
            {
                ProviderName = Name,
                Type = ImageType.Primary,
                Url = src
            });
        }

        return results;
    }

    public Task<HttpResponseMessage> GetImageResponse(string url, CancellationToken ct)
        => _httpClientFactory.CreateClient(nameof(EpisodeImageProvider)).GetAsync(url, ct);
}
