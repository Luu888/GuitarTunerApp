using GuitarTuner.Core.Application.Ports;
using GuitarTuner.Core.Domain;

namespace GuitarTuner.Core.Application.Tuning;

/// <summary>Built-in tunings plus the user's saved custom tunings.</summary>
public sealed class TuningCatalog(ICustomTuningStore store)
{
    private readonly List<TuningPreset> _custom = [.. store.Load()];

    /// <summary>Raised after a custom tuning was added or replaced.</summary>
    public event EventHandler<TuningPreset>? CustomTuningAdded;

    public IReadOnlyList<TuningPreset> All => [.. BuiltInTunings.All, .. _custom];

    /// <summary>Adds a custom tuning, replacing any custom tuning with the same name.</summary>
    /// <exception cref="TuningFormatException">The notation is invalid.</exception>
    public TuningPreset AddCustom(string name, string notes)
    {
        var preset = TuningPreset.Parse(name, notes);
        _custom.RemoveAll(p => p.NameEquals(preset.Name));
        _custom.Add(preset);
        store.Save(_custom);
        CustomTuningAdded?.Invoke(this, preset);
        return preset;
    }
}
