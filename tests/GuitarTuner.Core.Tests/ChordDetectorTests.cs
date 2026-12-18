using GuitarTuner.Core.Domain;

namespace GuitarTuner.Core.Tests;

public class ChordDetectorTests
{
    private static IReadOnlyList<ChordMatch> Identify(params string[] notes) =>
        ChordDetector.Identify(notes.Select(Note.Parse));

    private static string? Best(params string[] notes) =>
        Identify(notes) is [var first, ..] ? first.Name : null;

    [Theory]
    [InlineData("C", "C3", "E3", "G3", "C4", "E4")]
    [InlineData("Am", "A2", "E3", "A3", "C4", "E4")]
    [InlineData("G7", "G2", "B2", "D3", "G3", "B3", "F4")]
    [InlineData("Dm", "D3", "A3", "D4", "F4")]
    [InlineData("Em", "E2", "B2", "E3", "G3", "B3", "E4")]
    [InlineData("Asus2", "A2", "E3", "A3", "B3", "E4")]
    [InlineData("Cmaj7", "C3", "E3", "G3", "B3")]
    [InlineData("E5", "E2", "B2", "E3")]
    public void Identify_NamesCommonChords(string expected, params string[] notes) =>
        Assert.Equal(expected, Best(notes));

    [Fact]
    public void Identify_UsesSlashNotationForInversions() =>
        Assert.Equal("C/E", Best("E2", "G2", "C3", "E3"));

    [Fact]
    public void Identify_PrefersBassAsRootWhenReadingsTie() =>
        Assert.Equal("Am7", Best("A2", "C3", "E3", "G3"));

    [Fact]
    public void Identify_ListsAlternativeReadings()
    {
        var names = Identify("C3", "E3", "G3", "A3").Select(m => m.Name);
        Assert.Contains("C6", names);
        Assert.Contains("Am7/C", names);
    }

    [Fact]
    public void Identify_ReturnsNothingForSingleNoteOrOctaves()
    {
        Assert.Empty(ChordDetector.Identify([]));
        Assert.Empty(Identify("E2", "E3"));
    }

    [Fact]
    public void Identify_ReturnsNothingForUnknownCluster() =>
        Assert.Empty(Identify("C3", "C#3", "D3"));
}
