using PayrollEngine.Patterns.DirectTargetPeriodComputation;
using Xunit;

namespace PayrollEngine.Patterns.Tests;

/// <summary>
/// Direct Target-Period Computation — direct and sequential results agree, the log is the only input
/// </summary>
public class DirectTargetPeriodComputationTests
{
    [Fact]
    public void Calculate_EveryTargetMonth_DirectEqualsSequential()
    {
        var log = Log();
        var rule = new Structural.CappedRule(Cap: 130m);

        for (var month = 1; month <= 12; month++)
        {
            var context = new Structural.TargetContext(Month(month), Recorded);
            Assert.Equal(new Structural.SequentialEngine(log, rule).Calculate(context),
                new Structural.DirectEngine(log, rule).Calculate(context));
        }
    }

    [Fact]
    public void Calculate_AnyTargetMonth_DirectNeedsOneCalculation()
    {
        var direct = new Structural.DirectEngine(Log(), new Structural.CappedRule(Cap: 130m));

        direct.Calculate(new Structural.TargetContext(Month(12), Recorded));

        Assert.Equal(1, direct.Calculations);
    }

    [Fact]
    public void Calculate_CapReachedBeforeTarget_YieldsZero()
    {
        var direct = new Structural.DirectEngine(Log(), new Structural.CappedRule(Cap: 50m));

        Assert.Equal(0m, direct.Calculate(new Structural.TargetContext(Month(11), Recorded)));
    }

    [Fact]
    public void Value_FactRecordedAfterEvaluationTime_IsIgnored()
    {
        var log = Log();
        log.Append(new Structural.Fact(99m, ValidFrom: Month(1), Recorded: Recorded.AddDays(10)));

        Assert.Equal(10m, log.Value(Month(3), Recorded));
        Assert.Equal(99m, log.Value(Month(3), Recorded.AddDays(10)));
    }

    [Fact]
    public void Value_CorrectionRecordedAfterPlannedValue_LatestRecordedWins()
    {
        var log = Log();
        // an open-ended correction from March, recorded after the value planned from July
        log.Append(new Structural.Fact(12m, ValidFrom: Month(3), Recorded: Recorded.AddDays(10)));

        Assert.Equal(15m, log.Value(Month(8), Recorded));
        Assert.Equal(12m, log.Value(Month(8), Recorded.AddDays(10)));
        Assert.Equal(10m, log.Value(Month(2), Recorded.AddDays(10)));
    }

    [Fact]
    public void Salary_ScenarioValue_InvisibleInProduction()
    {
        var log = ForecastLog();

        Assert.Equal(5000m, log.Salary(Date(2027, 12, 1), Forecast(scenario: null)));
        Assert.Equal(6000m, log.Salary(Date(2027, 12, 1), Forecast("Raise2027")));
        Assert.Equal(5000m, log.Salary(Date(2027, 6, 1), Forecast("Raise2027")));
    }

    [Fact]
    public void Calculate_ScenarioForecast_DirectEqualsSequentialReplay()
    {
        var log = ForecastLog();
        var rule = new RealWorld.ContributionRule(AnnualCeiling: 63000m, Rate: 0.10m);

        for (var month = 1; month <= 12; month++)
        {
            var context = new RealWorld.ForecastContext(Date(2027, month, 1), Date(2026, 12, 13), "Raise2027");
            Assert.Equal(new RealWorld.SequentialReplay(log, rule).Calculate(context),
                new RealWorld.DirectForecast(log, rule).Calculate(context).Contribution);
        }
    }

    private static readonly DateTime Recorded = new(2026, 12, 1);

    private static Structural.EventLog Log()
    {
        var log = new Structural.EventLog();
        log.Append(new Structural.Fact(10m, ValidFrom: Month(1), Recorded: Recorded.AddDays(-1)));
        log.Append(new Structural.Fact(15m, ValidFrom: Month(7), Recorded: Recorded));
        return log;
    }

    private static RealWorld.CaseValueLog ForecastLog()
    {
        var log = new RealWorld.CaseValueLog();
        log.Add(new RealWorld.CaseValue(5000m, Start: Date(2027, 1, 1), Created: Date(2026, 11, 20)));
        log.Add(new RealWorld.CaseValue(6000m, Start: Date(2027, 7, 1), Created: Date(2026, 12, 10), Scenario: "Raise2027"));
        return log;
    }

    private static RealWorld.ForecastContext Forecast(string? scenario) =>
        new(Date(2027, 12, 1), Date(2026, 12, 13), scenario);

    private static DateTime Month(int month) => new(2027, month, 1);

    private static DateTime Date(int year, int month, int day) => new(year, month, day);
}
