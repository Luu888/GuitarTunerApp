using GuitarTuner.Core.Domain;

namespace GuitarTuner.Core.Application.Tuning;

public static class TuningAnalyzer
{
    /// <summary>Compares a frequency to the nearest chromatic note and reports the matching open string, if one is within a semitone.</summary>
    public static TuningResult Analyze(double frequencyHz, TuningPreset preset, ConcertPitch concertPitch)
    {
        ArgumentNullException.ThrowIfNull(preset);
        var note = Note.Nearest(frequencyHz, concertPitch);
        var cents = PitchMath.CentsBetween(frequencyHz, note.FrequencyHz(concertPitch));

        var nearest = preset.Strings
            .OrderBy(s => Math.Abs(PitchMath.CentsBetween(frequencyHz, s.FrequencyHz(concertPitch))))
            .First();
        var withinSemitone = Math.Abs(PitchMath.CentsBetween(frequencyHz, nearest.FrequencyHz(concertPitch))) <= PitchMath.SemitoneCents;

        return new TuningResult(frequencyHz, note, cents, withinSemitone ? nearest : null);
    }

    /// <summary>Compares a frequency to a specific open string (manual mode).</summary>
    public static TuningResult AnalyzeAgainst(double frequencyHz, Note target, ConcertPitch concertPitch) =>
        new(frequencyHz, target, PitchMath.CentsBetween(frequencyHz, target.FrequencyHz(concertPitch)), target);
}
