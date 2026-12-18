using GuitarTuner.Core.Application.Audio;
using GuitarTuner.Core.Application.Metronome;
using GuitarTuner.Core.Application.Ports;
using GuitarTuner.Core.Application.Tuning;
using GuitarTuner.Core.Domain;

namespace GuitarTuner.Core.Tests;

public class ApplicationServicesTests
{
    [Fact]
    public void PitchSmoother_ReturnsMedianOfWindow()
    {
        var smoother = new PitchSmoother(3);
        smoother.Add(100);
        smoother.Add(500);
        Assert.Equal(110, smoother.Add(110));
        Assert.Equal(110, smoother.Add(105));
        Assert.Equal(105, smoother.Add(90));
    }

    [Fact]
    public void PitchSmoother_ResetForgetsHistory()
    {
        var smoother = new PitchSmoother();
        smoother.Add(100);
        smoother.Reset();
        Assert.Equal(200, smoother.Add(200));
    }

    [Fact]
    public void ToneSynthesizer_ProducesFadedSamples()
    {
        var samples = ToneSynthesizer.Sine(440, TimeSpan.FromMilliseconds(100));
        Assert.Equal(4410, samples.Length);
        Assert.Equal(0, samples[0]);
        Assert.Contains(samples, s => Math.Abs(s) > 1000);
    }

    [Fact]
    public void TuningCatalog_AddsAndReplacesCustomPresets()
    {
        var store = new InMemoryTuningStore();
        var catalog = new TuningCatalog(store);
        var changes = 0;
        catalog.CustomTuningAdded += (_, _) => changes++;

        catalog.AddCustom("Mine", "D2,A2,D3,G3,B3,E4");
        catalog.AddCustom("mine", "C2,G2,C3,F3,A3,D4");

        Assert.Equal(BuiltInTunings.All.Count + 1, catalog.All.Count);
        Assert.Equal("C2,G2,C3,F3,A3,D4", store.Saved.Single().ToNotation());
        Assert.Equal(2, changes);
    }

    [Fact]
    public void TuningCatalog_InvalidNotation_DoesNotChangeCatalog()
    {
        var catalog = new TuningCatalog(new InMemoryTuningStore());
        Assert.Throws<TuningFormatException>(() => catalog.AddCustom("Bad", "E2,A2"));
        Assert.Equal(BuiltInTunings.All.Count, catalog.All.Count);
    }

    [Fact]
    public void TunerSettings_PersistsAndNotifiesOnlyOnChange()
    {
        var store = new InMemoryPitchStore();
        var settings = new TunerSettings(store);
        var changes = 0;
        settings.ConcertPitchChanged += (_, _) => changes++;

        settings.SetConcertPitch(new ConcertPitch(440));
        settings.SetConcertPitch(new ConcertPitch(442));

        Assert.Equal(1, changes);
        Assert.Equal(442, store.Value.Hz);
    }

    [Fact]
    public async Task PitchListener_ReportsOnlyDetectedPitches()
    {
        var capture = new FakeCapture();
        var listener = new PitchListener(capture, new PitchTracker());
        var pitches = new List<double>();
        await listener.StartAsync(pitches.Add);

        capture.Emit(new AudioFrame(new float[4096], 44100));
        capture.Emit(new AudioFrame([.. Enumerable.Range(0, 4096).Select(i => (float)(0.5 * Math.Sin(2 * Math.PI * 110 * i / 44100)))], 44100));

        Assert.Single(pitches);
        Assert.Equal(110, pitches[0], 0.5);
    }

    [Fact]
    public async Task MetronomePlayer_AccentsFirstBeatAndWrapsAroundBar()
    {
        var output = new RecordingOutput();
        using var cts = new CancellationTokenSource();
        var beats = new List<MetronomeBeat>();
        output.OnPlay = () => { if (beats.Count == 5) cts.Cancel(); };

        await new MetronomePlayer(output, new ZeroDelayTime()).RunAsync(
            new TimeSignature(3, 4), () => new Tempo(240), beats.Add, cts.Token);

        Assert.Equal([1, 2, 3, 1, 2], beats.Select(b => b.Number));
        Assert.Equal(
            [MetronomePlayer.AccentFrequencyHz, MetronomePlayer.ClickFrequencyHz, MetronomePlayer.ClickFrequencyHz, MetronomePlayer.AccentFrequencyHz, MetronomePlayer.ClickFrequencyHz],
            output.Frequencies);
    }

    [Theory]
    [InlineData(10, 40)]
    [InlineData(500, 240)]
    [InlineData(120, 120)]
    public void Tempo_ClampsToSupportedRange(int input, int expected) =>
        Assert.Equal(expected, new Tempo(input).Bpm);

    private sealed class InMemoryTuningStore : ICustomTuningStore
    {
        public IReadOnlyList<TuningPreset> Saved { get; private set; } = [];

        public IReadOnlyList<TuningPreset> Load() => Saved;

        public void Save(IReadOnlyList<TuningPreset> presets) => Saved = [.. presets];
    }

    private sealed class InMemoryPitchStore : IConcertPitchStore
    {
        public ConcertPitch Value { get; private set; } = ConcertPitch.Standard;

        public ConcertPitch Load() => Value;

        public void Save(ConcertPitch concertPitch) => Value = concertPitch;
    }

    private sealed class FakeCapture : IAudioCapture
    {
        private Action<AudioFrame>? _onFrame;

        public Task StartAsync(Action<AudioFrame> onFrame, CancellationToken cancellationToken = default)
        {
            _onFrame = onFrame;
            return Task.CompletedTask;
        }

        public Task StopAsync() => Task.CompletedTask;

        public void Emit(AudioFrame frame) => _onFrame!(frame);
    }

    private sealed class RecordingOutput : IAudioOutput
    {
        public List<double> Frequencies { get; } = [];

        public Action? OnPlay { get; set; }

        public Task PlayToneAsync(double frequencyHz, TimeSpan duration, CancellationToken cancellationToken = default)
        {
            Frequencies.Add(frequencyHz);
            OnPlay?.Invoke();
            cancellationToken.ThrowIfCancellationRequested();
            return Task.CompletedTask;
        }

        public void StopPlayback()
        {
        }
    }

    /// <summary>Time source whose clock never advances, making every delay complete immediately.</summary>
    private sealed class ZeroDelayTime : TimeProvider
    {
        public override long GetTimestamp() => 0;

        public override ITimer CreateTimer(TimerCallback callback, object? state, TimeSpan dueTime, TimeSpan period) =>
            base.CreateTimer(callback, state, TimeSpan.Zero, Timeout.InfiniteTimeSpan);
    }
}
