using GuitarTuner.Core.Domain;

namespace GuitarTuner.Core.Tests;

public class NoteTests
{
    [Theory]
    [InlineData("A4", 69)]
    [InlineData("C4", 60)]
    [InlineData("E2", 40)]
    [InlineData("F#3", 54)]
    [InlineData("Bb1", 34)]
    [InlineData("e2", 40)]
    public void Parse_ReturnsExpectedMidi(string text, int midi) =>
        Assert.Equal(midi, Note.Parse(text).Midi);

    [Theory]
    [InlineData("")]
    [InlineData("H2")]
    [InlineData("E")]
    [InlineData("E9")]
    [InlineData("E#x2")]
    public void Parse_RejectsInvalidNotation(string text)
    {
        var error = Assert.Throws<TuningFormatException>(() => Note.Parse(text));
        Assert.Equal(TuningFormatError.InvalidNote, error.Error);
    }

    [Fact]
    public void FrequencyHz_A4_MatchesConcertPitch() =>
        Assert.Equal(442, Note.Parse("A4").FrequencyHz(new ConcertPitch(442)), 6);

    [Fact]
    public void FrequencyHz_LowE_IsAbout82Hz() =>
        Assert.Equal(82.41, Note.Parse("E2").FrequencyHz(ConcertPitch.Standard), 2);

    [Fact]
    public void Nearest_RoundsToClosestSemitone() =>
        Assert.Equal(Note.Parse("A4"), Note.Nearest(445, ConcertPitch.Standard));

    [Fact]
    public void Name_And_Octave_AreDerivedFromMidi()
    {
        var note = Note.Parse("F#3");
        Assert.Equal("F♯", note.Name);
        Assert.Equal(3, note.Octave);
        Assert.Equal("F♯3", note.ToString());
    }

    [Theory]
    [InlineData(300, 430)]
    [InlineData(500, 450)]
    [InlineData(441, 441)]
    public void ConcertPitch_ClampsToSupportedRange(double input, double expected) =>
        Assert.Equal(expected, new ConcertPitch(input).Hz);
}
