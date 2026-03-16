using System.Text.Json.Serialization;

namespace JWueller.Jellyfin.OnePace;

// ── Arc / Season ────────────────────────────────────────────────────────────

public record ArcCoverImage(
    [property: JsonPropertyName("src")] string? Src
);

public record ArcTranslation(
    [property: JsonPropertyName("language_code")] string LanguageCode,
    [property: JsonPropertyName("title")] string? Title,
    [property: JsonPropertyName("description")] string? Description
);

public record Arc(
    [property: JsonPropertyName("part")] int Part,
    [property: JsonPropertyName("invariant_title")] string? InvariantTitle,
    [property: JsonPropertyName("cover_image")] ArcCoverImage? CoverImage,
    [property: JsonPropertyName("translations")] ArcTranslation[]? Translations
);

// ── Episode ─────────────────────────────────────────────────────────────────

public record EpisodeCoverImage(
    [property: JsonPropertyName("src")] string? Src
);

public record EpisodeTranslation(
    [property: JsonPropertyName("language_code")] string LanguageCode,
    [property: JsonPropertyName("title")] string? Title,
    [property: JsonPropertyName("description")] string? Description
);

public record Episode(
    [property: JsonPropertyName("part")] int Part,
    [property: JsonPropertyName("invariant_title")] string? InvariantTitle,
    [property: JsonPropertyName("manga_chapters")] string? MangaChapters,
    [property: JsonPropertyName("released")] string? Released,
    [property: JsonPropertyName("runtime")] int? Runtime,
    [property: JsonPropertyName("cover_image")] EpisodeCoverImage? CoverImage,
    [property: JsonPropertyName("translations")] EpisodeTranslation[]? Translations,
    [property: JsonPropertyName("arc")] ArcRef? ArcRef
);

public record ArcRef(
    [property: JsonPropertyName("part")] int Part
);

// ── Root response ────────────────────────────────────────────────────────────

public record GraphQlData(
    [property: JsonPropertyName("arcs")] Arc[]? Arcs,
    [property: JsonPropertyName("episodes")] Episode[]? Episodes
);

public record GraphQlResponse(
    [property: JsonPropertyName("data")] GraphQlData? Data
);
