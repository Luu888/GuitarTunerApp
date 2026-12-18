using System.ComponentModel;
using GuitarTuner.Mobile.ViewModels;

namespace GuitarTuner.Mobile.Views;

public partial class FretboardPage : ContentPage
{
    private const double StringHeadWidth = 76;
    private const double FretWidth = 58;
    private const double FretNumberHeight = 26;
    private const double StringRowHeight = 46;

    public FretboardPage(FretboardViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
        viewModel.PropertyChanged += OnViewModelPropertyChanged;

        // The grid shape depends on the layout size, which is known only to the view model.
        for (var column = 0; column < viewModel.ColumnCount; column++)
            Board.ColumnDefinitions.Add(new ColumnDefinition(column == 0 ? StringHeadWidth : FretWidth));
        Board.RowDefinitions.Add(new RowDefinition(FretNumberHeight));
        for (var row = 1; row < viewModel.RowCount; row++)
            Board.RowDefinitions.Add(new RowDefinition(StringRowHeight));
    }

    private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(FretboardViewModel.ChordName)) return;

        // Show that the reading just changed.
        ChordLabel.AbortAnimation("ScaleTo");
        ChordLabel.Scale = 0.86;
        _ = ChordLabel.ScaleToAsync(1, 300, Easing.SpringOut);
    }
}
