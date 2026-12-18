using GuitarTuner.Core.Application.Ports;

namespace GuitarTuner.Core.Application.Tuning;

/// <summary>Turns audio frames into a fundamental frequency, ignoring silence and out-of-range results.</summary>
public sealed class PitchTracker
{
    public const double SilenceRmsThreshold = 0.008;
    public const double MinFrequencyHz = 65;
    public const double MaxFrequencyHz = 1000;

    private YinPitchDetector? _detector;
    private int _detectorSampleRate;

    public bool TryDetect(AudioFrame frame, out double frequencyHz)
    {
        ArgumentNullException.ThrowIfNull(frame);
        frequencyHz = 0;
        if (Rms(frame.Samples) <= SilenceRmsThreshold) return false;

        if (_detector is null || _detectorSampleRate != frame.SampleRate)
        {
            _detector = new YinPitchDetector(frame.SampleRate);
            _detectorSampleRate = frame.SampleRate;
        }

        if (_detector.Detect(frame.Samples) is not { } detected || detected is < MinFrequencyHz or > MaxFrequencyHz)
            return false;

        frequencyHz = detected;
        return true;
    }

    private static double Rms(float[] samples)
    {
        if (samples.Length == 0) return 0;
        double energy = 0;
        foreach (var sample in samples) energy += sample * sample;
        return Math.Sqrt(energy / samples.Length);
    }
}
