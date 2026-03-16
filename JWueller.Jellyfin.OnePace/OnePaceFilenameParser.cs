using System.Text.RegularExpressions;

namespace JWueller.Jellyfin.OnePace;

/// <summary>
/// Parses One Pace filenames to extract arc/episode identifiers.
///
/// Supported filename patterns:
///   [One Pace][1-7] Romance Dawn [1080p][HASH].mkv      → arc folder (season)
///   [One Pace][1] Romance Dawn 01 [1080p][HASH].mkv     → episode file
/// </summary>
public static partial class OnePaceFilenameParser
{
    // Arc/season folder: "[One Pace][1-7] Romance Dawn [1080p]"
    [GeneratedRegex(@"\[One Pace\]\[(\d+)-\d+\]", RegexOptions.IgnoreCase)]
    private static partial Regex ArcFolderPattern();

    // Episode file: "[One Pace][1] Romance Dawn 01 [1080p]"
    [GeneratedRegex(@"\[One Pace\]\[(\d+)\]\s+.+?\s+(\d+)", RegexOptions.IgnoreCase)]
    private static partial Regex EpisodeFilePattern();

    // Generic episode number after arc reference
    [GeneratedRegex(@"\[One Pace\]\[(\d+)\]", RegexOptions.IgnoreCase)]
    private static partial Regex ArcRefPattern();

    /// <summary>Attempts to extract the arc part number from a folder/filename.</summary>
    public static bool TryParseArcPart(string name, out int arcPart)
    {
        var m = ArcFolderPattern().Match(name);
        if (m.Success)
        {
            arcPart = int.Parse(m.Groups[1].Value);
            return true;
        }

        arcPart = 0;
        return false;
    }

    /// <summary>
    /// Attempts to extract arc part and episode part numbers from an episode filename.
    /// </summary>
    public static bool TryParseEpisodeParts(string name, out int arcPart, out int episodePart)
    {
        var m = EpisodeFilePattern().Match(name);
        if (m.Success)
        {
            arcPart = int.Parse(m.Groups[1].Value);
            episodePart = int.Parse(m.Groups[2].Value);
            return true;
        }

        arcPart = 0;
        episodePart = 0;
        return false;
    }

    /// <summary>
    /// Extracts only the arc reference from a filename (e.g. for episode-level lookups
    /// where the episode number is supplied via Jellyfin's IndexNumber instead).
    /// </summary>
    public static bool TryParseArcRef(string name, out int arcPart)
    {
        var m = ArcRefPattern().Match(name);
        if (m.Success)
        {
            arcPart = int.Parse(m.Groups[1].Value);
            return true;
        }

        arcPart = 0;
        return false;
    }
}
