namespace GuitarTuner.Core.Domain;

public sealed record FretCell(int StringIndex, int Fret, Note Note);

public static class Fretboard
{
    /// <summary>Notes for every fret from 1 to <paramref name="fretCount"/> on each open string, ordered string by string.</summary>
    public static IReadOnlyList<FretCell> Layout(IReadOnlyList<Note> openStrings, int fretCount)
    {
        ArgumentNullException.ThrowIfNull(openStrings);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(fretCount);
        return
        [
            .. from s in Enumerable.Range(0, openStrings.Count)
               from fret in Enumerable.Range(1, fretCount)
               select new FretCell(s, fret, new Note(openStrings[s].Midi + fret)),
        ];
    }
}
