using System.ComponentModel;
using GuitarTuner.Mobile.ViewModels;

namespace GuitarTuner.Mobile.Views;

public partial class MetronomePage : ContentPage
{
    private const double SwingDegrees = 24;

    private readonly MetronomeViewModel _viewModel;

    public MetronomePage(MetronomeViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
        _viewModel.PropertyChanged += OnViewModelPropertyChanged;
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _viewModel.StopCommand.Execute(null);
    }

    private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(MetronomeViewModel.BeatCounter)) return;

        Pendulum.AbortAnimation("RotateTo");
        if (_viewModel.BeatCounter == 0)
        {
            _ = Pendulum.RotateToAsync(0, 250, Easing.CubicOut);
            return;
        }

        // Odd beats swing right, even beats swing left; the stroke lasts exactly one beat.
        var target = _viewModel.BeatCounter % 2 == 1 ? SwingDegrees : -SwingDegrees;
        _ = Pendulum.RotateToAsync(target, (uint)Math.Max(60, _viewModel.BeatIntervalMs), Easing.SinInOut);
    }
}
