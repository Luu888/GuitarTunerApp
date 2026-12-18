namespace GuitarTuner.Core.Application.Ports;

public interface IAudioCapture
{
    /// <summary>Starts capturing; <paramref name="onFrame"/> is invoked on a background thread.</summary>
    Task StartAsync(Action<AudioFrame> onFrame, CancellationToken cancellationToken = default);

    Task StopAsync();
}
