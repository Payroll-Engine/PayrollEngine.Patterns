using System.Text.RegularExpressions;
using Xunit;

namespace PayrollEngine.Patterns.Tests;

/// <summary>
/// The use case pages have the sections of the methodology; their flow links every step
/// to an existing anchor and shows every extension
/// </summary>
public partial class UseCaseTests
{
    private static readonly string[] Sections =
    [
        "Goal", "Actors", "Trigger", "Preconditions", "Postconditions", "Flow",
        "Steps", "Extensions", "Verification", "Skill", "Related Use Cases"
    ];

    [Theory]
    [MemberData(nameof(SkillTests.UseCaseNames), MemberType = typeof(SkillTests))]
    public void UseCase_Sections_FollowTheMethodology(string useCase)
    {
        var sections = Section().Matches(SkillTests.ReadUseCase(useCase))
            .Select(match => match.Groups[1].Value)
            .ToArray();

        Assert.Equal(Sections, sections);
    }

    [Theory]
    [MemberData(nameof(SkillTests.UseCaseNames), MemberType = typeof(SkillTests))]
    public void UseCase_FlowLinks_Exist(string useCase)
    {
        var text = SkillTests.ReadUseCase(useCase);
        var anchors = Anchors(text);
        var missing = FlowLink().Matches(text)
            .Select(match => match.Groups[1].Value)
            .Where(anchor => !anchors.Contains(anchor))
            .ToList();

        Assert.Empty(missing);
    }

    [Theory]
    [MemberData(nameof(SkillTests.UseCaseNames), MemberType = typeof(SkillTests))]
    public void UseCase_Steps_AreLinkedFromFlow(string useCase)
    {
        var text = SkillTests.ReadUseCase(useCase);
        var links = FlowLink().Matches(text)
            .Select(match => match.Groups[1].Value)
            .ToHashSet();
        var missing = StepAnchor().Matches(text)
            .Select(match => match.Groups[1].Value)
            .Where(anchor => !links.Contains(anchor))
            .ToList();

        Assert.NotEmpty(links);
        Assert.Empty(missing);
    }

    [Theory]
    [MemberData(nameof(SkillTests.UseCaseNames), MemberType = typeof(SkillTests))]
    public void UseCase_Extensions_AppearInFlow(string useCase)
    {
        var text = SkillTests.ReadUseCase(useCase);
        var missing = Extension().Matches(text)
            .Select(match => match.Groups[1].Value)
            .Where(extension => !text.Contains($"({extension})\" -->", StringComparison.Ordinal))
            .ToList();

        Assert.Empty(missing);
    }

    private static HashSet<string> Anchors(string text) =>
        StepAnchor().Matches(text)
            .Select(match => match.Groups[1].Value)
            .Concat(Section().Matches(text).Select(match => match.Groups[1].Value.ToLowerInvariant().Replace(' ', '-')))
            .ToHashSet();

    [GeneratedRegex(@"^## (.+)$", RegexOptions.Multiline)]
    private static partial Regex Section();

    [GeneratedRegex(@"^### .+ \{ #(step-\w+) \}$", RegexOptions.Multiline)]
    private static partial Regex StepAnchor();

    [GeneratedRegex(@"^  click \w+ href ""#([\w-]+)""", RegexOptions.Multiline)]
    private static partial Regex FlowLink();

    [GeneratedRegex(@"^\| \*\*(\d+[a-z])\*\* \|", RegexOptions.Multiline)]
    private static partial Regex Extension();
}
