using PayrollEngine.Patterns.CaseChange;
using Xunit;

namespace PayrollEngine.Patterns.Tests;

/// <summary>
/// Case Change — edge cases of submission and cancellation
/// </summary>
public class CaseChangeTests
{
    [Fact]
    public void Cancel_AlreadyCancelledChange_IsRejected()
    {
        var log = StructuralLog();
        var change = log.Submit("u1", "update", Day(1), Value("A", 10m, Day(1)));
        log.Cancel(change, "u2", "mistake", Day(2), out _);

        var second = log.Cancel(change, "u2", "mistake again", Day(3), out var error);

        Assert.Null(second);
        Assert.Equal("#1 is already cancelled", error);
        Assert.Equal(2, log.Changes.Count());
    }

    [Fact]
    public void Cancel_Cancellation_IsRejected()
    {
        var log = StructuralLog();
        var change = log.Submit("u1", "update", Day(1), Value("A", 10m, Day(1)));
        var cancellation = log.Cancel(change, "u2", "mistake", Day(2), out _)!;

        Assert.Null(log.Cancel(cancellation, "u2", "undo", Day(3), out var error));
        Assert.Equal("#2 is a cancellation and cannot be cancelled", error);
    }

    [Fact]
    public void Cancel_RestorePreviousWithoutPrevious_CompensatesWithZero()
    {
        var log = StructuralLog();
        var change = log.Submit("u1", "initial", Day(1), Value("A", 10m, Day(1)));

        var cancellation = log.Cancel(change, "u2", "mistake", Day(2), out _)!;

        Assert.Equal(0m, Assert.Single(cancellation.Values).Amount);
        Assert.Equal(0m, log.Resolve("A", Day(3)));
    }

    [Fact]
    public void Cancel_KeepsValuesOfCancelledChange()
    {
        var log = StructuralLog();
        var change = log.Submit("u1", "update", Day(1), Value("A", 10m, Day(1)), Value("B", 2m, Day(1)));

        var cancellation = log.Cancel(change, "u2", "mistake", Day(2), out _);

        Assert.Same(cancellation, change.CancelledBy);
        Assert.Equal([10m, 2m], change.Values.Select(x => x.Amount));
    }

    [Fact]
    public void Cancel_OlderChange_KeepsLaterChange()
    {
        var log = StructuralLog();
        log.Submit("u1", "initial", Day(1), Value("A", 10m, Day(1)));
        var wrong = log.Submit("u1", "wrong raise", Day(3), Value("A", 12m, Day(3)));
        log.Submit("u1", "correct raise", Day(5), Value("A", 15m, Day(5)));

        log.Cancel(wrong, "u2", "mistake", Day(6), out _);

        Assert.Equal(12m, log.Resolve("A", Day(4)));
        Assert.Equal(15m, log.Resolve("A", Day(7)));
    }

    [Fact]
    public void Submit_OneInvalidValue_StoresNoValue()
    {
        var log = RealWorldLog();

        var change = log.Submit("hr", "extension", Day(1),
            [new("Salary", 6000m, Day(1)), new("WorkingTime", 1.2m, Day(1))], out var error);

        Assert.Null(change);
        Assert.Equal("WorkingTime 1.20 exceeds 1.00", error);
        Assert.Empty(log.Changes);
    }

    [Fact]
    public void Cancel_InvertedMomentValue_SumsToZero()
    {
        var log = RealWorldLog();
        var change = log.Submit("hr", "bonus", Day(3), [new("Bonus", 800m, Day(3))], out _)!;

        log.Cancel(change, "hr", "not approved", Day(4), out _);

        Assert.Equal(800m, log.Resolve("Bonus", Day(1), Day(31), evaluationDate: Day(3)));
        Assert.Equal(0m, log.Resolve("Bonus", Day(1), Day(31), evaluationDate: Day(4)));
    }

    [Fact]
    public void Resolve_MomentValueOutsidePeriod_IsExcluded()
    {
        var log = RealWorldLog();
        log.Submit("hr", "bonus", Day(1), [new("Bonus", 800m, new DateTime(2026, 2, 1))], out _);

        Assert.Equal(0m, log.Resolve("Bonus", Day(1), Day(31), evaluationDate: Day(31)));
    }

    private static Structural.Value Value(string key, decimal amount, DateTime validFrom) =>
        new(key, amount, validFrom);

    private static Structural.ChangeLog StructuralLog() =>
        new(new Dictionary<string, Structural.ICancellationStrategy>
        {
            ["A"] = new Structural.RestorePrevious(),
            ["B"] = new Structural.Reset()
        });

    private static RealWorld.CaseChangeLog RealWorldLog() =>
        new(new Dictionary<string, RealWorld.CaseField>
        {
            ["Salary"] = new(new RealWorld.RestorePrevious()),
            ["WorkingTime"] = new(new RealWorld.RestorePrevious(), Maximum: 1.0m),
            ["Bonus"] = new(new RealWorld.Invert(), Moment: true)
        });

    private static DateTime Day(int day) => new(2026, 1, day);
}
