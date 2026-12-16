using PayrollEngine.Patterns.SourceDriftDetection;
using Xunit;

namespace PayrollEngine.Patterns.Tests;

/// <summary>
/// Source Drift Detection — a change of the numbers in a source flags its values, layout noise does not
/// </summary>
public class SourceDriftDetectionTests
{
    [Fact]
    public void Check_ReorderedBlocks_IsNoChange()
    {
        var sources = new Structural.Sources();
        sources.Publish("a", "Rate R: 10%\nLimit L: 400");
        var snapshot = Structural.Snapshot.Freeze(sources, new Structural.NumberFingerprint(), [new("R", 0.1m, "a")]);
        sources.Publish("a", "Limit L: 400\nRate R: 10%");

        Assert.Empty(new Structural.DriftCheck(snapshot, sources, new Structural.NumberFingerprint()).Check());
    }

    [Fact]
    public void Check_TextWithoutNumbersAdded_IsNoChange()
    {
        var sources = new Structural.Sources();
        sources.Publish("a", "Rate R: 10%");
        var snapshot = Structural.Snapshot.Freeze(sources, new Structural.NumberFingerprint(), [new("R", 0.1m, "a")]);
        sources.Publish("a", "News: a new online portal\nRate R: 10%");

        Assert.Empty(new Structural.DriftCheck(snapshot, sources, new Structural.NumberFingerprint()).Check());
    }

    [Fact]
    public void Check_SourceUnreachableAfterFreeze_IsAFinding()
    {
        var sources = new Structural.Sources();
        sources.Publish("a", "Rate R: 10%");
        var snapshot = Structural.Snapshot.Freeze(sources, new Structural.NumberFingerprint(), [new("R", 0.1m, "a")]);
        sources.Publish("a", text: null);

        Assert.Equal(["R a unreachable, verify manually"], new Structural.DriftCheck(snapshot, sources, new Structural.NumberFingerprint()).Check());
    }

    [Fact]
    public void Check_SharedSourceChanged_FlagsEveryValueItBacks()
    {
        const string url = "https://gazette.example.org/1";
        var sources = new RealWorld.PublishedSources();
        sources.Publish(url, "Rate: 8.0 percent\nCeiling: 5,500");
        var snapshot = RealWorld.LexSnapshot.Freeze(sources, [new("Rate.2026", 0.08m, url), new("Ceiling.2026", 5500m, url)]);
        sources.Publish(url, "Rate: 8.0 percent\nCeiling: 5,600");

        Assert.Equal(
            ["Rate.2026 gazette.example.org/1 changed, verify again", "Ceiling.2026 gazette.example.org/1 changed, verify again"],
            new RealWorld.LexUrlCheck(snapshot, sources).Check());
    }
}
