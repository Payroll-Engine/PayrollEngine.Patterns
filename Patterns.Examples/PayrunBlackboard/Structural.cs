namespace PayrollEngine.Patterns.PayrunBlackboard;

/// <summary>
/// Payrun Blackboard — structural code
/// </summary>
public static class Structural
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        Subject[] subjects = [new("e1", Flagged: true), new("e2", Flagged: false)];

        var run = new Payrun(sharedSubjectBoard: false);
        foreach (var (subject, consumer) in run.Execute(subjects))
        {
            output.WriteLine($"{subject}: consumer {consumer}");
        }
        output.WriteLine($"Run board: subjects {run.Board.Get("Subjects")}, flagged {run.Board.Get("Flagged")}; stored results {run.StoredResults}");

        // the counterpart: one board for all subjects
        var leaking = new Payrun(sharedSubjectBoard: true).Execute(subjects);
        output.WriteLine($"One subject board for all subjects: e2 consumer {leaking.Last().Consumer}");
    }

    /// <summary>
    /// A subject of the run
    /// </summary>
    internal sealed record Subject(string Name, bool Flagged);

    /// <summary>
    /// The 'Blackboard': intermediate state of a scope, never stored as a result
    /// </summary>
    internal sealed class Blackboard
    {
        private readonly Dictionary<string, int> entries = [];

        public void Set(string key, int value) => entries[key] = value;

        public int Get(string key) => entries.GetValueOrDefault(key);
    }

    /// <summary>
    /// The 'Run': a run board for the whole run and a fresh subject board for every subject
    /// </summary>
    internal sealed class Payrun(bool sharedSubjectBoard)
    {
        public Blackboard Board { get; } = new();

        public int StoredResults { get; private set; }

        public IReadOnlyList<(string Subject, int Consumer)> Execute(IEnumerable<Subject> subjects)
        {
            var results = new List<(string, int)>();
            var shared = new Blackboard();
            foreach (var subject in subjects)
            {
                var board = sharedSubjectBoard ? shared : new Blackboard();

                // the producer posts only when it has something to say
                if (subject.Flagged)
                {
                    board.Set("X", 1);
                    Board.Set("Flagged", Board.Get("Flagged") + 1);
                }
                // the consumer runs later and reads the board
                var consumer = board.Get("X");

                Board.Set("Subjects", Board.Get("Subjects") + 1);
                results.Add((subject.Name, consumer));
                StoredResults++;
            }
            return results;
        }
    }
}
