using System.Globalization;

namespace GuitarTuner.Core.Domain;

/// <summary>A note in twelve-tone equal temperament, identified by its MIDI number (C4 = 60, A4 = 69).</summary>
public readonly record struct Note : IComparable<Note>
{
    private const int SemitonesPerOctave = 12;
    private const int MidiOfA4 = 69;
    private const int MinOctave = 0;
    private const int MaxOctave = 8;

    private static readonly string[] s_names = ["C", "C♯", "D", "D♯", "E", "F", "F♯", "G", "G♯", "A", "A♯", "B"];

    private static readonly Dictionary<string, int> s_pitchClasses = new(StringComparer.OrdinalIgnoreCase)
    {
        ["C"] = 0, ["C#"] = 1, ["Db"] = 1, ["D"] = 2, ["D#"] = 3, ["Eb"] = 3, ["E"] = 4,
        ["F"] = 5, ["F#"] = 6, ["Gb"] = 6, ["G"] = 7, ["G#"] = 8, ["Ab"] = 8, ["A"] = 9,
        ["A#"] = 10, ["Bb"] = 10, ["B"] = 11,
    };

    public Note(int midi) => Midi = midi;

    public int Midi { get; }

    /// <summary>Index of the note within the octave: 0 = C … 11 = B.</summary>
    public int PitchClass => ((Midi % SemitonesPerOctave) + SemitonesPerOctave) % SemitonesPerOctave;

    public int Octave => (int)Math.Floor(Midi / (double)SemitonesPerOctave) - 1;

    /// <summary>Note letter with accidental, without octave, e.g. "F♯".</summary>
    public string Name => s_names[PitchClass];

    public double FrequencyHz(ConcertPitch concertPitch) =>
        concertPitch.Hz * Math.Pow(2, (Midi - MidiOfA4) / (double)SemitonesPerOctave);

    /// <summary>The equal-tempered note closest to <paramref name="frequencyHz"/>.</summary>
    public static Note Nearest(double frequencyHz, ConcertPitch concertPitch)
    {
        if (!double.IsFinite(frequencyHz) || frequencyHz <= 0)
            throw new ArgumentOutOfRangeException(nameof(frequencyHz), frequencyHz, "Frequency must be a positive finite number.");
        return new Note((int)Math.Round(MidiOfA4 + (SemitonesPerOctave * Math.Log2(frequencyHz / concertPitch.Hz))));
    }

    /// <summary>Parses scientific pitch notation such as "E2", "F#3" or "Bb1" (octaves 0–8).</summary>
    public static Note Parse(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        return TryParse(text, out var note) ? note : throw new TuningFormatException(TuningFormatError.InvalidNote, text);
    }

    public static bool TryParse(string? text, out Note note)
    {
        note = default;
        var value = text?.Trim();
        if (string.IsNullOrEmpty(value) || value.Length < 2 || !char.IsAsciiDigit(value[^1])) return false;

        var octave = value[^1] - '0';
        if (octave is < MinOctave or > MaxOctave) return false;
        if (!s_pitchClasses.TryGetValue(value[..^1], out var pitchClass)) return false;

        note = new Note(((octave + 1) * SemitonesPerOctave) + pitchClass);
        return true;
    }

    public int CompareTo(Note other) => Midi.CompareTo(other.Midi);

    public static bool operator <(Note left, Note right) => left.CompareTo(right) < 0;

    public static bool operator >(Note left, Note right) => left.CompareTo(right) > 0;

    public static bool operator <=(Note left, Note right) => left.CompareTo(right) <= 0;

    public static bool operator >=(Note left, Note right) => left.CompareTo(right) >= 0;

    public override string ToString() => string.Create(CultureInfo.InvariantCulture, $"{Name}{Octave}");
}
