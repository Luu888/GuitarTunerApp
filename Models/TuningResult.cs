namespace GuitarTuner.Models;

public sealed record TuningResult(string Note, int Octave, float Frequency, float Cents, string? StringName)
{
    public bool IsInTune => Math.Abs(Cents) <= 5;
    public string Status => IsInTune ? "IDEALNIE NASTROJONA" : Cents < 0 ? "ZA NISKO – DOKRĘĆ" : "ZA WYSOKO – POLUZUJ";
}
