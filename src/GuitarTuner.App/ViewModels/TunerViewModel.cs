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
    private IReadOnlyList<StringButtonViewModel> _pegs = [];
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

    /// <summary>Pegs on the left of the headstock, top to bottom.</summary>
    public ObservableCollection<StringButtonViewModel> LeftPegs { get; } = [];

    /// <summary>Pegs on the right of the headstock, top to bottom.</summary>
    public ObservableCollection<StringButtonViewModel> RightPegs { get; } = [];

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
    public partial string StringText { get; private set; } = "Zagraj dowolną strunę";

    [ObservableProperty]
    public partial string FrequencyText { get; private set; } = "— Hz";

    [ObservableProperty]
    public partial string CentsText { get; private set; } = "0 centów";

    [ObservableProperty]
    public partial string StatusText { get; private set; } = IdleStatus;

    [ObservableProperty]
    public partial bool IsInTune { get; private set; }

    /// <summary>Deviation shown on the gauge, limited to ±50 cents.</summary>
    [ObservableProperty]
    public partial double Cents { get; private set; }

    public string TuningDescription => NoteFormatter.Describe(SelectedTuning);

    public string LiveText => IsListening ? "Na żywo" : "Wyłączony";

    public string StartButtonText => IsListening ? "Zatrzymaj strojenie" : "Rozpocznij strojenie";

    public bool ShowStringButtons => !IsChromatic;

    public bool CanChooseTuning => !IsChromatic;

    private static string IdleStatus => "Czekam na dźwięk";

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
        StatusText = "Słucham…";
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
        StringText = value ? "Wykrywam dowolną nutę" : "Zagraj dowolną strunę";

    private async Task StopListeningAsync()
    {
        await _listener.StopAsync();
        IsListening = false;
        _smoother.Reset();
        StatusText = IdleStatus;
        Cents = 0;
        IsInTune = false;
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
            StringText = $"Struna {NoteFormatter.WithSubscript(target)} · cel {target.FrequencyHz(pitch):F2} Hz";
        }
        else
        {
            result = TuningAnalyzer.Analyze(frequencyHz, SelectedTuning, pitch);
            NoteText = result.Note.Name;
            StringText = IsChromatic ? $"Tryb chromatyczny · oktawa {result.Note.Octave}"
                : result.MatchedString is { } matched ? $"Struna {NoteFormatter.WithSubscript(matched)}"
                : "Najbliższa nuta";
        }

        FrequencyText = $"{frequencyHz:F2} Hz";
        CentsText = $"{result.Cents:+0.0;-0.0;0.0} centów";
        IsInTune = result.State == TuningState.InTune;
        StatusText = result.State switch
        {
            TuningState.InTune => "Idealnie nastrojona",
            TuningState.TooLow => "Za nisko – dokręć",
            _ => "Za wysoko – poluzuj",
        };
        Cents = Math.Clamp(result.Cents, -MeterRangeCents, MeterRangeCents);
    }

    private void RebuildStringButtons()
    {
        var pegs = SelectedTuning.Strings
            .Select((note, index) => new StringButtonViewModel(index, note, SelectString))
            .ToList();
        _pegs = pegs;

        // Like a 3+3 headstock: the lowest strings sit on the left, with the lowest at the bottom.
        var half = (pegs.Count + 1) / 2;
        Fill(LeftPegs, pegs.Take(half).Reverse());
        Fill(RightPegs, pegs.Skip(half));
        RefreshActiveString();
    }

    private static void Fill(ObservableCollection<StringButtonViewModel> target, IEnumerable<StringButtonViewModel> items)
    {
        target.Clear();
        foreach (var item in items) target.Add(item);
    }

    private void RefreshActiveString()
    {
        foreach (var peg in _pegs)
            peg.IsActive = IsManualMode && peg.Index == _selectedStringIndex;
    }
}
