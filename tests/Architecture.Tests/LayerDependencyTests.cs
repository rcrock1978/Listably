using ArchUnitNET.Domain;
using ArchUnitNET.Loader;
using ArchUnitNET.xUnit;
using static ArchUnitNET.Fluent.ArchRuleDefinition;

namespace Listably.Architecture.Tests;

public class LayerDependencyTests
{
    private static readonly ArchUnitNET.Domain.Architecture Architecture = new ArchLoader()
        .LoadAssemblies(
            typeof(Domain.Common.AuditableEntity).Assembly,
            typeof(Application.Common.Interfaces.IContentGenerationService).Assembly,
            typeof(Infrastructure.AiServices.ContentGenerationServiceStub).Assembly,
            typeof(WebApi.Program).Assembly)
        .Build();

    private static readonly IObjectProvider<IType> DomainLayer =
        Types().That().ResideInAssembly(typeof(Domain.Common.AuditableEntity).Assembly).As("Domain");

    private static readonly IObjectProvider<IType> ApplicationLayer =
        Types().That().ResideInAssembly(typeof(Application.Common.Interfaces.IContentGenerationService).Assembly).As("Application");

    private static readonly IObjectProvider<IType> InfrastructureLayer =
        Types().That().ResideInAssembly(typeof(Infrastructure.AiServices.ContentGenerationServiceStub).Assembly).As("Infrastructure");

    private static readonly IObjectProvider<IType> WebApiLayer =
        Types().That().ResideInAssembly(typeof(WebApi.Program).Assembly).As("WebApi");

    [Fact]
    public void Domain_Should_Not_Depend_On_Application()
    {
        Classes().That().Are(DomainLayer).Should().NotDependOnAny(ApplicationLayer).Check(Architecture);
    }

    [Fact]
    public void Domain_Should_Not_Depend_On_Infrastructure()
    {
        Classes().That().Are(DomainLayer).Should().NotDependOnAny(InfrastructureLayer).Check(Architecture);
    }

    [Fact]
    public void Domain_Should_Not_Depend_On_WebApi()
    {
        Classes().That().Are(DomainLayer).Should().NotDependOnAny(WebApiLayer).Check(Architecture);
    }

    [Fact]
    public void Application_Should_Not_Depend_On_Infrastructure()
    {
        Classes().That().Are(ApplicationLayer).Should().NotDependOnAny(InfrastructureLayer).Check(Architecture);
    }

    [Fact]
    public void Application_Should_Not_Depend_On_WebApi()
    {
        Classes().That().Are(ApplicationLayer).Should().NotDependOnAny(WebApiLayer).Check(Architecture);
    }

    [Fact]
    public void Infrastructure_Should_Not_Depend_On_WebApi()
    {
        Classes().That().Are(InfrastructureLayer).Should().NotDependOnAny(WebApiLayer).Check(Architecture);
    }
}
