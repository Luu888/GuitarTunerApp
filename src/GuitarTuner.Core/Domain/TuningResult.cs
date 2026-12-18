namespace GuitarTuner.Core.Domain;

public enum TuningState
{
    InTune,
    TooLow,
    TooHigh,
}

/// <param name="FrequencyHz">The measured frequency.</param>
/// <param name="Note">The note the measurement is compared against.</param>
/// <param name="Cents">Signed deviation from <paramref name="Note"/>; negative means flat.</param>
/// <param name="MatchedString">The open string close to the measurement, if any.</param>
public sealed record TuningResult(double FrequencyHz, Note Note, double Cents, Note? MatchedString)
{
    public TuningState State => Math.Abs(Cents) <= PitchMath.InTuneToleranceCents
        ? TuningState.InTune
        : Cents < 0 ? TuningState.TooLow : TuningState.TooHigh;
}
