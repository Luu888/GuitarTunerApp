namespace GuitarTuner.Services;

/// <summary>YIN pitch detector for normalized mono PCM frames.</summary>
public sealed class YinPitchDetector
{
    private readonly int _sampleRate;
    private readonly float _threshold;
    private readonly int _minLag;
    private readonly int _maxLag;

    public YinPitchDetector(int sampleRate, float minFrequency = 65f, float maxFrequency = 500f, float threshold = 0.13f)
    {
        _sampleRate = sampleRate;
        _threshold = threshold;
        _minLag = Math.Max(2, (int)(sampleRate / maxFrequency));
        _maxLag = Math.Min(2048, (int)(sampleRate / minFrequency));
    }

    public float? Detect(float[] samples)
    {
        if (samples.Length < _maxLag * 2) return null;
        var difference = new float[_maxLag + 1];
        var cmnd = new float[_maxLag + 1];
        for (var tau = 1; tau <= _maxLag; tau++)
        {
            double sum = 0;
            // Fixed comparison length makes the difference function comparable across lags.
            var limit = samples.Length - _maxLag;
            for (var i = 0; i < limit; i++)
            {
                var delta = samples[i] - samples[i + tau];
                sum += delta * delta;
            }
            difference[tau] = (float)sum;
        }
        cmnd[0] = 1;
        double running = 0;
        for (var tau = 1; tau <= _maxLag; tau++)
        {
            running += difference[tau];
            cmnd[tau] = running <= 0 ? 1 : difference[tau] * tau / (float)running;
        }

        var selected = -1;
        for (var tau = _minLag; tau < _maxLag; tau++)
        {
            if (cmnd[tau] >= _threshold) continue;
            while (tau + 1 < _maxLag && cmnd[tau + 1] < cmnd[tau]) tau++;
            selected = tau;
            break;
        }
        if (selected < 0) return null;

        var betterTau = (float)selected;
        if (selected > 0 && selected < _maxLag)
        {
            var left = cmnd[selected - 1]; var center = cmnd[selected]; var right = cmnd[selected + 1];
            var denominator = left - 2 * center + right;
            if (Math.Abs(denominator) > 1e-9f)
                betterTau += 0.5f * (left - right) / denominator;
        }
        var confidence = 1f - cmnd[selected];
        if (confidence < 0.75f || betterTau <= 0) return null;
        var frequency = _sampleRate / betterTau;
        return float.IsFinite(frequency) ? frequency : null;
    }
}
