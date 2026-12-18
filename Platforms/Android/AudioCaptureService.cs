using Android.Media;
using GuitarTuner.Services;

namespace GuitarTuner.Platforms.Android;

public sealed class AudioCaptureService : IAudioCaptureService
{
    private const int SampleRate = 44100;
    private const int FrameSize = 4096;
    private const int HopSize = 2048;
    private AudioRecord? _audioRecord;
    private CancellationTokenSource? _internalCts;
    private Task? _captureTask;

    public Task StartAsync(Action<float> onPitchDetected, CancellationToken cancellationToken = default)
    {
        if (_captureTask is { IsCompleted: false }) return Task.CompletedTask;

        var minBuffer = AudioRecord.GetMinBufferSize(SampleRate, ChannelIn.Mono, Encoding.Pcm16bit);
        if (minBuffer <= 0) throw new InvalidOperationException("Nie można zainicjalizować mikrofonu.");

        _audioRecord = new AudioRecord(AudioSource.Mic, SampleRate, ChannelIn.Mono, Encoding.Pcm16bit,
            Math.Max(minBuffer * 2, FrameSize * sizeof(short) * 2));
        if (_audioRecord.State != State.Initialized)
            throw new InvalidOperationException("Android nie zainicjalizował nagrywania audio.");

        _internalCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        _audioRecord.StartRecording();
        _captureTask = Task.Run(() => CaptureLoop(onPitchDetected, _internalCts.Token));
        return Task.CompletedTask;
    }

    private void CaptureLoop(Action<float> onPitchDetected, CancellationToken token)
    {
        var detector = new YinPitchDetector(SampleRate);
        var readBuffer = new short[HopSize];
        var frame = new float[FrameSize];
        var filled = 0;

        while (!token.IsCancellationRequested && _audioRecord is not null)
        {
            var read = _audioRecord.Read(readBuffer, 0, readBuffer.Length);
            if (read < 0) break;
            if (read == 0) continue;

            for (var i = 0; i < read; i++)
            {
                if (filled == FrameSize)
                {
                    Array.Copy(frame, HopSize, frame, 0, FrameSize - HopSize);
                    filled = FrameSize - HopSize;
                }
                frame[filled++] = readBuffer[i] / 32768f;
            }

            if (filled >= FrameSize)
            {
                // Ignore near-silence to reduce unstable readings.
                double energy = 0;
                for (var i = 0; i < frame.Length; i++) energy += frame[i] * frame[i];
                var rms = Math.Sqrt(energy / frame.Length);
                if (rms > 0.008)
                {
                    var frequency = detector.Detect(frame);
                    if (frequency is >= 65 and <= 1000) onPitchDetected(frequency.Value);
                }
                Array.Copy(frame, HopSize, frame, 0, FrameSize - HopSize);
                filled = FrameSize - HopSize;
            }
        }
    }

    public async Task StopAsync()
    {
        _internalCts?.Cancel();
        // Stop first: AudioRecord.Read may be blocking on the capture task.
        if (_audioRecord is not null)
        {
            try { _audioRecord.Stop(); } catch { }
        }
        try { if (_captureTask is not null) await _captureTask; } catch (OperationCanceledException) { }
        if (_audioRecord is not null)
        {
            _audioRecord.Release();
            _audioRecord.Dispose();
            _audioRecord = null;
        }
        _internalCts?.Dispose();
        _internalCts = null;
        _captureTask = null;
    }
}
