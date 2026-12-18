namespace GuitarTuner.Core.Domain;

public static class PitchMath
{
    public const double InTuneToleranceCents = 5;
    public const double SemitoneCents = 100;

    /// <summary>Signed distance in cents from <paramref name="targetHz"/> to <paramref name="frequencyHz"/>.</summary>
    public static double CentsBetween(double frequencyHz, double targetHz) =>
        1200 * Math.Log2(frequencyHz / targetHz);
}
