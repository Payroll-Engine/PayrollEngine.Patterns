using PayrollEngine.Patterns.CoincidentalMatch;
using Xunit;

namespace PayrollEngine.Patterns.Tests;

/// <summary>
/// Coincidental Match — a number found somewhere in the source is no evidence; the anchored match binds it to its passage and its year
/// </summary>
public class CoincidentalMatchTests
{
    [Fact]
    public void Verify_QuoteNotInSource_IsReported()
    {
        var match = new Structural.AnchoredMatch(new Structural.Source(["Rate R: 12%"]));

        Assert.Equal("quote not found", match.Verify(new("R", 0.12m, Year: 2026, Quote: "the rate R is 12%")));
    }

    [Fact]
    public void Verify_UnchangedValueInTwoYearTable_IsFound()
    {
        var match = new Structural.AnchoredMatch(new Structural.Source(["Limit L 2025: 4,350", "Limit L 2026: 4,350 (unchanged)"]));

        Assert.Equal("found", match.Verify(new("L", 4350m, Year: 2026)));
    }

    [Fact]
    public void Verify_YearInSource_IsNoValue()
    {
        var source = new Structural.Source(["Amount M: 3,400 from 2026."]);

        Assert.Equal("not found", new Structural.AnywhereMatch(source).Verify(new("M", 2026m, Year: 2026)));
        Assert.Equal("not found", new Structural.AnchoredMatch(source).Verify(new("M", 2026m, Year: 2026)));
    }

    [Fact]
    public void Verify_QuoteHoldingAnotherYear_StaysWeak()
    {
        var page = new RealWorld.GazettePage(["Annex: previous ceilings 5,500 (2025) and 5,300 (2024)."]);

        Assert.Equal("weak (only next to 2025, 2024)",
            new RealWorld.LexVerifySource(page).Verify(new("ContributionCeiling.2026", 5500m, Year: 2026, SourceQuote: "previous ceilings 5,500 (2025)")));
    }
}
