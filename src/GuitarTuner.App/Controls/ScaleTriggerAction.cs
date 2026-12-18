namespace GuitarTuner.Mobile.Controls;

/// <summary>Animates an element's scale when a trigger fires, e.g. a peg that swells when it becomes active.</summary>
public sealed class ScaleTriggerAction : TriggerAction<VisualElement>
{
    public double Scale { get; set; } = 1;

    public uint Duration { get; set; } = 220;

    public bool Spring { get; set; } = true;

    protected override void Invoke(VisualElement sender)
    {
        sender.AbortAnimation("ScaleTo");
        _ = sender.ScaleToAsync(Scale, Duration, Spring && Scale >= sender.Scale ? Easing.SpringOut : Easing.CubicOut);
    }
}
