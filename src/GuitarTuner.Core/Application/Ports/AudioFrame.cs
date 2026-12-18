namespace GuitarTuner.Core.Application.Ports;

/// <summary>A window of mono PCM samples normalized to the range [-1, 1].</summary>
public sealed record AudioFrame(float[] Samples, int SampleRate);
