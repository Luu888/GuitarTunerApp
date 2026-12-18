namespace GuitarTuner.Core.Application.Tuning;

/// <summary>Stabilizes readings with a sliding-window median.</summary>
public sealed class PitchSmoother(int windowSize = 7)
{
    private readonly Queue<double> _window = new();
    private readonly int _windowSize = windowSize > 0
        ? windowSize
        : throw new ArgumentOutOfRangeException(nameof(windowSize));

    public double Add(double frequencyHz)
    {
        _window.Enqueue(frequencyHz);
        if (_window.Count > _windowSize) _window.Dequeue();

        var sorted = _window.Order().ToArray();
        return sorted[sorted.Length / 2];
    }

    public void Reset() => _window.Clear();
}
