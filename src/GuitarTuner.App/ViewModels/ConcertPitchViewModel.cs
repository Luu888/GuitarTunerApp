using CommunityToolkit.Mvvm.ComponentModel;
using GuitarTuner.Core.Application.Tuning;
using GuitarTuner.Core.Domain;

namespace GuitarTuner.Mobile.ViewModels;

/// <summary>A4 calibration, shared by every screen that shows the calibration slider.</summary>
public sealed class ConcertPitchViewModel : ObservableObject
{
    private readonly TunerSettings _settings;

    public ConcertPitchViewModel(TunerSettings settings)
    {
        _settings = settings;
        _settings.ConcertPitchChanged += (_, _) =>
        {
            OnPropertyChanged(nameof(Hz));
            OnPropertyChanged(nameof(Label));
        };
    }

    public double Minimum => ConcertPitch.MinHz;

    public double Maximum => ConcertPitch.MaxHz;

    public double Hz
    {
        get => _settings.ConcertPitch.Hz;
        set => _settings.SetConcertPitch(new ConcertPitch(value));
    }

    public string Label => $"A4 = {Hz:F1} Hz";
}
