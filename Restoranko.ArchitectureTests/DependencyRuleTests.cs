using NetArchTest.Rules;

namespace Restoranko.ArchitectureTests;

public class DependencyRuleTests
{
    // Matches Restoranko.Domains.<Ctx>.Domain(.Models|.Services|.Exceptions|...) for any <Ctx> -
    // precisely the inner Domain layer, excluding sibling Adapters/Ports namespaces.
    // NetArchTest's plain ResideInNamespace() does an exact/prefix match, not "contains", so a
    // single ".Domain." substring filter silently matches nothing (verified empirically).
    private const string DomainLayerPattern = @"^Restoranko\.Domains\.[^.]+\.Domain(\.|$)";
    private const string SharedNamespace = "Restoranko.Shared";

    [Fact]
    public void Domain_Should_Not_Reference_EntityFrameworkCore()
    {
        var result = Types.InAssembly(typeof(Shared.Result).Assembly)
            .That()
            .ResideInNamespaceMatching(DomainLayerPattern)
            .Should()
            .NotHaveDependencyOn("Microsoft.EntityFrameworkCore")
            .GetResult();

        Assert.True(result.IsSuccessful, DescribeFailures(result));
    }

    [Fact]
    public void Domain_Should_Not_Reference_Adapters()
    {
        var result = Types.InAssembly(typeof(Shared.Result).Assembly)
            .That()
            .ResideInNamespaceMatching(DomainLayerPattern)
            .Should()
            .NotHaveDependencyOnAny("Adapters")
            .GetResult();

        Assert.True(result.IsSuccessful, DescribeFailures(result));
    }

    [Fact]
    public void Domain_Should_Not_Reference_AspNetCore()
    {
        var result = Types.InAssembly(typeof(Shared.Result).Assembly)
            .That()
            .ResideInNamespaceMatching(DomainLayerPattern)
            .Should()
            .NotHaveDependencyOn("Microsoft.AspNetCore")
            .GetResult();

        Assert.True(result.IsSuccessful, DescribeFailures(result));
    }

    [Fact]
    public void Shared_Should_Have_No_Framework_Or_Domain_Dependencies()
    {
        var result = Types.InAssembly(typeof(Shared.Result).Assembly)
            .That()
            .ResideInNamespace(SharedNamespace)
            .Should()
            .NotHaveDependencyOnAny(
                "Microsoft.EntityFrameworkCore",
                "Microsoft.AspNetCore",
                "Restoranko.Domains")
            .GetResult();

        Assert.True(result.IsSuccessful, DescribeFailures(result));
    }

    private static string DescribeFailures(TestResult result)
    {
        if (result.FailingTypes is null)
        {
            return string.Empty;
        }

        var names = result.FailingTypes.Select(t => t.FullName);
        return "Failing types: " + string.Join(", ", names);
    }
}
