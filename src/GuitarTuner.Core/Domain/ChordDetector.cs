namespace GuitarTuner.Core.Domain;

/// <param name="Root">The chord root.</param>
/// <param name="Symbol">Quality suffix such as "m7"; empty for a major triad.</param>
/// <param name="Bass">The lowest sounding note when it differs from the root (slash chord).</param>
public sealed record ChordMatch(Note Root, string Symbol, Note? Bass)
{
    public string Name => $"{Root.Name}{Symbol}{(Bass is { } bass ? $"/{bass.Name}" : string.Empty)}";
}

/// <summary>Names the chord formed by a set of sounding notes.</summary>
public static class ChordDetector
{
    // Ordered by how common the quality is: ties between equally good readings favour earlier entries.
    private static readonly (string Symbol, int[] Intervals)[] s_qualities =
    [
        (string.Empty, [0, 4, 7]),
        ("m", [0, 3, 7]),
        ("7", [0, 4, 7, 10]),
        ("m7", [0, 3, 7, 10]),
        ("maj7", [0, 4, 7, 11]),
        ("sus4", [0, 5, 7]),
        ("sus2", [0, 2, 7]),
        ("5", [0, 7]),
        ("6", [0, 4, 7, 9]),
        ("m6", [0, 3, 7, 9]),
        ("add9", [0, 2, 4, 7]),
        ("madd9", [0, 2, 3, 7]),
        ("dim", [0, 3, 6]),
        ("dim7", [0, 3, 6, 9]),
        ("m7♭5", [0, 3, 6, 10]),
        ("aug", [0, 4, 8]),
        ("7sus4", [0, 5, 7, 10]),
        ("9", [0, 2, 4, 7, 10]),
        ("m9", [0, 2, 3, 7, 10]),
        ("maj9", [0, 2, 4, 7, 11]),
    ];

    /// <summary>Readings that fit the notes exactly, best first. Empty when nothing matches.</summary>
    public static IReadOnlyList<ChordMatch> Identify(IEnumerable<Note> notes)
    {
        ArgumentNullException.ThrowIfNull(notes);
        var sounding = notes.OrderBy(n => n.Midi).ToArray();
        if (sounding.Length == 0) return [];

        var bass = sounding[0];
        var pitchClasses = sounding.Select(n => n.PitchClass).ToHashSet();
        if (pitchClasses.Count < 2) return [];

        var matches = new List<(ChordMatch Match, int Score)>();
        foreach (var root in pitchClasses)
        {
            var intervals = pitchClasses.Select(pc => (pc - root + 12) % 12).Order().ToArray();
            for (var q = 0; q < s_qualities.Length; q++)
            {
                if (!intervals.SequenceEqual(s_qualities[q].Intervals)) continue;

                var rootNote = sounding.First(n => n.PitchClass == root);
                var inversion = bass.PitchClass != root;
                var match = new ChordMatch(rootNote, s_qualities[q].Symbol, inversion ? bass : null);
                // Root-position readings beat inversions; then the more common quality wins.
                matches.Add((match, (inversion ? 100 : 0) + q));
            }
        }

        return [.. matches.OrderBy(m => m.Score).Select(m => m.Match)];
    }
}
