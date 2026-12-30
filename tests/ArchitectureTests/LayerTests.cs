using System.Reflection;
using NetArchTest.Rules;
using Xunit;

namespace ArchitectureTests;

public class LayerTests
{
    private static readonly Dictionary<string, Assembly> Layers = new()
    {
        ["SharedKernel"] = typeof(SharedKernel.Error).Assembly,
        ["Domain"] = typeof(Domain.Products.Product).Assembly,
        ["Application"] = typeof(Application.DependencyInjection).Assembly,
        ["Infrastructure"] = typeof(Infrastructure.DependencyInjection).Assembly
    };

    [Theory]
    [InlineData("SharedKernel", new[] { "Domain", "Application", "Infrastructure", "Web.Api" })]
    [InlineData("Domain", new[] { "Application", "Infrastructure", "Web.Api" })]
    [InlineData("Application", new[] { "Infrastructure", "Web.Api" })]
    [InlineData("Infrastructure", new[] { "Web.Api" })]
    public void Layer_ShouldNotDependOnHigherLayers(string layer, string[] forbidden)
    {
        var result = Types.InAssembly(Layers[layer])
            .ShouldNot()
            .HaveDependencyOnAny(forbidden)
            .GetResult();

        Assert.True(result.IsSuccessful, string.Join(", ", result.FailingTypeNames ?? []));
    }
}
