using System.ComponentModel;
using GuitarTuner.Mobile.ViewModels;

namespace GuitarTuner.Mobile.Views;

public partial class TunerPage : ContentPage
{
    private readonly TunerViewModel _viewModel;
    private bool _introPlayed;

    public TunerPage(TunerViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
        _viewModel.PropertyChanged += OnViewModelPropertyChanged;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (_introPlayed) return;

        // One orchestrated moment: the needle swings across the dial when the tuner first opens.
        _introPlayed = true;
        await Task.Delay(250);
        await Gauge.PlaySweepAsync();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _viewModel.StopCommand.Execute(null);
    }

    private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(TunerViewModel.NoteText):
                _ = BumpNoteAsync();
                break;
            case nameof(TunerViewModel.IsListening):
                UpdateLiveDot();
                break;
        }
    }

    private async Task BumpNoteAsync()
    {
        NoteLabel.AbortAnimation("ScaleTo");
        NoteLabel.Scale = 0.88;
        await NoteLabel.ScaleToAsync(1, 260, Easing.SpringOut);
    }

    private void UpdateLiveDot()
    {
        LiveDot.AbortAnimation("Breathe");
        LiveDot.Opacity = 1;
        if (!_viewModel.IsListening) return;

        new Animation(v => LiveDot.Opacity = v, 1, 0.25, Easing.SinInOut)
            .Commit(LiveDot, "Breathe", 16, 900, repeat: () => _viewModel.IsListening);
    }
}
