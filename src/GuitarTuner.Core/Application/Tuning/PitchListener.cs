using GuitarTuner.Core.Application.Ports;

namespace GuitarTuner.Core.Application.Tuning;

/// <summary>Listens to the microphone and reports detected pitches.</summary>
public sealed class PitchListener(IAudioCapture capture, PitchTracker tracker)
{
    /// <summary>Starts listening; <paramref name="onPitch"/> is invoked on a background thread.</summary>
    public Task StartAsync(Action<double> onPitch, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(onPitch);
        return capture.StartAsync(
            frame =>
            {
                if (tracker.TryDetect(frame, out var frequency)) onPitch(frequency);
            },
            cancellationToken);
    }

    public Task StopAsync() => capture.StopAsync();
}
