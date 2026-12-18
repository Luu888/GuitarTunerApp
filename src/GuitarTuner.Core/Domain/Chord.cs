namespace GuitarTuner.Core.Domain;

/// <summary>An open-position chord shape. Frets are listed from the lowest string; <see cref="Muted"/> marks an unplayed string.</summary>
public sealed record Chord(string Name, string Notes, IReadOnlyList<int> Frets)
{
    public const int Muted = -1;
    public const int Open = 0;
}
