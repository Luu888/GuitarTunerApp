using System.Diagnostics;
using Microsoft.Maui.Graphics;

namespace GuitarTuner.Mobile.Controls;

/// <summary>
/// An analogue-style pitch gauge. The needle follows <see cref="Cents"/> through a damped spring,
/// and a ring pulses outwards the moment the pitch locks in.
/// </summary>
public sealed class TunerGauge : GraphicsView, IDrawable
{
    public static readonly BindableProperty CentsProperty = BindableProperty.Create(
        nameof(Cents), typeof(double), typeof(TunerGauge), 0d,
        propertyChanged: static (b, _, n) => ((TunerGauge)b).OnCentsChanged((double)n));

    public static readonly BindableProperty IsInTuneProperty = BindableProperty.Create(
        nameof(IsInTune), typeof(bool), typeof(TunerGauge), false,
        propertyChanged: static (b, _, n) => ((TunerGauge)b).OnInTuneChanged((bool)n));

    public static readonly BindableProperty IsActiveProperty = BindableProperty.Create(
        nameof(IsActive), typeof(bool), typeof(TunerGauge), false,
        propertyChanged: static (b, _, _) => ((TunerGauge)b).Redraw());

    public static readonly BindableProperty AccentColorProperty = ColorProperty(nameof(AccentColor), "#FF941F");
    public static readonly BindableProperty GlowColorProperty = ColorProperty(nameof(GlowColor), "#FFC36B");
    public static readonly BindableProperty EmberColorProperty = ColorProperty(nameof(EmberColor), "#E0533A");
    public static readonly BindableProperty TickColorProperty = ColorProperty(nameof(TickColor), "#A09280");
    public static readonly BindableProperty NeedleColorProperty = ColorProperty(nameof(NeedleColor), "#F3EAD8");

    private const double MaxCents = 50;
    private const double SweepAngle = 62;
    private const double Stiffness = 150;
    private const double Damping = 17;
    private const double PulseSeconds = 0.9;
    private const double RestCents = 0.04;

    private static readonly double[] s_sweepStops = [-42, 42, -16, 7, 0];

    private readonly Stopwatch _clock = new();
    private IDispatcherTimer? _timer;
    private double _position;
    private double _velocity;
    private double _target;
    private double _pulse = 1;
    private bool _sweeping;

    public TunerGauge()
    {
        Drawable = this;
        HandlerChanged += (_, _) =>
        {
            if (Handler is null) _timer?.Stop();
            else Redraw();
        };
    }

    /// <summary>Deviation from the target pitch, from -50 (flat) to +50 (sharp).</summary>
    public double Cents
    {
        get => (double)GetValue(CentsProperty);
        set => SetValue(CentsProperty, value);
    }

    public bool IsInTune
    {
        get => (bool)GetValue(IsInTuneProperty);
        set => SetValue(IsInTuneProperty, value);
    }

    /// <summary>False while the tuner is idle; the gauge is drawn dimmed.</summary>
    public bool IsActive
    {
        get => (bool)GetValue(IsActiveProperty);
        set => SetValue(IsActiveProperty, value);
    }

    public Color AccentColor
    {
        get => (Color)GetValue(AccentColorProperty);
        set => SetValue(AccentColorProperty, value);
    }

    public Color GlowColor
    {
        get => (Color)GetValue(GlowColorProperty);
        set => SetValue(GlowColorProperty, value);
    }

    public Color EmberColor
    {
        get => (Color)GetValue(EmberColorProperty);
        set => SetValue(EmberColorProperty, value);
    }

    public Color TickColor
    {
        get => (Color)GetValue(TickColorProperty);
        set => SetValue(TickColorProperty, value);
    }

    public Color NeedleColor
    {
        get => (Color)GetValue(NeedleColorProperty);
        set => SetValue(NeedleColorProperty, value);
    }

