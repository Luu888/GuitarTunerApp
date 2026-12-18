using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using GuitarTuner.Core.Domain;

namespace GuitarTuner.Mobile.ViewModels;

public sealed record ChordMarker(int Column, string Symbol, bool IsMuted);

public sealed record ChordFretCell(int Row, int Column, bool IsPressed);

public sealed partial class ChordsViewModel : ObservableObject
{
    public ChordsViewModel()
    {
        SelectedChord = Chords[0];
        ShowChord(SelectedChord);
    }

    public IReadOnlyList<Chord> Chords => ChordLibrary.All;

    public ObservableCollection<ChordMarker> Markers { get; } = [];

    public ObservableCollection<ChordFretCell> FretCells { get; } = [];

    [ObservableProperty]
    public partial Chord SelectedChord { get; set; }

    partial void OnSelectedChordChanged(Chord value) => ShowChord(value);

    private void ShowChord(Chord chord)
    {
        Markers.Clear();
        FretCells.Clear();
        for (var column = 0; column < chord.Frets.Count; column++)
        {
            var fret = chord.Frets[column];
            Markers.Add(new ChordMarker(
                column,
                fret == Chord.Muted ? "×" : fret == Chord.Open ? "○" : "●",
                fret == Chord.Muted));
            for (var row = 0; row < ChordLibrary.VisibleFrets; row++)
                FretCells.Add(new ChordFretCell(row, column, fret == row + 1));
        }
    }
}
