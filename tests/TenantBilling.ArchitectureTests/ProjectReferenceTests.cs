using System.Xml.Linq;

namespace TenantBilling.ArchitectureTests;

public sealed class ProjectReferenceTests
{
    public static TheoryData<string, string[]> AllowedReferences =>
        new()
        {
            { "src/TenantBilling.Domain/TenantBilling.Domain.csproj", [] },
            { "src/TenantBilling.Application/TenantBilling.Application.csproj", ["TenantBilling.Domain"] },
            {
                "src/TenantBilling.Infrastructure/TenantBilling.Infrastructure.csproj",
                ["TenantBilling.Application", "TenantBilling.Domain"]
            },
            { "src/TenantBilling.Api/TenantBilling.Api.csproj", ["TenantBilling.Application", "TenantBilling.Infrastructure"] }
        };

    [Theory]
    [MemberData(nameof(AllowedReferences))]
    public void Project_should_reference_only_the_expected_internal_projects(
        string relativeProjectPath,
        string[] expectedProjectNames)
    {
        var repositoryRoot = FindRepositoryRoot();
        var projectPath = Path.Combine(repositoryRoot, relativeProjectPath.Replace('/', Path.DirectorySeparatorChar));

        var actualProjectNames = XDocument
            .Load(projectPath)
            .Descendants("ProjectReference")
            .Select(reference => reference.Attribute("Include")?.Value)
            .Where(include => !string.IsNullOrWhiteSpace(include))
            .Select(include => Path.GetFileNameWithoutExtension(include))
            .OrderBy(name => name, StringComparer.Ordinal)
            .ToArray()!;

        var orderedExpected = expectedProjectNames
            .OrderBy(name => name, StringComparer.Ordinal)
            .ToArray();

        Assert.Equal(orderedExpected, actualProjectNames);
    }

    private static string FindRepositoryRoot()
    {
        var current = new DirectoryInfo(AppContext.BaseDirectory);

        while (current is not null)
        {
            if (File.Exists(Path.Combine(current.FullName, "TenantBillingApi.sln")))
            {
                return current.FullName;
            }

            current = current.Parent;
        }

        throw new InvalidOperationException("Could not find repository root.");
    }
}
