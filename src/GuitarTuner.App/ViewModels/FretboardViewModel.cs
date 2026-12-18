using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GuitarTuner.Core.Domain;

namespace GuitarTuner.Mobile.ViewModels;

/// <summary>A cell of the fretboard grid.</summary>
public abstract class FretboardItem(int row, int column) : ObservableObject
{
    public int Row { get; } = row;

    public int Column { get; } = column;
}

public sealed class FretNumberItem(int fret, bool hasInlay) : FretboardItem(0, fret)
{
    public string Text { get; } = fret.ToString(System.Globalization.CultureInfo.CurrentCulture);

    public bool HasInlay { get; } = hasInlay;
}

/// <summary>The nut-side label of a string; tapping it toggles the open string.</summary>
public sealed partial class StringHeadItem(int row, Note note, Action<StringHeadItem> onToggle) : FretboardItem(row, 0)
{
    public Note Note { get; } = note;

    public string Text { get; } = NoteFormatter.WithSubscript(note);

    [ObservableProperty]
    public partial bool IsOpen { get; set; }

    [RelayCommand]
    private void Toggle() => onToggle(this);
}

/// <summary>A tappable fret position on one string.</summary>
public sealed partial class FretCellItem(int row, int fret, Note note, double stringThickness, Action<FretCellItem> onToggle)
    : FretboardItem(row, fret)
{
    public int StringIndex { get; } = row - 1;

    public int Fret { get; } = fret;

    public Note Note { get; } = note;

    public string Text { get; } = note.Name;

    public double StringThickness { get; } = stringThickness;

    [ObservableProperty]
    public partial bool IsSelected { get; set; }

    [RelayCommand]
    private void Toggle() => onToggle(this);
}

public sealed partial class FretboardViewModel : ObservableObject
{
    public const int FretCount = 13;
    private const int OpenFret = 0;
    private static readonly HashSet<int> s_inlayFrets = [3, 5, 7, 9, 12];

    private readonly IReadOnlyList<Note> _openStrings = BuiltInTunings.StandardE.Strings;
    private readonly int?[] _fretByString;
    private readonly List<StringHeadItem> _heads = [];
    private readonly List<FretCellItem> _cells = [];

    public FretboardViewModel()
    {
        _fretByString = new int?[_openStrings.Count];
        BuildItems();
        ShowChord();
    }

    public ObservableCollection<FretboardItem> Items { get; } = [];

    public int RowCount => _openStrings.Count + 1;

    public int ColumnCount => FretCount + 1;

    [ObservableProperty]
    public partial string ChordName { get; private set; } = "—";

    [ObservableProperty]
    public partial string ChordNotes { get; private set; } = string.Empty;

    [ObservableProperty]
    public partial string ChordAlternatives { get; private set; } = string.Empty;

    [ObservableProperty]
    public partial string Hint { get; private set; } = string.Empty;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(ClearCommand))]
    public partial bool HasSelection { get; private set; }

    [RelayCommand(CanExecute = nameof(HasSelection))]
    private void Clear()
    {
        Array.Clear(_fretByString);
        SyncSelection();
    }

    private void BuildItems()
    {
        for (var fret = 1; fret <= FretCount; fret++)
            Items.Add(new FretNumberItem(fret, s_inlayFrets.Contains(fret)));

        for (var s = 0; s < _openStrings.Count; s++)
        {
            var head = new StringHeadItem(s + 1, _openStrings[s], ToggleOpen);
            _heads.Add(head);
            Items.Add(head);

            // Wound strings at the top are thicker.
            var thickness = 3.2 - (s * 0.45);
            for (var fret = 1; fret <= FretCount; fret++)
            {
                var cell = new FretCellItem(s + 1, fret, new Note(_openStrings[s].Midi + fret), thickness, ToggleFret);
                _cells.Add(cell);
                Items.Add(cell);
            }
        }
    }

    private void ToggleFret(FretCellItem cell)
    {
        _fretByString[cell.StringIndex] = _fretByString[cell.StringIndex] == cell.Fret ? null : cell.Fret;
        SyncSelection();
    }

    private void ToggleOpen(StringHeadItem head)
    {
        var index = head.Row - 1;
        _fretByString[index] = _fretByString[index] == OpenFret ? null : OpenFret;
        SyncSelection();
    }

    private void SyncSelection()
    {
        foreach (var cell in _cells) cell.IsSelected = _fretByString[cell.StringIndex] == cell.Fret;
        foreach (var head in _heads) head.IsOpen = _fretByString[head.Row - 1] == OpenFret;
        HasSelection = _fretByString.Any(f => f is not null);
        ShowChord();
    }

    private void ShowChord()
    {
        var sounding = Enumerable.Range(0, _fretByString.Length)
            .Where(s => _fretByString[s] is not null)
            .Select(s => new Note(_openStrings[s].Midi + _fretByString[s]!.Value))
            .ToList();

        ChordNotes = string.Join(" – ", sounding.OrderBy(n => n.Midi).Select(n => n.Name).Distinct());
        ChordAlternatives = string.Empty;

        switch (sounding.Count)
        {
            case 0:
                ChordName = "—";
                Hint = "Dotknij pól na gryfie, a nazwę akordu zobaczysz od razu. Dotknij nazwy struny, żeby zagrać ją pustą.";
                return;
            case 1:
                ChordName = sounding[0].Name;
                Hint = "Jedna nuta to jeszcze nie akord. Dodaj kolejną.";
                return;
        }

        var matches = ChordDetector.Identify(sounding);
        if (matches.Count == 0)
        {
            ChordName = "?";
            Hint = "Nie rozpoznaję tego zestawu dźwięków. Zmień jedną z nut.";
            return;
        }

        ChordName = matches[0].Name;
        Hint = string.Empty;
        if (matches.Count > 1)
            ChordAlternatives = "Albo: " + string.Join(", ", matches.Skip(1).Take(3).Select(m => m.Name));
    }
}
