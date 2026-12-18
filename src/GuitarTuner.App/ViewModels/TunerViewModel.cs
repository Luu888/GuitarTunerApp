using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GuitarTuner.Core.Application.Ports;
using GuitarTuner.Core.Application.Tuning;
using GuitarTuner.Core.Domain;
using GuitarTuner.Mobile.Infrastructure;

namespace GuitarTuner.Mobile.ViewModels;

public sealed partial class TunerViewModel : ObservableObject
{
    private const double MeterRangeCents = 50;
    private static readonly TimeSpan s_referenceToneDuration = TimeSpan.FromMilliseconds(1800);

    private readonly PitchListener _listener;
    private readonly IAudioOutput _output;
    private readonly TunerSettings _settings;
    private readonly TuningCatalog _catalog;
    private readonly IDialogService _dialogs;
    private readonly IPermissionService _permissions;
    private readonly IDispatcher _dispatcher;
    private readonly PitchSmoother _smoother = new();
    private int _selectedStringIndex;

    public TunerViewModel(
        PitchListener listener,
        IAudioOutput output,
        TunerSettings settings,
        TuningCatalog catalog,
        ConcertPitchViewModel concertPitch,
        IDialogService dialogs,
        IPermissionService permissions,
        IDispatcher dispatcher)
    {
        _listener = listener;
        _output = output;
        _settings = settings;
        _catalog = catalog;
        _dialogs = dialogs;
        _permissions = permissions;
        _dispatcher = dispatcher;
        ConcertPitch = concertPitch;

        Tunings = catalog.All;
        SelectedTuning = BuiltInTunings.StandardE;
        RebuildStringButtons();

        catalog.CustomTuningAdded += OnCustomTuningAdded;
        settings.ConcertPitchChanged += (_, _) => _smoother.Reset();
    }

    public ConcertPitchViewModel ConcertPitch { get; }

    public ObservableCollection<StringButtonViewModel> StringButtons { get; } = [];

