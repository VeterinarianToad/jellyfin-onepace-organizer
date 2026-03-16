using JWueller.Jellyfin.OnePace;
using MediaBrowser.Common.Plugins;
using MediaBrowser.Controller;
using MediaBrowser.Controller.Entities.TV;
using MediaBrowser.Controller.Plugins;
using MediaBrowser.Controller.Providers;
using MediaBrowser.Model.Entities;
using MediaBrowser.Model.Providers;
using Microsoft.Extensions.DependencyInjection;

// ── 10.11 DI registration ────────────────────────────────────────────────────
//
// Jellyfin 10.10+ uses IPluginServiceRegistrator instead of the old
// IServerEntryPoint approach. This is the correct pattern for 10.11.
//
// Key changes from older plugins:
//   - No IServerEntryPoint
//   - No manual RunAsync / Dispose
//   - Use AddHttpClient for typed/named HTTP clients
//   - IMemoryCache is registered by the host; just inject it
// ─────────────────────────────────────────────────────────────────────────────

namespace JWueller.Jellyfin.OnePace;

/// <summary>
/// Registers all One Pace services with Jellyfin's DI container.
/// IPluginServiceRegistrator is the correct interface for Jellyfin 10.10+/10.11.
/// </summary>
public class ServiceRegistration : IPluginServiceRegistrator
{
    public void RegisterServices(IServiceCollection serviceCollection, IServerApplicationHost applicationHost)
    {
        // Named HTTP clients for each image provider (allows individual timeouts if needed)
        serviceCollection
            .AddHttpClient(nameof(SeriesImageProvider))
            .ConfigureHttpClient(c => c.DefaultRequestHeaders.UserAgent.ParseAdd(
                "JellyfinOnePacePlugin/3.0 (+https://github.com/jwueller/jellyfin-plugin-onepace)"));

        serviceCollection
            .AddHttpClient(nameof(SeasonImageProvider))
            .ConfigureHttpClient(c => c.DefaultRequestHeaders.UserAgent.ParseAdd(
                "JellyfinOnePacePlugin/3.0 (+https://github.com/jwueller/jellyfin-plugin-onepace)"));

        serviceCollection
            .AddHttpClient(nameof(EpisodeImageProvider))
            .ConfigureHttpClient(c => c.DefaultRequestHeaders.UserAgent.ParseAdd(
                "JellyfinOnePacePlugin/3.0 (+https://github.com/jwueller/jellyfin-plugin-onepace)"));

        // HTTP client used by the data repository for GraphQL calls
        serviceCollection
            .AddHttpClient(nameof(WebRepository))
            .ConfigureHttpClient(c =>
            {
                c.DefaultRequestHeaders.UserAgent.ParseAdd(
                    "JellyfinOnePacePlugin/3.0 (+https://github.com/jwueller/jellyfin-plugin-onepace)");
                c.Timeout = System.TimeSpan.FromSeconds(30);
            });

        // Core repository (singleton — caches data for 6 h)
        serviceCollection.AddSingleton<WebRepository>();

        // Metadata providers
        serviceCollection.AddScoped<IRemoteMetadataProvider<Series, SeriesInfo>, SeriesMetadataProvider>();
        serviceCollection.AddScoped<IRemoteMetadataProvider<Season, SeasonInfo>, SeasonMetadataProvider>();
        serviceCollection.AddScoped<IRemoteMetadataProvider<Episode, EpisodeInfo>, EpisodeMetadataProvider>();

        // Image providers
        serviceCollection.AddScoped<IRemoteImageProvider, SeriesImageProvider>();
        serviceCollection.AddScoped<IRemoteImageProvider, SeasonImageProvider>();
        serviceCollection.AddScoped<IRemoteImageProvider, EpisodeImageProvider>();

        // External ID
        serviceCollection.AddSingleton<IExternalId, OnePaceExternalId>();
    }
}
