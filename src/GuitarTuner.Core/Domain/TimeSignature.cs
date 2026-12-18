namespace GuitarTuner.Core.Domain;

public readonly record struct TimeSignature(int BeatsPerBar, int BeatUnit)
{
    public static IReadOnlyList<TimeSignature> Supported { get; } =
        [new(2, 4), new(3, 4), new(4, 4), new(6, 8)];

    public static TimeSignature Common => new(4, 4);

    public override string ToString() => $"{BeatsPerBar}/{BeatUnit}";
}
