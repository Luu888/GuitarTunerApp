namespace GuitarTuner.Core.Domain;

public readonly record struct Tempo
{
    public const int MinBpm = 40;
    public const int MaxBpm = 240;
    public const int DefaultBpm = 100;

    public Tempo(int bpm) => Bpm = Math.Clamp(bpm, MinBpm, MaxBpm);

    public int Bpm { get; }

    public static Tempo Default => new(DefaultBpm);

    public TimeSpan BeatInterval => TimeSpan.FromMinutes(1.0 / Bpm);
}