    /// <summary>A short start-up swing from side to side, like an amp warming up.</summary>
    public async Task PlaySweepAsync()
    {
        _sweeping = true;
        foreach (var stop in s_sweepStops)
        {
            _target = stop;
            EnsureRunning();
            await Task.Delay(260);
        }

        _sweeping = false;
        _target = Cents;
        EnsureRunning();
    }

    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        var width = dirtyRect.Width;
        var height = dirtyRect.Height;
        if (width <= 0 || height <= 0) return;

        var cx = width / 2;
        var cy = height - 14;
        var radius = (float)Math.Min((width / 2) - 14, height - 30);
        var dim = IsActive ? 1f : 0.45f;
        var closeness = 1 - (Math.Min(Math.Abs(_position), MaxCents) / MaxCents);

        DrawGlow(canvas, cx, cy, radius);
        DrawSweetSpot(canvas, cx, cy, radius, dim);
        DrawTicks(canvas, cx, cy, radius, dim);
        DrawDeviationArc(canvas, cx, cy, radius * 0.78f, closeness, dim);
        DrawPulse(canvas, cx, cy, radius);
        DrawNeedle(canvas, cx, cy, radius, dim);
    }

    private static BindableProperty ColorProperty(string name, string hex) =>
        BindableProperty.Create(name, typeof(Color), typeof(TunerGauge), Color.FromArgb(hex));

    private static double AngleFor(double cents) => Math.Clamp(cents, -MaxCents * 1.12, MaxCents * 1.12) / MaxCents * SweepAngle;

    private static PointF PointAt(float cx, float cy, double angleDegrees, float radius)
    {
        var radians = angleDegrees * Math.PI / 180;
        return new PointF(cx + (float)(Math.Sin(radians) * radius), cy - (float)(Math.Cos(radians) * radius));
    }

    private static Color Blend(Color from, Color to, double t)
    {
        t = Math.Clamp(t, 0, 1);
        return new Color(
            (float)(from.Red + ((to.Red - from.Red) * t)),
            (float)(from.Green + ((to.Green - from.Green) * t)),
            (float)(from.Blue + ((to.Blue - from.Blue) * t)),
            (float)(from.Alpha + ((to.Alpha - from.Alpha) * t)));
    }

    private Color DeviationColor(double closeness) => closeness < 0.5
        ? Blend(EmberColor, AccentColor, closeness * 2)
        : Blend(AccentColor, GlowColor, (closeness - 0.5) * 2);

    private void DrawGlow(ICanvas canvas, float cx, float cy, float radius)
    {
        if (!IsInTune || !IsActive) return;
        var glow = new RadialGradientPaint(
            [new PaintGradientStop(0, GlowColor.WithAlpha(0.28f)), new PaintGradientStop(1, GlowColor.WithAlpha(0f))])
        {
            Center = new Point(0.5, 1),
            Radius = 0.9,
        };
        canvas.SetFillPaint(glow, new RectF(cx - radius, cy - radius, radius * 2, radius * 2));
        canvas.FillCircle(cx, cy, radius);
    }

    private void DrawSweetSpot(ICanvas canvas, float cx, float cy, float radius, float dim)
    {
        var path = new PathF();
        var band = PitchBandAngle();
        for (var angle = -band; angle <= band + 0.01; angle += 1)
        {
            var point = PointAt(cx, cy, angle, radius * 0.97f);
            if (angle <= -band) path.MoveTo(point);
            else path.LineTo(point);
        }

        canvas.StrokeColor = (IsInTune ? GlowColor : AccentColor).WithAlpha((IsInTune ? 1f : 0.4f) * dim);
        canvas.StrokeSize = 6;
        canvas.StrokeLineCap = LineCap.Round;
        canvas.DrawPath(path);
    }

    private static double PitchBandAngle() => 5 / MaxCents * SweepAngle;

    private void DrawTicks(ICanvas canvas, float cx, float cy, float radius, float dim)
    {
        canvas.StrokeLineCap = LineCap.Round;
        for (var cents = -50; cents <= 50; cents += 5)
        {
            var major = cents % 25 == 0;
            var center = cents == 0;
            var angle = AngleFor(cents);
            var inner = radius * (center ? 0.82f : major ? 0.86f : 0.91f);
            var lit = Math.Abs(cents - _position) < 4 && IsActive;

            canvas.StrokeSize = center || major ? 3 : 2;
            canvas.StrokeColor = (lit ? GlowColor : TickColor).WithAlpha((lit ? 1f : major ? 0.9f : 0.55f) * dim);
            canvas.DrawLine(PointAt(cx, cy, angle, inner), PointAt(cx, cy, angle, radius * 0.99f));
        }
    }

    private void DrawDeviationArc(ICanvas canvas, float cx, float cy, float radius, double closeness, float dim)
    {
        if (!IsActive || Math.Abs(_position) < 0.5) return;

        var path = new PathF();
        var end = AngleFor(_position);
        var step = end > 0 ? 1 : -1;
        path.MoveTo(PointAt(cx, cy, 0, radius));
        for (var angle = 0.0; Math.Abs(angle) < Math.Abs(end); angle += step) path.LineTo(PointAt(cx, cy, angle, radius));
        path.LineTo(PointAt(cx, cy, end, radius));

        canvas.StrokeColor = DeviationColor(closeness).WithAlpha(0.85f * dim);
        canvas.StrokeSize = 4;
        canvas.StrokeLineCap = LineCap.Round;
        canvas.DrawPath(path);
    }

    private void DrawPulse(ICanvas canvas, float cx, float cy, float radius)
    {
        if (_pulse >= 1) return;
        var eased = 1 - Math.Pow(1 - _pulse, 3);
        canvas.StrokeColor = GlowColor.WithAlpha((float)(1 - _pulse) * 0.9f);
        canvas.StrokeSize = (float)(5 * (1 - _pulse)) + 1;
        canvas.DrawCircle(cx, cy, (float)(radius * (0.25 + (0.75 * eased))));
    }

    private void DrawNeedle(ICanvas canvas, float cx, float cy, float radius, float dim)
    {
        var angle = AngleFor(_position);
        var tip = PointAt(cx, cy, angle, radius * 0.94f);
        var tail = PointAt(cx, cy, angle + 180, radius * 0.1f);

        canvas.SaveState();
        if (IsInTune && IsActive) canvas.SetShadow(SizeF.Zero, 14, GlowColor);
        canvas.StrokeColor = NeedleColor.WithAlpha(dim);
        canvas.StrokeSize = 3;
        canvas.StrokeLineCap = LineCap.Round;
        canvas.DrawLine(tail, tip);
        canvas.RestoreState();

        canvas.FillColor = AccentColor.WithAlpha(dim);
        canvas.FillCircle(cx, cy, 11);
        canvas.FillColor = NeedleColor.WithAlpha(dim);
        canvas.FillCircle(cx, cy, 4.5f);
    }

    private void OnCentsChanged(double value)
    {
        if (_sweeping) return;
        _target = value;
        EnsureRunning();
    }

    private void OnInTuneChanged(bool inTune)
    {
        if (inTune && IsActive) _pulse = 0;
        EnsureRunning();
    }

    private void EnsureRunning()
    {
        if (Dispatcher is null) return;
        _timer ??= CreateTimer();
        if (_timer.IsRunning) return;
        _clock.Restart();
        _timer.Start();
    }

    private IDispatcherTimer CreateTimer()
    {
        var timer = Dispatcher.CreateTimer();
        timer.Interval = TimeSpan.FromMilliseconds(16);
        timer.Tick += (_, _) => Step();
        return timer;
    }

    private void Step()
    {
        var dt = Math.Min(_clock.Elapsed.TotalSeconds, 0.05);
        _clock.Restart();

        _velocity += ((Stiffness * (_target - _position)) - (Damping * _velocity)) * dt;
        _position += _velocity * dt;
        if (_pulse < 1) _pulse = Math.Min(1, _pulse + (dt / PulseSeconds));

        var settled = Math.Abs(_target - _position) < RestCents && Math.Abs(_velocity) < RestCents && _pulse >= 1 && !_sweeping;
        if (settled)
        {
            _position = _target;
            _velocity = 0;
            _timer?.Stop();
        }

        Redraw();
    }

    private void Redraw() => Invalidate();
}
