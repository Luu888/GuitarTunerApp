namespace GuitarTuner.Core.Domain;

public static class ChordLibrary
{
    public const int Strings = 6;
    public const int VisibleFrets = 4;

    public static IReadOnlyList<Chord> All { get; } =
    [
        new("C", "C – E – G", [-1, 3, 2, 0, 1, 0]),
        new("G", "G – B – D", [3, 2, 0, 0, 0, 3]),
        new("D", "D – F♯ – A", [-1, -1, 0, 2, 3, 2]),
        new("A", "A – C♯ – E", [-1, 0, 2, 2, 2, 0]),
        new("E", "E – G♯ – B", [0, 2, 2, 1, 0, 0]),
        new("Am", "A – C – E", [-1, 0, 2, 2, 1, 0]),
        new("Em", "E – G – B", [0, 2, 2, 0, 0, 0]),
        new("Dm", "D – F – A", [-1, -1, 0, 2, 3, 1]),
        new("F", "F – A – C", [1, 3, 3, 2, 1, 1]),
        new("G7", "G – B – D – F", [3, 2, 0, 0, 0, 1]),
    ];
}
