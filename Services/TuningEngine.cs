using GuitarTuner.Models;

namespace GuitarTuner.Services;

public static class TuningEngine
{
    private static readonly string[] NoteNames = ["C", "C♯", "D", "D♯", "E", "F", "F♯", "G", "G♯", "A", "A♯", "B"];

    public static TuningResult FromFrequency(float frequency, TuningPreset preset, float a4 = 440f)
    {
        if (!float.IsFinite(frequency) || frequency <= 0) throw new ArgumentOutOfRangeException(nameof(frequency));
        var midi = (int)Math.Round(69 + 12 * Math.Log2(frequency / a4));
        var noteFrequency = (float)(a4 * Math.Pow(2, (midi - 69) / 12.0));
        var cents = (float)(1200 * Math.Log2(frequency / noteFrequency));
        var noteIndex = ((midi % 12) + 12) % 12;
        var octave = (int)Math.Floor(midi / 12.0) - 1;
        var nearest = preset.Strings.OrderBy(s => Math.Abs(1200 * Math.Log2(frequency / (s.Frequency * a4 / 440f)))).First();
        var targetFrequency = nearest.Frequency * a4 / 440f;
        var stringCents = 1200 * Math.Log2(frequency / targetFrequency);
        var stringName = Math.Abs(stringCents) <= 100 ? nearest.DisplayName : null;
        return new TuningResult(NoteNames[noteIndex], octave, frequency, cents, stringName);
    }

    public static float CentsFromTarget(float frequency, float targetFrequency) =>
        (float)(1200 * Math.Log2(frequency / targetFrequency));
}
