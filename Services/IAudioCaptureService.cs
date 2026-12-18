namespace GuitarTuner.Services;

public interface IAudioCaptureService
{
    Task StartAsync(Action<float> onPitchDetected, CancellationToken cancellationToken = default);
    Task StopAsync();
}
