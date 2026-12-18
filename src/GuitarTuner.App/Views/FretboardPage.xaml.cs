using GuitarTuner.Mobile.ViewModels;

namespace GuitarTuner.Mobile.Views;

public partial class FretboardPage : ContentPage
{
    private const double StringLabelWidth = 40;
    private const double FretWidth = 48;
    private const double RowHeight = 42;

    public FretboardPage(FretboardViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;

        // The grid shape depends on the layout size, which is known only to the view model.
        for (var column = 0; column < viewModel.ColumnCount; column++)
            Board.ColumnDefinitions.Add(new ColumnDefinition(column == 0 ? StringLabelWidth : FretWidth));
        for (var row = 0; row < viewModel.RowCount; row++)
            Board.RowDefinitions.Add(new RowDefinition(RowHeight));
    }
}
