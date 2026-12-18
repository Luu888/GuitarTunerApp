namespace GuitarTuner.Core.Application.Metronome;

public sealed record MetronomeBeat(int Number, int BeatsPerBar)
{
    public bool IsAccent => Number == 1;
}
