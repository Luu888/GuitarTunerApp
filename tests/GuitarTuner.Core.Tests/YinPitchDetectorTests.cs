using GuitarTuner.Core.Application.Ports;
using GuitarTuner.Core.Application.Tuning;

namespace GuitarTuner.Core.Tests;

public class YinPitchDetectorTests
{
    private const int SampleRate = 44100;
    private const int FrameSize = 4096;

    private static float[] Sine(double frequency, double amplitude = 0.5) =>
        [.. Enumerable.Range(0, FrameSize).Select(i => (float)(amplitude * Math.Sin(2 * Math.PI * frequency * i / SampleRate)))];

    [Theory]
    [InlineData(82.41)]
    [InlineData(110.0)]
    [InlineData(196.0)]
    [InlineData(329.63)]
    public void Detect_FindsFundamentalOfSine(double frequency)
    {
        var detected = new YinPitchDetector(SampleRate).Detect(Sine(frequency));
        Assert.NotNull(detected);
        Assert.Equal(frequency, detected.Value, 0.5);
    }

    [Fact]
    public void Detect_ReturnsNullForShortFrames() =>
        Assert.Null(new YinPitchDetector(SampleRate).Detect(new float[100]));

    [Fact]
    public void Tracker_IgnoresSilence() =>
        Assert.False(new PitchTracker().TryDetect(new AudioFrame(new float[FrameSize], SampleRate), out _));

    [Fact]
    public void Tracker_DetectsLoudTone()
    {
        Assert.True(new PitchTracker().TryDetect(new AudioFrame(Sine(110), SampleRate), out var frequency));
        Assert.Equal(110, frequency, 0.5);
    }
}
