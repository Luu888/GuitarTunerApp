using GuitarTuner.Core.Application.Tuning;
using GuitarTuner.Core.Domain;

namespace GuitarTuner.Core.Tests;

public class TuningAnalyzerTests
{
    private static readonly ConcertPitch s_standard = ConcertPitch.Standard;

    [Fact]
    public void Analyze_ExactStringFrequency_IsInTune()
    {
        var a2 = Note.Parse("A2");
        var result = TuningAnalyzer.Analyze(a2.FrequencyHz(s_standard), BuiltInTunings.StandardE, s_standard);

        Assert.Equal(a2, result.Note);
        Assert.Equal(a2, result.MatchedString);
        Assert.Equal(0, result.Cents, 6);
        Assert.Equal(TuningState.InTune, result.State);
    }

    [Fact]
    public void Analyze_FlatString_ReportsNegativeCents()
    {
        var flat = Note.Parse("D3").FrequencyHz(s_standard) * Math.Pow(2, -20 / 1200.0);
        var result = TuningAnalyzer.Analyze(flat, BuiltInTunings.StandardE, s_standard);

        Assert.Equal(-20, result.Cents, 3);
        Assert.Equal(TuningState.TooLow, result.State);
    }

    [Fact]
    public void Analyze_NoteFarFromAnyString_HasNoMatchedString()
    {
        var result = TuningAnalyzer.Analyze(Note.Parse("C4").FrequencyHz(s_standard) * 1.03, BuiltInTunings.StandardE, s_standard);
        Assert.Null(result.MatchedString);
    }

    [Fact]
    public void Analyze_RespectsConcertPitch()
    {
        var pitch = new ConcertPitch(432);
        var result = TuningAnalyzer.Analyze(432, BuiltInTunings.StandardE, pitch);
        Assert.Equal(Note.Parse("A4"), result.Note);
        Assert.Equal(0, result.Cents, 6);
    }

    [Fact]
    public void AnalyzeAgainst_UsesTheChosenString()
    {
        var target = Note.Parse("E2");
        var sharp = target.FrequencyHz(s_standard) * Math.Pow(2, 12 / 1200.0);
        var result = TuningAnalyzer.AnalyzeAgainst(sharp, target, s_standard);

        Assert.Equal(12, result.Cents, 3);
        Assert.Equal(TuningState.TooHigh, result.State);
    }

    [Fact]
    public void Analyze_RejectsNonPositiveFrequency() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => TuningAnalyzer.Analyze(0, BuiltInTunings.StandardE, s_standard));
}
