using GuitarTuner.Core.Domain;

namespace GuitarTuner.Mobile.ViewModels;

public enum FretboardItemKind
{
    FretNumber,
    StringName,
    Note,
    RootNote,
}

public sealed record FretboardItem(int Row, int Column, string Text, FretboardItemKind Kind);

public sealed class FretboardViewModel
{
    public const int FretCount = 13;
    private const int RootPitchClass = 0; // C

    public FretboardViewModel()
    {
        var openStrings = BuiltInTunings.StandardE.Strings;
        var items = new List<FretboardItem>();

        for (var fret = 1; fret <= FretCount; fret++)
            items.Add(new FretboardItem(0, fret, fret.ToString(System.Globalization.CultureInfo.CurrentCulture), FretboardItemKind.FretNumber));

        for (var s = 0; s < openStrings.Count; s++)
            items.Add(new FretboardItem(s + 1, 0, NoteFormatter.WithSubscript(openStrings[s]), FretboardItemKind.StringName));

        items.AddRange(Fretboard.Layout(openStrings, FretCount).Select(cell => new FretboardItem(
            cell.StringIndex + 1,
            cell.Fret,
            cell.Note.Name,
            cell.Note.PitchClass == RootPitchClass ? FretboardItemKind.RootNote : FretboardItemKind.Note)));

        Items = items;
        RowCount = openStrings.Count + 1;
        ColumnCount = FretCount + 1;
    }

    public IReadOnlyList<FretboardItem> Items { get; }

    public int RowCount { get; }

    public int ColumnCount { get; }
}
