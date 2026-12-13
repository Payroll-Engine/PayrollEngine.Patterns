using System.Globalization;

namespace PayrollEngine.Patterns.TritemporalEventSourcing;

/// <summary>
/// Tritemporal Event Sourcing — structural code
/// </summary>
public static class Structural
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var log = new EventLog();
        log.TryAppend(new Event("A", 100m, ValidFrom: Date(2026, 1, 1), Recorded: Date(2025, 12, 15)), out _);
        log.TryAppend(new Event("A", 110m, ValidFrom: Date(2026, 3, 1), Recorded: Date(2026, 4, 10)), out _);
        log.TryAppend(new Event("A", 130m, ValidFrom: Date(2026, 9, 1), Recorded: Date(2026, 6, 1)), out _);

        var engine = new Engine(log);
        var now = Date(2026, 6, 30);
        Print(output, "Current", engine, new Coordinates(Date(2026, 6, 1), now));
        Print(output, "Audit", engine, new Coordinates(Date(2026, 3, 1), Date(2026, 3, 31)));
        var retro = Print(output, "Retro", engine, new Coordinates(Date(2026, 3, 1), now));
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Correction: {retro - engine.Calculate("A", new Coordinates(Date(2026, 3, 1), Date(2026, 3, 31)))}"));
        Print(output, "Forecast", engine, new Coordinates(Date(2026, 9, 1), Date(2026, 9, 30)));

        if (!log.TryAppend(new Event("A", 120m, ValidFrom: Date(2026, 3, 1), Recorded: Date(2026, 4, 10)), out var error))
        {
            output.WriteLine($"Rejected event: {error}");
        }
    }

    private static decimal Print(TextWriter output, string question, Engine engine, Coordinates coordinates)
    {
        var result = engine.Calculate("A", coordinates);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"{question} [period {coordinates.Period:yyyy-MM}, evaluation {coordinates.Evaluation:yyyy-MM-dd}]: {result}"));
        return result;
    }

    private static DateTime Date(int year, int month, int day) => new(year, month, day);

    /// <summary>
    /// The 'Event': a value with valid time and transaction time
    /// </summary>
    internal sealed record Event(string Key, decimal Value, DateTime ValidFrom, DateTime Recorded);

    /// <summary>
    /// The 'Coordinates': the queried period on the valid-time axis and the evaluation time
    /// </summary>
    internal sealed record Coordinates(DateTime Period, DateTime Evaluation);

    /// <summary>
    /// The 'EventLog': append-only; the transaction time is unique per key, so every evaluation time has one answer
    /// </summary>
    internal sealed class EventLog
    {
        private readonly List<Event> events = [];

        public bool TryAppend(Event @event, out string? error)
        {
            error = events.Any(x => x.Key == @event.Key && x.Recorded == @event.Recorded)
                ? string.Create(CultureInfo.InvariantCulture, $"recording time {@event.Recorded:yyyy-MM-dd} not unique")
                : null;
            if (error == null)
            {
                events.Add(@event);
            }
            return error == null;
        }

        public decimal Resolve(string key, Coordinates coordinates) =>
            events.Where(x => x.Key == key && x.Recorded <= coordinates.Evaluation && x.ValidFrom <= coordinates.Period)
                .OrderBy(x => x.ValidFrom)
                .ThenBy(x => x.Recorded)
                .Select(x => x.Value)
                .LastOrDefault();
    }

    /// <summary>
    /// The 'Engine': one calculation path for current, retro, audit and forecast; the coordinates are its input
    /// </summary>
    internal sealed class Engine(EventLog log)
    {
        public decimal Calculate(string key, Coordinates coordinates) => log.Resolve(key, coordinates);
    }
}
