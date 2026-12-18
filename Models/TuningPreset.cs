namespace GuitarTuner.Models;

public sealed record GuitarString(string Note, int Octave, float Frequency)
{
    public string DisplayName => $"{Note}{Octave}";
}

public sealed record TuningPreset(string Name, string Description, GuitarString[] Strings)
{
    public static IReadOnlyList<TuningPreset> All { get; } =
    [
        new("Standard E", "E₂ A₂ D₃ G₃ B₃ E₄", [new("E",2,82.4069f),new("A",2,110f),new("D",3,146.8324f),new("G",3,195.9977f),new("B",3,246.9417f),new("E",4,329.6276f)]),
        new("Drop D", "D₂ A₂ D₃ G₃ B₃ E₄", [new("D",2,73.4162f),new("A",2,110f),new("D",3,146.8324f),new("G",3,195.9977f),new("B",3,246.9417f),new("E",4,329.6276f)]),
        new("Half Step Down", "D♯₂ G♯₂ C♯₃ F♯₃ A♯₃ D♯₄", [new("D♯",2,77.7817f),new("G♯",2,103.8262f),new("C♯",3,138.5913f),new("F♯",3,184.9972f),new("A♯",3,233.0819f),new("D♯",4,311.1270f)]),
        new("D Standard", "D₂ G₂ C₃ F₃ A₃ D₄", [new("D",2,73.4162f),new("G",2,97.9989f),new("C",3,130.8128f),new("F",3,174.6141f),new("A",3,220f),new("D",4,293.6648f)]),
        new("Open G", "D₂ G₂ D₃ G₃ B₃ D₄", [new("D",2,73.4162f),new("G",2,97.9989f),new("D",3,146.8324f),new("G",3,195.9977f),new("B",3,246.9417f),new("D",4,293.6648f)])
    ];
}
