using GuitarTuner.Mobile.ViewModels;

namespace GuitarTuner.Mobile.Views;

public sealed class FretboardItemTemplateSelector : DataTemplateSelector
{
    public DataTemplate? FretNumber { get; set; }

    public DataTemplate? StringName { get; set; }

    public DataTemplate? Note { get; set; }

    public DataTemplate? RootNote { get; set; }

    protected override DataTemplate OnSelectTemplate(object item, BindableObject container) => item switch
    {
        FretboardItem { Kind: FretboardItemKind.FretNumber } when FretNumber is not null => FretNumber,
        FretboardItem { Kind: FretboardItemKind.StringName } when StringName is not null => StringName,
        FretboardItem { Kind: FretboardItemKind.RootNote } when RootNote is not null => RootNote,
        FretboardItem { Kind: FretboardItemKind.Note } when Note is not null => Note,
        _ => throw new InvalidOperationException($"No template for {item}."),
    };
}
