namespace GuitarTuner.Core.Domain;

/// <summary>The reference frequency of A4 used for calibration.</summary>
public readonly record struct ConcertPitch
{
    public const double MinHz = 430;
    public const double MaxHz = 450;
    public const double StandardHz = 440;

    public ConcertPitch(double hz) => Hz = Math.Clamp(hz, MinHz, MaxHz);

    public double Hz { get; }

    public static ConcertPitch Standard => new(StandardHz);
}
