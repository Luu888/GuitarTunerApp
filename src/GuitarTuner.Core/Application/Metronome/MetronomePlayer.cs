using GuitarTuner.Core.Application.Ports;
using GuitarTuner.Core.Domain;

namespace GuitarTuner.Core.Application.Metronome;

public sealed class MetronomePlayer(IAudioOutput output, TimeProvider? timeProvider = null)
{
    public const double AccentFrequencyHz = 1500;
    public const double ClickFrequencyHz = 1000;
    public static readonly TimeSpan ClickDuration = TimeSpan.FromMilliseconds(65);

    private readonly TimeProvider _time = timeProvider ?? TimeProvider.System;

    /// <summary>Clicks until cancelled. The tempo is re-read every beat so it can change while playing.</summary>
    public async Task RunAsync(
        TimeSignature signature,
        Func<Tempo> tempo,
        Action<MetronomeBeat> onBeat,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(tempo);
        ArgumentNullException.ThrowIfNull(onBeat);
        try
        {
            for (var number = 1; !cancellationToken.IsCancellationRequested; number = (number % signature.BeatsPerBar) + 1)
            {
                var started = _time.GetTimestamp();
                var beat = new MetronomeBeat(number, signature.BeatsPerBar);
                onBeat(beat);
                await output.PlayToneAsync(beat.IsAccent ? AccentFrequencyHz : ClickFrequencyHz, ClickDuration, cancellationToken)
                    .ConfigureAwait(false);

                var remaining = tempo().BeatInterval - _time.GetElapsedTime(started);
                if (remaining > TimeSpan.Zero)
                    await Task.Delay(remaining, _time, cancellationToken).ConfigureAwait(false);
            }
        }
        catch (OperationCanceledException)
        {
            // Stopping the metronome is the normal way to leave the loop.
        }
    }
}
