using GuitarTuner.Core.Domain;

namespace GuitarTuner.Core.Application.Ports;

public interface ICustomTuningStore
{
    IReadOnlyList<TuningPreset> Load();

    void Save(IReadOnlyList<TuningPreset> presets);
}
