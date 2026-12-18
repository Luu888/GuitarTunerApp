using System.ComponentModel;
using GuitarTuner.Mobile.ViewModels;

namespace GuitarTuner.Mobile.Views;

public partial class TunerPage : ContentPage
{
    private const uint NeedleAnimationMs = 85;
    private const double NeedleEdgePadding = 5;

    private readonly TunerViewModel _viewModel;

    public TunerPage(TunerViewModel viewModel)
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

    // Moving the needle depends on the rendered width of the meter, so it stays in the view.
    private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(TunerViewModel.NeedleOffset)) return;

        var travel = Math.Max(0, (MeterGrid.Width / 2) - NeedleEdgePadding);
        _ = Needle.TranslateToAsync(_viewModel.NeedleOffset * travel, 0, NeedleAnimationMs, Easing.CubicOut);
    }
}
