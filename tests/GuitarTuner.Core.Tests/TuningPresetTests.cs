using GuitarTuner.Core.Domain;

namespace GuitarTuner.Core.Tests;

public class TuningPresetTests
{
    [Fact]
    public void Parse_BuildsStringsFromNotation()
    {
        var preset = TuningPreset.Parse("Drop D", "D2, A2, D3, G3, B3, E4");
        Assert.Equal(6, preset.Strings.Count);
        Assert.Equal("D2,A2,D3,G3,B3,E4", preset.ToNotation());
    }

    [Theory]
    [InlineData("E2,A2,D3")]
    [InlineData("E2,A2,D3,G3,B3,E4,A4,D5,G5")]
    public void Parse_RejectsUnsupportedStringCount(string notes)
    {
        var error = Assert.Throws<TuningFormatException>(() => TuningPreset.Parse("x", notes));
        Assert.Equal(TuningFormatError.InvalidStringCount, error.Error);
    }

    [Fact]
    public void BuiltIns_AreValidAndMarkedBuiltIn()
    {
        Assert.Equal(9, BuiltInTunings.All.Count);
        Assert.All(BuiltInTunings.All, p => Assert.True(p.IsBuiltIn));
        Assert.Equal("E2,A2,D3,G3,B3,E4", BuiltInTunings.StandardE.ToNotation());
    }

    [Fact]
    public void Fretboard_Layout_ContinuesChromaticallyFromOpenString()
    {
        var cells = Fretboard.Layout([Note.Parse("E2")], 13);
        Assert.Equal(13, cells.Count);
        Assert.Equal(Note.Parse("F2"), cells[0].Note);
        Assert.Equal(Note.Parse("F3"), cells[^1].Note);
    }

    [Fact]
    public void ChordLibrary_EveryChordHasOneFretPerString() =>
        Assert.All(ChordLibrary.All, c => Assert.Equal(ChordLibrary.Strings, c.Frets.Count));
}
