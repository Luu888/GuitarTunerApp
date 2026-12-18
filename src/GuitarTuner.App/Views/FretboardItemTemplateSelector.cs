using GuitarTuner.Mobile.ViewModels;

namespace GuitarTuner.Mobile.Views;

public sealed class FretboardItemTemplateSelector : DataTemplateSelector
{
    public DataTemplate? FretNumber { get; set; }

    public DataTemplate? StringHead { get; set; }

    public DataTemplate? Cell { get; set; }

    protected override DataTemplate OnSelectTemplate(object item, BindableObject container) => item switch
    {
        FretNumberItem when FretNumber is not null => FretNumber,
        StringHeadItem when StringHead is not null => StringHead,
        FretCellItem when Cell is not null => Cell,
        _ => throw new InvalidOperationException($"No template for {item}."),
    };
}
