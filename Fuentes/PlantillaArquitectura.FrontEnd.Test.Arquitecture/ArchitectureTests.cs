using NetArchTest.Rules;

namespace PlantillaArquitectura.FrontEnd.Test.Arquitecture;

[TestFixture]
public class ArchitectureTests
{
    [Test]
    public void FrontEndApplication_NoDebeDependeDe_BackendDirectamente()
    {
        //var result = Types.InAssembly(typeof(Application.OpenApi.BackendApiClient).Assembly)
        //    .ShouldNot()
        //    .HaveDependencyOnAny(
        //        "PlantillaArquitectura.Backend.Domain",
        //        "PlantillaArquitectura.Backend.Application",
        //        "PlantillaArquitectura.Backend.Infrastructure")
        //    .GetResult();

        //Assert.That(result.IsSuccessful, Is.True,
        //    "FrontEnd.Application no debe depender directamente de capas del Backend.");
    }

    [Test]
    public void FrontEndUI_NoDebeDependeDe_BackendDirectamente()
    {
        //var result = Types.InAssembly(typeof(UI.Intranet.App).Assembly)
        //    .ShouldNot()
        //    .HaveDependencyOnAny(
        //        "PlantillaArquitectura.Backend.Domain",
        //        "PlantillaArquitectura.Backend.Application",
        //        "PlantillaArquitectura.Backend.Infrastructure")
        //    .GetResult();

        //Assert.That(result.IsSuccessful, Is.True,
        //    "FrontEnd.UI.Intranet no debe depender directamente de capas del Backend.");
    }
}

