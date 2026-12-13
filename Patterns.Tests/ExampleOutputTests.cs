using Xunit;

namespace PayrollEngine.Patterns.Tests;

/// <summary>
/// Every example writes exactly the output shown in its documentation page
/// </summary>
public class ExampleOutputTests
{
    public static TheoryData<string> ExampleNames => new(ExampleCatalog.Examples.Keys);

    [Theory]
    [MemberData(nameof(ExampleNames))]
    public void Output_MatchesExpectedFile(string exampleName)
    {
        var parts = exampleName.Split('.');
        var expectedFile = Path.Combine(AppContext.BaseDirectory, "Expected", parts[0], $"{parts[1]}.output.txt");
        Assert.True(File.Exists(expectedFile), $"Missing expected output file {expectedFile}");

        using var writer = new StringWriter();
        ExampleCatalog.Examples[exampleName](writer);

        Assert.Equal(Normalize(File.ReadAllText(expectedFile)), Normalize(writer.ToString()));
    }

    private static string Normalize(string text) =>
        text.Replace("\r\n", "\n").Trim();
}
