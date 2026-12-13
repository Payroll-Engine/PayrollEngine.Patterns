using System.Globalization;

namespace PayrollEngine.Patterns.DeterministicCoreIntelligentEdge;

/// <summary>
/// Deterministic Core, Intelligent Edge — structural code
/// </summary>
public static class Structural
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var api = new Api(new Core());
        var agent = new Agent();

        foreach (var proposal in agent.Propose())
        {
            var accepted = api.Submit(proposal, out var reason);
            output.WriteLine($"Proposal {proposal}: {(accepted ? "accepted" : $"rejected, {reason}")}");
        }

        output.WriteLine(string.Create(CultureInfo.InvariantCulture, $"Run 1: {api.Run(5000m):N2}"));
        output.WriteLine(string.Create(CultureInfo.InvariantCulture, $"Run 2: {api.Run(5000m):N2}"));

        var test = new Test(Input: 5000m, Expected: 400m);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Test input {test.Input}, expected {test.Expected:N2}: {(test.Verify(api) ? "passed" : "failed")}"));
        output.WriteLine($"Agent: {agent.Explain(api, 5000m)}");
    }

    /// <summary>
    /// The 'Artifact': a parameter value with its evidence
    /// </summary>
    internal sealed record Parameter(decimal Value, string? Evidence)
    {
        public override string ToString() =>
            string.Create(CultureInfo.InvariantCulture, $"X={Value} ({(Evidence == null ? "no evidence" : $"evidence: {Evidence}")})");
    }

    /// <summary>
    /// The 'Core': a pure calculation over data; it references no model
    /// </summary>
    internal sealed class Core
    {
        public decimal Calculate(decimal input, Parameter parameter) => input * parameter.Value;
    }

    /// <summary>
    /// The 'Api': the only boundary between edge and core; accepts artifacts, runs calculations
    /// </summary>
    internal sealed class Api(Core core)
    {
        private Parameter? parameter;

        public bool Submit(Parameter proposal, out string? reason)
        {
            reason = proposal.Evidence == null ? "evidence required" : null;
            if (reason == null)
            {
                parameter = proposal;
            }
            return reason == null;
        }

        public decimal Run(decimal input) =>
            parameter == null ? 0m : core.Calculate(input, parameter);

        public Parameter? Parameter => parameter;
    }

    /// <summary>
    /// The 'Agent': works at the edge through the api only; its proposals vary, the core does not
    /// </summary>
    internal sealed class Agent
    {
        public IEnumerable<Parameter> Propose() =>
        [
            new(0.081m, Evidence: null),
            new(0.08m, Evidence: "Source S1")
        ];

        public string Explain(Api api, decimal input) =>
            string.Create(CultureInfo.InvariantCulture, $"result {api.Run(input):N2} = {input} * {api.Parameter?.Value}");
    }

    /// <summary>
    /// The 'Test': the specification of the steady state, with an externally derived expected value
    /// </summary>
    internal sealed record Test(decimal Input, decimal Expected)
    {
        public bool Verify(Api api) => api.Run(Input) == Expected;
    }
}
