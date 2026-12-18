using Android.Media;
using GuitarTuner.Core.Application.Audio;
using GuitarTuner.Core.Application.Ports;

namespace GuitarTuner.Mobile.Audio;

public sealed class AndroidAudioOutput : IAudioOutput
{
    private const int SampleRate = 44100;

    private readonly object _gate = new();
    private CancellationTokenSource? _current;

    public async Task PlayToneAsync(double frequencyHz, TimeSpan duration, CancellationToken cancellationToken = default)
    {
        StopPlayback();

        var samples = ToneSynthesizer.Sine(frequencyHz, duration, SampleRate);
        using var playback = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        lock (_gate) _current = playback;

        using var track = CreateTrack(samples.Length);
        try
        {
            track.Write(samples, 0, samples.Length);
            track.Play();
            await Task.Delay(duration, playback.Token).ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
            // Playback was stopped on request.
        }
        finally
        {
            lock (_gate)
            {
                if (ReferenceEquals(_current, playback)) _current = null;
            }

            track.Stop();
            track.Release();
        }
    }

    public void StopPlayback()
    {
        lock (_gate) _current?.Cancel();
    }

    private static AudioTrack CreateTrack(int sampleCount)
    {
        var minBuffer = AudioTrack.GetMinBufferSize(SampleRate, ChannelOut.Mono, Encoding.Pcm16bit);
        var attributes = new AudioAttributes.Builder()!
            .SetUsage(AudioUsageKind.Media)!
            .SetContentType(AudioContentType.Music)!
            .Build()!;
        var format = new AudioFormat.Builder()!
            .SetSampleRate(SampleRate)!
            .SetChannelMask(ChannelOut.Mono)!
            .SetEncoding(Encoding.Pcm16bit)!
            .Build()!;

        return new AudioTrack.Builder()
            .SetAudioAttributes(attributes)!
            .SetAudioFormat(format)!
            .SetBufferSizeInBytes(Math.Max(minBuffer, sampleCount * sizeof(short)))!
            .SetTransferMode(AudioTrackMode.Static)!
            .Build();
    }
}
