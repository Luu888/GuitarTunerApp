using GuitarTuner.Core.Domain;

namespace GuitarTuner.Mobile.ViewModels;

internal static class NoteFormatter
{
    private const string Subscripts = "₀₁₂₃₄₅₆₇₈₉";

    /// <summary>Formats a note with a subscript octave, e.g. "F♯₃".</summary>
    public static string WithSubscript(Note note) =>
        note.Octave is >= 0 and < 10 ? $"{note.Name}{Subscripts[note.Octave]}" : note.ToString();

    public static string Describe(TuningPreset preset) =>
        string.Join(' ', preset.Strings.Select(WithSubscript));
}
