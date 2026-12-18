using GuitarTuner.Mobile.ViewModels;

namespace GuitarTuner.Mobile.Views;

public partial class MetronomePage : ContentPage
{
    private readonly MetronomeViewModel _viewModel;

    public MetronomePage(MetronomeViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _viewModel.StopCommand.Execute(null);
    }
}
