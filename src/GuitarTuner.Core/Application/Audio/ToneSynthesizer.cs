namespace GuitarTuner.Core.Application.Audio;

public static class ToneSynthesizer
{
    private const double Amplitude = 0.22;
    private const double AttackSamples = 500;
    private const double ReleaseSamples = 700;

    /// <summary>Generates a 16-bit mono sine wave with a short fade in/out to avoid clicks.</summary>
    public static short[] Sine(double frequencyHz, TimeSpan duration, int sampleRate = 44100)
    {
        var count = Math.Max(1, (int)(sampleRate * duration.TotalSeconds));
        var samples = new short[count];
        for (var i = 0; i < count; i++)
        {
            var envelope = Math.Min(1.0, Math.Min(i / AttackSamples, (count - i) / ReleaseSamples));
            var value = Math.Sin(2 * Math.PI * frequencyHz * i / sampleRate) * short.MaxValue * Amplitude * envelope;
            samples[i] = (short)value;
        }

        return samples;
    }
}
