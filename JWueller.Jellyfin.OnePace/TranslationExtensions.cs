using System;

namespace JWueller.Jellyfin.OnePace;

/// <summary>
/// Extension methods for picking the best available translation
/// from an arc or episode, falling back gracefully.
/// </summary>
public static class TranslationExtensions
{
    /// <summary>
    /// Returns the translation for <paramref name="languageCode"/> if it exists and
    /// has a non-empty title; otherwise falls back to English, then to the first
    /// available translation with a title.
    /// </summary>
    public static ArcTranslation? GetBestTranslation(this Arc arc, string? languageCode)
        => GetBest(arc.Translations, languageCode);

    /// <summary>
    /// Same fallback logic for episode translations.
    /// </summary>
    public static EpisodeTranslation? GetBestTranslation(this Episode episode, string? languageCode)
        => GetBest(episode.Translations, languageCode);

    // ── Private helpers ──────────────────────────────────────────────────────

    private static ArcTranslation? GetBest(ArcTranslation[]? translations, string? languageCode)
    {
        if (translations is null || translations.Length == 0) return null;

        // 1. Exact match
        if (FindArc(translations, languageCode) is { } exact) return exact;

        // 2. English fallback
        if (FindArc(translations, "en") is { } english) return english;

        // 3. First translation with a non-empty title
        foreach (var t in translations)
            if (!string.IsNullOrWhiteSpace(t.Title)) return t;

        return null;
    }

    private static EpisodeTranslation? GetBest(EpisodeTranslation[]? translations, string? languageCode)
    {
        if (translations is null || translations.Length == 0) return null;

        if (FindEp(translations, languageCode) is { } exact) return exact;
        if (FindEp(translations, "en") is { } english) return english;

        foreach (var t in translations)
            if (!string.IsNullOrWhiteSpace(t.Title)) return t;

        return null;
    }

    private static ArcTranslation? FindArc(ArcTranslation[] translations, string? code)
    {
        if (string.IsNullOrEmpty(code)) return null;
        foreach (var t in translations)
            if (t.LanguageCode.Equals(code, StringComparison.OrdinalIgnoreCase) &&
                !string.IsNullOrWhiteSpace(t.Title))
                return t;
        return null;
    }

    private static EpisodeTranslation? FindEp(EpisodeTranslation[] translations, string? code)
    {
        if (string.IsNullOrEmpty(code)) return null;
        foreach (var t in translations)
            if (t.LanguageCode.Equals(code, StringComparison.OrdinalIgnoreCase) &&
                !string.IsNullOrWhiteSpace(t.Title))
                return t;
        return null;
    }
}
