using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GuitarTuner.Core.Application.Metronome;
using GuitarTuner.Core.Domain;

namespace GuitarTuner.Mobile.ViewModels;

public sealed partial class MetronomeViewModel(MetronomePlayer player, IDispatcher dispatcher) : ObservableObject
{
    private CancellationTokenSource? _cts;
    private volatile int _bpm = Tempo.DefaultBpm;

    public double MinimumBpm => Tempo.MinBpm;

    public double MaximumBpm => Tempo.MaxBpm;

    public IReadOnlyList<TimeSignature> Signatures => TimeSignature.Supported;

    [ObservableProperty]
    public partial TimeSignature SelectedSignature { get; set; } = TimeSignature.Common;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(BpmText))]
    public partial double Bpm { get; set; } = Tempo.DefaultBpm;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StartButtonText))]
    public partial bool IsRunning { get; private set; }

    [ObservableProperty]
    public partial string BeatText { get; private set; } = "GOTOWY";

    public string BpmText => $"{new Tempo((int)Math.Round(Bpm)).Bpm} BPM";

    public string StartButtonText => IsRunning ? "■  STOP" : "▶  START";

    partial void OnBpmChanged(double value) => _bpm = new Tempo((int)Math.Round(value)).Bpm;

    [RelayCommand]
    private void Increase() => Bpm = new Tempo((int)Math.Round(Bpm) + 1).Bpm;

    [RelayCommand]
    private void Decrease() => Bpm = new Tempo((int)Math.Round(Bpm) - 1).Bpm;

    [RelayCommand]
    private void Reset() => Bpm = Tempo.DefaultBpm;

    [RelayCommand(AllowConcurrentExecutions = true)]
    private async Task ToggleAsync()
    {
        if (_cts is not null)
        {
            await _cts.CancelAsync();
            BeatText = "ZATRZYMANO";
            return;
        }

        using var cts = new CancellationTokenSource();
        _cts = cts;
        IsRunning = true;
        try
        {
            await player.RunAsync(
                SelectedSignature,
                () => new Tempo(_bpm),
                beat => dispatcher.Dispatch(() => BeatText = $"TAKT {beat.Number}/{beat.BeatsPerBar}"),
                cts.Token);
        }
        finally
        {
            _cts = null;
            IsRunning = false;
        }
    }

    /// <summary>Stops the metronome; safe to call when idle.</summary>
    [RelayCommand]
    private async Task StopAsync()
    {
        if (_cts is { } cts) await cts.CancelAsync();
    }
}
