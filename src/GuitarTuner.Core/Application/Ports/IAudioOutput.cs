namespace GuitarTuner.Core.Application.Ports;

public interface IAudioOutput
{
    /// <summary>Plays a sine tone and completes when it ends or <paramref name="cancellationToken"/> is cancelled.</summary>
    Task PlayToneAsync(double frequencyHz, TimeSpan duration, CancellationToken cancellationToken = default);

    void StopPlayback();
}
