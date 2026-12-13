using PayrollEngine.Patterns.SupplementNeverEdit;
using Xunit;

namespace PayrollEngine.Patterns.Tests;

/// <summary>
/// Supplement, Never Edit — a correction adds an entry and keeps every earlier state answerable
/// </summary>
public class SupplementNeverEditTests
{
    [Fact]
    public void Append_Correction_KeepsTheEarlierEntry()
    {
        var store = new Structural.SupplementingStore();
        store.Append("A", new Structural.Entry(100m, ValidFrom: Day(1), Recorded: Day(1)));
        store.Append("A", new Structural.Entry(120m, ValidFrom: Day(10), Recorded: Day(12)));

        Assert.Equal(2, store.Count);
        Assert.Equal(100m, store.Value("A", Day(5), Day(31)));
    }

    [Fact]
    public void Value_SameValidFrom_LaterRecordedEntryWins()
    {
        var store = new Structural.SupplementingStore();
        store.Append("A", new Structural.Entry(100m, ValidFrom: Day(1), Recorded: Day(1)));
        store.Append("A", new Structural.Entry(90m, ValidFrom: Day(1), Recorded: Day(3)));

        Assert.Equal(90m, store.Value("A", Day(5), Day(31)));
        Assert.Equal(100m, store.Value("A", Day(5), Day(2)));
    }

    [Fact]
    public void Write_Correction_EditingStoreLosesTheEarlierValue()
    {
        var store = new Structural.EditingStore();
        store.Write("A", new Structural.Entry(100m, ValidFrom: Day(1), Recorded: Day(1)));
        store.Write("A", new Structural.Entry(120m, ValidFrom: Day(10), Recorded: Day(12)));

        Assert.Equal(1, store.Count);
        Assert.Equal(0m, store.Value("A", Day(5)));
    }

    [Fact]
    public void Salary_EvaluationBeforeCorrection_ReturnsThePaidValue()
    {
        var history = new RealWorld.SalaryHistory();
        history.Add(new RealWorld.SalaryValue(5500m, Start: new(2026, 4, 1), Created: new(2026, 3, 25)));
        history.Add(new RealWorld.SalaryValue(5400m, Start: new(2026, 4, 1), Created: new(2026, 5, 10)));

        Assert.Equal(5500m, history.Salary(new(2026, 4, 1), evaluationDate: new(2026, 5, 9)));
        Assert.Equal(5400m, history.Salary(new(2026, 4, 1), evaluationDate: new(2026, 5, 10)));
    }

    private static DateTime Day(int day) => new(2026, 1, day);
}
