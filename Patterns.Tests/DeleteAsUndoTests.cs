using PayrollEngine.Patterns.DeleteAsUndo;
using Xunit;

namespace PayrollEngine.Patterns.Tests;

/// <summary>
/// Delete as Undo — a deleted mistake falsifies the replay of what was paid, a compensating change keeps it
/// </summary>
public class DeleteAsUndoTests
{
    private static readonly DateTime PaidOn = new(2026, 1, 31);
    private static readonly DateTime MistakeCreated = new(2026, 1, 20);

    [Fact]
    public void Delete_PaidMistake_ReplayNoLongerMatchesPayment()
    {
        var history = History();
        history.Delete(MistakeCreated);

        Assert.Equal(100m, history.ValueAsOf(PaidOn));
    }

    [Fact]
    public void Cancel_PaidMistake_ReplayStillMatchesPayment()
    {
        var history = History();
        history.Cancel(MistakeCreated, cancelled: new DateTime(2026, 2, 10));

        Assert.Equal(110m, history.ValueAsOf(PaidOn));
        Assert.Equal(100m, history.ValueAsOf(DateTime.MaxValue));
    }

    [Fact]
    public void DeleteCaseChange_Typo_ShrinksTheHistory()
    {
        var history = SalaryHistory();
        history.DeleteCaseChange(new DateTime(2026, 1, 10));

        Assert.Equal(1, history.Count);
    }

    [Fact]
    public void CancelCaseChange_Typo_DifferenceIsTheReversal()
    {
        var history = SalaryHistory();
        history.CancelCaseChange(new DateTime(2026, 1, 10), cancelledOn: new DateTime(2026, 2, 3));

        Assert.Equal(-45000m, history.SalaryAsOf(new DateTime(2026, 2, 28)) - history.SalaryAsOf(PaidOn));
        Assert.Equal(3, history.Count);
    }

    private static Structural.ChangeHistory History()
    {
        var history = new Structural.ChangeHistory();
        history.Add(100m, new DateTime(2026, 1, 5));
        history.Add(110m, MistakeCreated);
        return history;
    }

    private static RealWorld.CaseChangeHistory SalaryHistory()
    {
        var history = new RealWorld.CaseChangeHistory();
        history.AddCaseChange(5000m, new DateTime(2025, 12, 15));
        history.AddCaseChange(50000m, new DateTime(2026, 1, 10));
        return history;
    }
}
