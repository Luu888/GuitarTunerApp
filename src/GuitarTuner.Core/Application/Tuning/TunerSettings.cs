using GuitarTuner.Core.Application.Ports;
using GuitarTuner.Core.Domain;

namespace GuitarTuner.Core.Application.Tuning;

/// <summary>Shared, persisted tuner calibration.</summary>
public sealed class TunerSettings(IConcertPitchStore store)
{
    public event EventHandler? ConcertPitchChanged;

    public ConcertPitch ConcertPitch { get; private set; } = store.Load();

    public void SetConcertPitch(ConcertPitch value)
    {
        if (value == ConcertPitch) return;
        ConcertPitch = value;
        store.Save(value);
        ConcertPitchChanged?.Invoke(this, EventArgs.Empty);
    }
}
