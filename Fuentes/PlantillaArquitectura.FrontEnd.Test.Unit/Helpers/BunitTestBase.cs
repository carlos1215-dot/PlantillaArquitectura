using Bunit;
using PlantillaArquitectura.FrontEnd.Application.ApiClients;
using Microsoft.Extensions.DependencyInjection;
using Radzen;

namespace PlantillaArquitectura.FrontEnd.Test.Unit.Helpers;

public abstract class BunitTestBase
{
    protected Bunit.TestContext Ctx { get; private set; } = null!;
    protected Mock<IBackendApiClient> ApiMock { get; private set; } = null!;

    [SetUp]
    public void BaseSetUp()
    {
        Ctx = new Bunit.TestContext();
        ApiMock = new Mock<IBackendApiClient>();

        Ctx.Services.AddScoped<IBackendApiClient>(_ => ApiMock.Object);
        Ctx.Services.AddRadzenComponents();

        Ctx.JSInterop.Mode = JSRuntimeMode.Loose;
    }

    [TearDown]
    public void BaseTearDown()
    {
        Ctx?.Dispose();
    }

    protected IRenderedComponent<T> Render<T>(Action<ComponentParameterCollectionBuilder<T>>? parameterBuilder = null) where T : Microsoft.AspNetCore.Components.IComponent
    {
        return parameterBuilder is null
            ? Ctx.Render<T>()
            : Ctx.Render<T>(parameterBuilder);
    }
}

