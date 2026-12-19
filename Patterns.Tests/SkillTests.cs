using System.Text.RegularExpressions;
using Xunit;

namespace PayrollEngine.Patterns.Tests;

/// <summary>
/// The agent skills link existing pages only; the checklist skills list every anti-pattern;
/// every use case has exactly one skill, and every skill belongs to exactly one use case
/// </summary>
public partial class SkillTests
{
    private const string SiteUrl = "https://patterns.payrollengine.org/";

    private static readonly string[] ChecklistSkills = ["payroll-patterns-review", "payroll-patterns-test"];

    private static readonly string Root = FindRoot();

    private static readonly string[] Skills = Directory.GetDirectories(Path.Combine(Root, "skills"))
        .Select(Path.GetFileName).ToArray()!;

    private static readonly string[] UseCases = Directory.GetFiles(Path.Combine(Root, "docs", "usecases"), "*.md")
        .Select(Path.GetFileNameWithoutExtension).ToArray()!;

    public static TheoryData<string, string> SkillAntiPatterns
    {
        get
        {
            var data = new TheoryData<string, string>();
            var antiPatterns = Directory.GetFiles(Path.Combine(Root, "docs", "antipatterns"), "*.md")
                .Select(Path.GetFileNameWithoutExtension)
                .ToList();
            foreach (var skill in ChecklistSkills)
            {
                foreach (var antiPattern in antiPatterns)
                {
                    data.Add(skill, antiPattern!);
                }
            }
            return data;
        }
    }

    public static TheoryData<string> SkillNames => new(Skills);

    public static TheoryData<string> UseCaseNames => new(UseCases);

    [Fact]
    public void ChecklistSkills_Exist()
    {
        Assert.All(ChecklistSkills, skill => Assert.Contains(skill, Skills));
    }

    [Theory]
    [MemberData(nameof(SkillAntiPatterns))]
    public void Skill_AntiPattern_HasRow(string skill, string antiPattern)
    {
        Assert.Contains($"]({SiteUrl}antipatterns/{antiPattern}/)", ReadSkill(skill));
    }

    [Theory]
    [MemberData(nameof(SkillNames))]
    public void Skill_SiteLinks_Exist(string skill)
    {
        var missing = SiteLink().Matches(ReadSkill(skill))
            .Select(match => match.Groups[1].Value)
            .Where(page => !File.Exists(Path.Combine(Root, "docs", page + ".md")))
            .ToList();

        Assert.Empty(missing);
    }

    [Theory]
    [MemberData(nameof(SkillNames))]
    public void Skill_FrontMatter_NamesItsFolder(string skill)
    {
        Assert.StartsWith($"---\nname: {skill}\n", ReadSkill(skill).Replace("\r\n", "\n"));
    }

    [Theory]
    [MemberData(nameof(SkillNames))]
    public void Skill_FrontMatter_DeclaresLicenseAndCompatibility(string skill)
    {
        var frontMatter = FrontMatter(skill);

        Assert.Contains("\nlicense: MIT\n", frontMatter);
        Assert.Contains("\ncompatibility: ", frontMatter);
    }

    [Fact]
    public void Skills_ShareOneVersion()
    {
        var versions = Skills.Select(skill => SkillVersion().Match(FrontMatter(skill)))
            .Select(match => match.Success ? match.Groups[1].Value : null)
            .ToList();

        Assert.DoesNotContain(null, versions);
        Assert.Single(versions.Distinct());
    }

    [Theory]
    [MemberData(nameof(UseCaseNames))]
    public void UseCase_Header_NamesExistingSkill(string useCase)
    {
        var skill = UseCaseSkill(useCase);

        Assert.NotNull(skill);
        Assert.Contains(skill, Skills);
    }

    [Theory]
    [MemberData(nameof(SkillNames))]
    public void Skill_BelongsToOneUseCase(string skill)
    {
        Assert.Single(UseCases, useCase => UseCaseSkill(useCase) == skill);
    }

    [Theory]
    [MemberData(nameof(SkillNames))]
    public void Skill_LinksItsUseCase(string skill)
    {
        var useCase = UseCases.FirstOrDefault(useCase => UseCaseSkill(useCase) == skill);

        Assert.NotNull(useCase);
        Assert.Contains($"]({SiteUrl}usecases/{useCase}/)", ReadSkill(skill));
    }

    internal static string ReadUseCase(string useCase) =>
        File.ReadAllText(Path.Combine(Root, "docs", "usecases", useCase + ".md")).Replace("\r\n", "\n");

    private static string? UseCaseSkill(string useCase)
    {
        var match = UseCaseHeader().Match(ReadUseCase(useCase));
        return match.Success ? match.Groups[1].Value : null;
    }

    private static string FrontMatter(string skill)
    {
        var text = ReadSkill(skill).Replace("\r\n", "\n");
        return text[..(text.IndexOf("\n---\n", 4, StringComparison.Ordinal) + 1)];
    }

    private static string ReadSkill(string skill) =>
        File.ReadAllText(Path.Combine(Root, "skills", skill, "SKILL.md"));

    private static string FindRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory != null && !File.Exists(Path.Combine(directory.FullName, "mkdocs.yml")))
        {
            directory = directory.Parent;
        }
        return directory?.FullName ?? throw new DirectoryNotFoundException("Repository root with mkdocs.yml not found");
    }

    [GeneratedRegex(@"https://patterns\.payrollengine\.org/((?:patterns|antipatterns|usecases)/\w+|start)/")]
    private static partial Regex SiteLink();

    [GeneratedRegex(@"\nmetadata:\n  version: ""(\d+\.\d+\.\d+)""\n")]
    private static partial Regex SkillVersion();

    [GeneratedRegex(@"^\*Group:\* .+ · \*Primary actor:\* .+ · \*Skill:\* \[`([\w-]+)`\]\(https://github\.com/Payroll-Engine/PayrollEngine\.Patterns/tree/main/skills/\1\)$", RegexOptions.Multiline)]
    private static partial Regex UseCaseHeader();
}
