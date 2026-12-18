using GuitarTuner.Mobile.ViewModels;

namespace GuitarTuner.Mobile.Views;

public partial class ChordsPage : ContentPage
{
    public ChordsPage(ChordsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
