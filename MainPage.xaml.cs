using GuitarTuner.Models;
using GuitarTuner.Services;

namespace GuitarTuner;

public partial class MainPage : ContentPage
{
    private readonly IAudioCaptureService _audio;
    private bool _isRunning;
    private bool _manualMode;
    private int _selectedString;
    private float _a4 = 440f;
    private TuningPreset _preset = TuningPreset.All[0];
    private readonly List<float> _recentPitches = [];

    public MainPage(IAudioCaptureService audio)
    {
        InitializeComponent();
        _audio = audio;
        TuningPicker.ItemsSource = TuningPreset.All.Select(p => p.Name).ToList();
        TuningPicker.SelectedIndex = 0;
        UpdateStringButtons();
    }

    private async void OnStartClicked(object sender, EventArgs e)
    {
        if (_isRunning) { await StopTunerAsync(); return; }
        var permission = await Permissions.RequestAsync<Permissions.Microphone>();
        if (permission != PermissionStatus.Granted)
        {
            await DisplayAlert("Brak dostępu", "Guitar Tuner potrzebuje dostępu do mikrofonu.", "OK");
            return;
        }
        try
        {
            await _audio.StartAsync(OnPitchDetected);
            _isRunning = true;
            StartButton.Text = "ZATRZYMAJ STROJENIE";
            StartButton.BackgroundColor = Color.FromArgb("#29313D");
            StartButton.TextColor = Colors.White;
            LiveLabel.Text = "● LIVE";
            StatusLabel.Text = "NASŁUCHIWANIE…";
        }
        catch (Exception ex)
        {
            await DisplayAlert("Błąd mikrofonu", ex.Message, "OK");
        }
    }

    private async Task StopTunerAsync()
    {
        await _audio.StopAsync();
        _isRunning = false;
        _recentPitches.Clear();
        StartButton.Text = "ROZPOCZNIJ STROJENIE";
        StartButton.BackgroundColor = Color.FromArgb("#42D392");
        StartButton.TextColor = Color.FromArgb("#07130E");
        LiveLabel.Text = "● OFFLINE";
        StatusLabel.Text = "OCZEKIWANIE NA DŹWIĘK";
    }

    private void OnPitchDetected(float frequency)
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            _recentPitches.Add(frequency);
            if (_recentPitches.Count > 7) _recentPitches.RemoveAt(0);
            var stable = Median(_recentPitches);
            var result = TuningEngine.FromFrequency(stable, _preset, _a4);
            float cents;
            string targetName;
            if (_manualMode)
            {
                var target = _preset.Strings[_selectedString];
                var targetFrequency = target.Frequency * _a4 / 440f;
                cents = TuningEngine.CentsFromTarget(stable, targetFrequency);
                targetName = target.DisplayName;
                NoteLabel.Text = target.Note;
                StringLabel.Text = $"STRUNA {targetName} · CEL {targetFrequency:F2} Hz";
            }
            else
            {
                cents = result.Cents;
                targetName = result.StringName ?? $"OKTAWA {result.Octave}";
                NoteLabel.Text = result.Note;
                StringLabel.Text = result.StringName is null ? targetName : $"STRUNA {targetName}";
            }

            FrequencyLabel.Text = $"{stable:F2} Hz";
            CentsLabel.Text = $"{cents:+0.0;-0.0;0.0} cent";
            var inTune = Math.Abs(cents) <= 5;
            StatusLabel.Text = inTune ? "IDEALNIE NASTROJONA" : cents < 0 ? "ZA NISKO – DOKRĘĆ" : "ZA WYSOKO – POLUZUJ";
            StatusLabel.TextColor = inTune ? Color.FromArgb("#42D392") : Color.FromArgb("#E6A15B");
            MoveNeedle(cents);
        });
    }

    private void MoveNeedle(float cents)
    {
        // Smoothly animate the needle over the full +/-50 cent meter.
        var normalized = Math.Clamp(cents, -50f, 50f) / 50f;
        var travel = Math.Max(0, MeterGrid.Width / 2 - 5);
        _ = Needle.TranslateTo(normalized * travel, 0, 85, Easing.CubicOut);
    }

    private static float Median(List<float> values)
    {
        var sorted = values.Order().ToArray();
        return sorted[sorted.Length / 2];
    }

    private void OnAutoClicked(object sender, EventArgs e)
    {
        _manualMode = false;
        AutoButton.BackgroundColor = Color.FromArgb("#42D392"); AutoButton.TextColor = Color.FromArgb("#07130E");
        ManualButton.BackgroundColor = Color.FromArgb("#1A2029"); ManualButton.TextColor = Colors.White;
        UpdateStringButtons();
    }

    private void OnManualClicked(object sender, EventArgs e)
    {
        _manualMode = true;
        AutoButton.BackgroundColor = Color.FromArgb("#1A2029"); AutoButton.TextColor = Colors.White;
        ManualButton.BackgroundColor = Color.FromArgb("#42D392"); ManualButton.TextColor = Color.FromArgb("#07130E");
        UpdateStringButtons();
    }

    private void OnStringClicked(object sender, EventArgs e)
    {
        if (sender is Button button && int.TryParse(button.CommandParameter?.ToString(), out var index))
        {
            _selectedString = Math.Clamp(index, 0, _preset.Strings.Length - 1);
            _recentPitches.Clear();
            UpdateStringButtons();
        }
    }

    private void OnTuningChanged(object sender, EventArgs e)
    {
        if (TuningPicker.SelectedIndex < 0) return;
        _preset = TuningPreset.All[TuningPicker.SelectedIndex];
        _selectedString = Math.Min(_selectedString, _preset.Strings.Length - 1);
        TuningDescription.Text = _preset.Description;
        _recentPitches.Clear();
        UpdateStringButtons();
    }

    private void OnA4Changed(object sender, ValueChangedEventArgs e)
    {
        _a4 = (float)e.NewValue;
        A4Label.Text = $"A4 = {_a4:F1} Hz";
        _recentPitches.Clear();
    }

    private void UpdateStringButtons()
    {
        Button[] buttons = [StringE2, StringA2, StringD3, StringG3, StringB3, StringE4];
        for (var i = 0; i < buttons.Length; i++)
        {
            var exists = i < _preset.Strings.Length;
            buttons[i].IsVisible = exists;
            if (!exists) continue;
            buttons[i].Text = _preset.Strings[i].DisplayName;
            var active = _manualMode && i == _selectedString;
            buttons[i].BackgroundColor = active ? Color.FromArgb("#42D392") : Color.FromArgb("#1A2029");
            buttons[i].TextColor = active ? Color.FromArgb("#07130E") : Colors.White;
            buttons[i].CornerRadius = 10;
            buttons[i].FontAttributes = FontAttributes.Bold;
            buttons[i].FontSize = 12;
            buttons[i].Padding = new Thickness(0, 12);
        }
    }

    protected override async void OnDisappearing()
    {
        if (_isRunning) await StopTunerAsync();
        base.OnDisappearing();
    }
}
