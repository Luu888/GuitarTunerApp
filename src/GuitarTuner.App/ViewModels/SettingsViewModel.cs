using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GuitarTuner.Core.Application.Tuning;
using GuitarTuner.Core.Domain;
using GuitarTuner.Mobile.Infrastructure;

namespace GuitarTuner.Mobile.ViewModels;

public sealed partial class SettingsViewModel(
    ConcertPitchViewModel concertPitch,
    TuningCatalog catalog,
    IDialogService dialogs) : ObservableObject
{
    private const string DefaultTuningName = "Mój strój";

    public ConcertPitchViewModel ConcertPitch { get; } = concertPitch;

    [ObservableProperty]
    public partial string PresetName { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string PresetNotes { get; set; } = string.Empty;

    [RelayCommand]
    private async Task SaveTuningAsync()
    {
        try
        {
            var name = string.IsNullOrWhiteSpace(PresetName) ? DefaultTuningName : PresetName;
            var preset = catalog.AddCustom(name, PresetNotes);
            await dialogs.AlertAsync("Zapisano", $"Dodano strój: {preset.Name}");
            PresetName = string.Empty;
            PresetNotes = string.Empty;
        }
        catch (TuningFormatException ex)
        {
            await dialogs.AlertAsync("Nieprawidłowy strój", Describe(ex));
        }
    }

    private static string Describe(TuningFormatException error) => error.Error switch
    {
        TuningFormatError.InvalidNote => $"Nieprawidłowa nuta: {error.Detail}. Przykład: E2 lub F#3.",
        TuningFormatError.InvalidStringCount =>
            $"Strój musi zawierać od {TuningPreset.MinStrings} do {TuningPreset.MaxStrings} strun, np. E2,A2,D3,G3,B3,E4.",
        _ => error.Message,
    };
}
