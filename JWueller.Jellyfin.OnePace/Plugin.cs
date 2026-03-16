using System;
using MediaBrowser.Common.Configuration;
using MediaBrowser.Common.Plugins;
using MediaBrowser.Model.Serialization;

namespace JWueller.Jellyfin.OnePace;

/// <summary>
/// One Pace plugin for Jellyfin 10.11.x.
/// Provides metadata and cover art from https://onepace.net/
/// </summary>
public class Plugin : BasePlugin<PluginConfiguration>
{
    public const string StaticName = "One Pace";

    /// <summary>Singleton accessor used by providers.</summary>
    public static Plugin? Instance { get; private set; }

    public override string Name => StaticName;

    public override Guid Id => new Guid("f9d6e8b2-3c4a-4e5f-8d7a-1b2c3d4e5f60");

    public override string Description =>
        "Metadata and cover art integration for the One Pace project (https://onepace.net/).";

    public Plugin(IApplicationPaths applicationPaths, IXmlSerializer xmlSerializer)
        : base(applicationPaths, xmlSerializer)
    {
        Instance = this;
    }
}