    [ObservableProperty]
    public partial IReadOnlyList<TuningPreset> Tunings { get; private set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TuningDescription))]
    public partial TuningPreset SelectedTuning { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(LiveText))]
    [NotifyPropertyChangedFor(nameof(StartButtonText))]
    public partial bool IsListening { get; private set; }

    [ObservableProperty]
    public partial bool IsManualMode { get; private set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ShowStringButtons))]
    [NotifyPropertyChangedFor(nameof(CanChooseTuning))]
    public partial bool IsChromatic { get; set; }

    [ObservableProperty]
    public partial string NoteText { get; private set; } = "—";

    [ObservableProperty]
    public partial string StringText { get; private set; } = "ZAGRAJ DOWOLNĄ STRUNĘ";

    [ObservableProperty]
    public partial string FrequencyText { get; private set; } = "0.00 Hz";

    [ObservableProperty]
    public partial string CentsText { get; private set; } = "0 cent";

    [ObservableProperty]
    public partial string StatusText { get; private set; } = IdleStatus;

    [ObservableProperty]
    public partial bool IsInTune { get; private set; }

    /// <summary>Needle position from -1 (50 cents flat) to +1 (50 cents sharp).</summary>
    [ObservableProperty]
    public partial double NeedleOffset { get; private set; }

    public string TuningDescription => NoteFormatter.Describe(SelectedTuning);

    public string LiveText => IsListening ? "● LIVE" : "● OFFLINE";

    public string StartButtonText => IsListening ? "ZATRZYMAJ STROJENIE" : "ROZPOCZNIJ STROJENIE";

    public bool ShowStringButtons => !IsChromatic;

    public bool CanChooseTuning => !IsChromatic;

    private static string IdleStatus => "OCZEKIWANIE NA DŹWIĘK";

    [RelayCommand]
    private async Task ToggleListeningAsync()
    {
        if (IsListening)
        {
            await StopListeningAsync();
            return;
        }

        if (!await _permissions.RequestMicrophoneAsync())
        {
            await _dialogs.AlertAsync("Brak dostępu", "Guitar Tuner potrzebuje dostępu do mikrofonu.");
            return;
        }

        try
        {
            await _listener.StartAsync(OnPitchDetected);
        }
        catch (Exception ex) when (ex is InvalidOperationException or UnauthorizedAccessException)
        {
            await _dialogs.AlertAsync("Błąd mikrofonu", ex.Message);
            return;
        }

        IsListening = true;
        StatusText = "NASŁUCHIWANIE…";
    }

    /// <summary>Stops listening and silences the reference tone; safe to call when idle.</summary>
    [RelayCommand]
    private async Task StopAsync()
    {
        _output.StopPlayback();
        if (IsListening) await StopListeningAsync();
    }

    [RelayCommand]
    private void SelectAutoMode() => SetMode(manual: false);

    [RelayCommand]
    private void SelectManualMode() => SetMode(manual: true);

    private void SelectString(StringButtonViewModel button)
    {
        _selectedStringIndex = button.Index;
        _smoother.Reset();
        RefreshActiveString();
    }

    [RelayCommand(AllowConcurrentExecutions = true)]
    private Task PlayReferenceAsync() =>
        _output.PlayToneAsync(SelectedString.FrequencyHz(_settings.ConcertPitch), s_referenceToneDuration);

    private Note SelectedString => SelectedTuning.Strings[Math.Min(_selectedStringIndex, SelectedTuning.Strings.Count - 1)];

    partial void OnSelectedTuningChanged(TuningPreset value)
    {
        _selectedStringIndex = Math.Min(_selectedStringIndex, value.Strings.Count - 1);
        _smoother.Reset();
        RebuildStringButtons();
    }

    partial void OnIsChromaticChanged(bool value) =>
        StringText = value ? "WYKRYWANIE DOWOLNEJ NUTY" : "ZAGRAJ DOWOLNĄ STRUNĘ";

    private async Task StopListeningAsync()
    {
        await _listener.StopAsync();
        IsListening = false;
        _smoother.Reset();
        StatusText = IdleStatus;
    }

    private void SetMode(bool manual)
    {
        IsManualMode = manual;
        RefreshActiveString();
    }

    private void OnCustomTuningAdded(object? sender, TuningPreset preset)
    {
        Tunings = _catalog.All;
        SelectedTuning = preset;
    }

    private void OnPitchDetected(double frequencyHz) =>
        _dispatcher.Dispatch(() =>
        {
            if (IsListening) ShowReading(_smoother.Add(frequencyHz));
        });

    private void ShowReading(double frequencyHz)
    {
        var pitch = _settings.ConcertPitch;
        TuningResult result;

        if (!IsChromatic && IsManualMode)
        {
            var target = SelectedString;
            result = TuningAnalyzer.AnalyzeAgainst(frequencyHz, target, pitch);
            NoteText = target.Name;
            StringText = $"STRUNA {NoteFormatter.WithSubscript(target)} · CEL {target.FrequencyHz(pitch):F2} Hz";
        }
        else
        {
            result = TuningAnalyzer.Analyze(frequencyHz, SelectedTuning, pitch);
            NoteText = result.Note.Name;
            StringText = IsChromatic ? $"TRYB CHROMATYCZNY · OKTAWA {result.Note.Octave}"
                : result.MatchedString is { } matched ? $"STRUNA {NoteFormatter.WithSubscript(matched)}"
                : "NAJBLIŻSZA NUTA";
        }

        FrequencyText = $"{frequencyHz:F2} Hz";
        CentsText = $"{result.Cents:+0.0;-0.0;0.0} cent";
        IsInTune = result.State == TuningState.InTune;
        StatusText = result.State switch
        {
            TuningState.InTune => "IDEALNIE NASTROJONA",
            TuningState.TooLow => "ZA NISKO – DOKRĘĆ",
            _ => "ZA WYSOKO – POLUZUJ",
        };
        NeedleOffset = Math.Clamp(result.Cents, -MeterRangeCents, MeterRangeCents) / MeterRangeCents;
    }

    private void RebuildStringButtons()
    {
        StringButtons.Clear();
        for (var i = 0; i < SelectedTuning.Strings.Count; i++)
            StringButtons.Add(new StringButtonViewModel(i, SelectedTuning.Strings[i], SelectString));
        RefreshActiveString();
    }

    private void RefreshActiveString()
    {
        foreach (var button in StringButtons)
            button.IsActive = IsManualMode && button.Index == _selectedStringIndex;
    }
}
