namespace GuitarTuner.Core.Domain;

public static class BuiltInTunings
{
    public static TuningPreset StandardE { get; } = Define("Standard E", "E2,A2,D3,G3,B3,E4");

    public static IReadOnlyList<TuningPreset> All { get; } =
    [
        StandardE,
        Define("Drop D", "D2,A2,D3,G3,B3,E4"),
        Define("Drop C", "C2,G2,C3,F3,A3,D4"),
        Define("Drop B", "B1,F#2,B2,E3,G#3,C#4"),
        Define("Half Step Down", "D#2,G#2,C#3,F#3,A#3,D#4"),
        Define("D Standard", "D2,G2,C3,F3,A3,D4"),
        Define("Open G", "D2,G2,D3,G3,B3,D4"),
        Define("Open D", "D2,A2,D3,F#3,A3,D4"),
        Define("DADGAD", "D2,A2,D3,G3,A3,D4"),
    ];

    private static TuningPreset Define(string name, string notes) => TuningPreset.Parse(name, notes, isBuiltIn: true);
}
