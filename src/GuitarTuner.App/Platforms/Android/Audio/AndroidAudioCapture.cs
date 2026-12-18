using Android.Media;
using GuitarTuner.Core.Application.Ports;

namespace GuitarTuner.Mobile.Audio;

public sealed class AndroidAudioCapture : IAudioCapture
{
    private const int SampleRate = 44100;
    private const int FrameSize = 4096;
    private const int HopSize = 2048;

    private AudioRecord? _record;
    private CancellationTokenSource? _cts;
    private Task? _captureTask;

    public Task StartAsync(Action<AudioFrame> onFrame, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(onFrame);
        if (_captureTask is { IsCompleted: false }) return Task.CompletedTask;

        var minBuffer = AudioRecord.GetMinBufferSize(SampleRate, ChannelIn.Mono, Encoding.Pcm16bit);
        if (minBuffer <= 0) throw new InvalidOperationException("Nie można zainicjalizować mikrofonu.");

        var record = new AudioRecord(
            AudioSource.Mic, SampleRate, ChannelIn.Mono, Encoding.Pcm16bit,
            Math.Max(minBuffer * 2, FrameSize * sizeof(short) * 2));
        if (record.State != State.Initialized)
        {
            record.Release();
            record.Dispose();
            throw new InvalidOperationException("Android nie zainicjalizował nagrywania audio.");
        }

        _record = record;
        _cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        record.StartRecording();
        var token = _cts.Token;
        _captureTask = Task.Run(() => CaptureLoop(record, onFrame, token), CancellationToken.None);
        return Task.CompletedTask;
    }

    public async Task StopAsync()
    {
        _cts?.Cancel();

        // Stop first: AudioRecord.Read blocks the capture task until the recorder stops.
        try { _record?.Stop(); }
        catch (Java.Lang.IllegalStateException) { /* already stopped */ }

        if (_captureTask is not null) await _captureTask.ConfigureAwait(false);

        _record?.Release();
        _record?.Dispose();
        _record = null;
        _cts?.Dispose();
        _cts = null;
        _captureTask = null;
    }

    /// <summary>Emits overlapping windows of <see cref="FrameSize"/> samples, advancing by <see cref="HopSize"/>.</summary>
    private static void CaptureLoop(AudioRecord record, Action<AudioFrame> onFrame, CancellationToken token)
    {
        var hop = new short[HopSize];
        var window = new float[FrameSize];
        var filled = 0;

        while (!token.IsCancellationRequested)
        {
            if (!ReadHop(record, hop, token)) return;

            Array.Copy(window, HopSize, window, 0, FrameSize - HopSize);
            for (var i = 0; i < HopSize; i++) window[FrameSize - HopSize + i] = hop[i] / 32768f;
            filled = Math.Min(FrameSize, filled + HopSize);

            if (filled == FrameSize) onFrame(new AudioFrame((float[])window.Clone(), SampleRate));
        }
    }

    private static bool ReadHop(AudioRecord record, short[] buffer, CancellationToken token)
    {
        var total = 0;
        while (total < buffer.Length)
        {
            if (token.IsCancellationRequested) return false;
            var read = record.Read(buffer, total, buffer.Length - total);
            if (read < 0) return false;
            total += read;
        }

        return true;
    }
}
