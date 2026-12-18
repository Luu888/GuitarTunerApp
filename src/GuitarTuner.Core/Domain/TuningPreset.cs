namespace GuitarTuner.Core.Domain;

/// <summary>A named set of open-string notes, ordered from the lowest to the highest string.</summary>
public sealed record TuningPreset
{
    public const int MinStrings = 4;
    public const int MaxStrings = 8;

    private TuningPreset(string name, IReadOnlyList<Note> strings, bool isBuiltIn)
    {
        Name = name;
        Strings = strings;
        IsBuiltIn = isBuiltIn;
    }

    public string Name { get; }

    public IReadOnlyList<Note> Strings { get; }

    public bool IsBuiltIn { get; }

    public static TuningPreset Create(string name, IEnumerable<Note> strings, bool isBuiltIn = false)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(strings);
        var notes = strings.ToArray();
        if (notes.Length is < MinStrings or > MaxStrings)
            throw new TuningFormatException(TuningFormatError.InvalidStringCount, notes.Length.ToString(System.Globalization.CultureInfo.InvariantCulture));
        return new TuningPreset(name.Trim(), notes, isBuiltIn);
    }

    /// <summary>Creates a preset from comma-separated notation, e.g. "D2,A2,D3,G3,B3,E4".</summary>
    public static TuningPreset Parse(string name, string notes, bool isBuiltIn = false)
    {
        ArgumentNullException.ThrowIfNull(notes);
        var parsed = notes
            .Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
            .Select(Note.Parse);
        return Create(name, parsed, isBuiltIn);
    }

    /// <summary>The notation accepted by <see cref="Parse"/>.</summary>
    public string ToNotation() => string.Join(',', Strings);

    public bool NameEquals(string other) => Name.Equals(other, StringComparison.OrdinalIgnoreCase);
}
