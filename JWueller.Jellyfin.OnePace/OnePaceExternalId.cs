using MediaBrowser.Controller.Entities.TV;
using MediaBrowser.Controller.Providers;
using MediaBrowser.Model.Entities;
using MediaBrowser.Model.Providers;

namespace JWueller.Jellyfin.OnePace;

/// <summary>
/// Registers the One Pace provider key so Jellyfin shows it in the
/// "External IDs" section of the metadata editor.
///
/// 10.11 compatibility: IExternalId interface unchanged.
/// </summary>
public class OnePaceExternalId : IExternalId
{
    public const string ProviderKey = "OnePace";

    public string ProviderName => Plugin.StaticName;

    public string Key => ProviderKey;

    /// <summary>
    /// 10.11 note: ExternalIdMediaType enum unchanged.
    /// </summary>
    public ExternalIdMediaType? Type => null;

    public string UrlFormatString => "https://onepace.net/watch/{0}";

    public bool Supports(IHasProviderIds item)
        => item is Series || item is Season || item is Episode;
}
