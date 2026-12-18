using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GuitarTuner.Core.Application.Metronome;
using GuitarTuner.Core.Domain;

namespace GuitarTuner.Mobile.ViewModels;

public sealed partial class BeatDotViewModel(int number) : ObservableObject
{
    public int Number { get; } = number;

    public bool IsAccent => Number == 1;

    [ObservableProperty]
    public partial bool IsActive { get; set; }
}

public sealed partial class MetronomeViewModel : ObservableObject
{
    private readonly MetronomePlayer _player;
    private readonly IDispatcher _dispatcher;
    private CancellationTokenSource? _cts;
    private volatile int _bpm = Tempo.DefaultBpm;

    public MetronomeViewModel(MetronomePlayer player, IDispatcher dispatcher)
    {
        _player = player;
        _dispatcher = dispatcher;
        RebuildDots();
    }

    public double MinimumBpm => Tempo.MinBpm;

    public double MaximumBpm => Tempo.MaxBpm;

    public IReadOnlyList<TimeSignature> Signatures => TimeSignature.Supported;

    public ObservableCollection<BeatDotViewModel> Dots { get; } = [];

    [ObservableProperty]
    public partial TimeSignature SelectedSignature { get; set; } = TimeSignature.Common;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(BpmText))]
    [NotifyPropertyChangedFor(nameof(BeatIntervalMs))]
    public partial double Bpm { get; set; } = Tempo.DefaultBpm;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StartButtonText))]
    public partial bool IsRunning { get; private set; }

    [ObservableProperty]
    public partial string BeatText { get; private set; } = "Gotowy";

    /// <summary>Counts clicks since the metronome started; the view swings the pendulum on every change.</summary>
    [ObservableProperty]
    public partial int BeatCounter { get; private set; }

    public string BpmText => new Tempo((int)Math.Round(Bpm)).Bpm.ToString(System.Globalization.CultureInfo.CurrentCulture);

    public double BeatIntervalMs => new Tempo((int)Math.Round(Bpm)).BeatInterval.TotalMilliseconds;

    public string StartButtonText => IsRunning ? "Stop" : "Start";

    partial void OnBpmChanged(double value) => _bpm = new Tempo((int)Math.Round(value)).Bpm;

    partial void OnSelectedSignatureChanged(TimeSignature value) => RebuildDots();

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
            return;
        }

        using var cts = new CancellationTokenSource();
        _cts = cts;
        IsRunning = true;
        BeatCounter = 0;
        try
        {
            await _player.RunAsync(
                SelectedSignature,
                () => new Tempo(_bpm),
                beat => _dispatcher.Dispatch(() => ShowBeat(beat)),
                cts.Token);
        }
        finally
        {
            _cts = null;
            IsRunning = false;
            BeatText = "Zatrzymany";
            foreach (var dot in Dots) dot.IsActive = false;
            BeatCounter = 0;
        }
    }

    /// <summary>Stops the metronome; safe to call when idle.</summary>
    [RelayCommand]
    private async Task StopAsync()
    {
        if (_cts is { } cts) await cts.CancelAsync();
    }

    private void ShowBeat(MetronomeBeat beat)
    {
        if (!IsRunning) return;
        BeatText = $"Uderzenie {beat.Number} z {beat.BeatsPerBar}";
        foreach (var dot in Dots) dot.IsActive = dot.Number == beat.Number;
        BeatCounter++;
    }

    private void RebuildDots()
    {
        Dots.Clear();
        for (var i = 1; i <= SelectedSignature.BeatsPerBar; i++) Dots.Add(new BeatDotViewModel(i));
    }
}
