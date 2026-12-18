namespace GuitarTuner.Core.Application.Tuning;

/// <summary>YIN fundamental-frequency estimator for normalized mono PCM. Not thread-safe.</summary>
public sealed class YinPitchDetector
{
    private const int MaxLagLimit = 2048;
    private const float MinConfidence = 0.75f;

    private readonly int _sampleRate;
    private readonly float _threshold;
    private readonly int _minLag;
    private readonly int _maxLag;
    private readonly float[] _difference;
    private readonly float[] _normalizedDifference;

    public YinPitchDetector(int sampleRate, float minFrequencyHz = 65f, float maxFrequencyHz = 500f, float threshold = 0.13f)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(sampleRate);
        _sampleRate = sampleRate;
        _threshold = threshold;
        _minLag = Math.Max(2, (int)(sampleRate / maxFrequencyHz));
        _maxLag = Math.Min(MaxLagLimit, (int)(sampleRate / minFrequencyHz));
        _difference = new float[_maxLag + 1];
        _normalizedDifference = new float[_maxLag + 1];
    }

    /// <summary>Number of samples a frame must contain for a reliable estimate.</summary>
    public int RequiredSamples => _maxLag * 2;

    public double? Detect(ReadOnlySpan<float> samples)
    {
        if (samples.Length < RequiredSamples) return null;

        ComputeDifference(samples);
        ComputeNormalizedDifference();

        var lag = FindFirstDip();
        if (lag < 0) return null;

        var confidence = 1f - _normalizedDifference[lag];
        var refinedLag = RefineLag(lag);
        if (confidence < MinConfidence || refinedLag <= 0) return null;

        var frequency = _sampleRate / refinedLag;
        return double.IsFinite(frequency) ? frequency : null;
    }

    private void ComputeDifference(ReadOnlySpan<float> samples)
    {
        // A fixed comparison window keeps the difference function comparable across lags.
        var window = samples.Length - _maxLag;
        for (var lag = 1; lag <= _maxLag; lag++)
        {
            double sum = 0;
            for (var i = 0; i < window; i++)
            {
                var delta = samples[i] - samples[i + lag];
                sum += delta * delta;
            }

            _difference[lag] = (float)sum;
        }
    }

    private void ComputeNormalizedDifference()
    {
        _normalizedDifference[0] = 1;
        double runningSum = 0;
        for (var lag = 1; lag <= _maxLag; lag++)
        {
            runningSum += _difference[lag];
            _normalizedDifference[lag] = runningSum <= 0 ? 1 : _difference[lag] * lag / (float)runningSum;
        }
    }

    private int FindFirstDip()
    {
        for (var lag = _minLag; lag < _maxLag; lag++)
        {
            if (_normalizedDifference[lag] >= _threshold) continue;

            while (lag + 1 < _maxLag && _normalizedDifference[lag + 1] < _normalizedDifference[lag]) lag++;
            return lag;
        }

        return -1;
    }

    /// <summary>Parabolic interpolation around the minimum for sub-sample accuracy.</summary>
    private float RefineLag(int lag)
    {
        if (lag <= 0 || lag >= _maxLag) return lag;

        var left = _normalizedDifference[lag - 1];
        var center = _normalizedDifference[lag];
        var right = _normalizedDifference[lag + 1];
        var denominator = left - (2 * center) + right;
        return Math.Abs(denominator) > 1e-9f ? lag + (0.5f * (left - right) / denominator) : lag;
    }
}
