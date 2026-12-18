using System.Text.Json;
using System.Text.Json.Serialization;
using GuitarTuner.Core.Application.Ports;
using GuitarTuner.Core.Domain;

namespace GuitarTuner.Mobile.Infrastructure;

public sealed class PreferencesCustomTuningStore(IPreferences preferences) : ICustomTuningStore
{
    private const string Key = "custom_tunings_v2";

    public IReadOnlyList<TuningPreset> Load()
    {
        var json = preferences.Get(Key, string.Empty);
        if (string.IsNullOrWhiteSpace(json)) return [];

        try
        {
            var records = JsonSerializer.Deserialize(json, TuningJsonContext.Default.ListTuningRecord) ?? [];
            return [.. records.Select(r => TuningPreset.Parse(r.Name, r.Notes))];
        }
        catch (Exception ex) when (ex is JsonException or TuningFormatException or ArgumentException)
        {
            // Corrupt data must never prevent the app from starting; fall back to built-in tunings only.
            return [];
        }
    }

    public void Save(IReadOnlyList<TuningPreset> presets)
    {
        var records = presets.Select(p => new TuningRecord(p.Name, p.ToNotation())).ToList();
        preferences.Set(Key, JsonSerializer.Serialize(records, TuningJsonContext.Default.ListTuningRecord));
    }
}

internal sealed record TuningRecord(string Name, string Notes);

[JsonSerializable(typeof(List<TuningRecord>))]
internal sealed partial class TuningJsonContext : JsonSerializerContext;
