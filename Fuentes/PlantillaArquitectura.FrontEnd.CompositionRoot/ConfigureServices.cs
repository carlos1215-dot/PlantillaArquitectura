using PlantillaArquitectura.FrontEnd.Application.ApiClients;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace PlantillaArquitectura.FrontEnd.CompositionRoot;

public static class ConfigureServices
{
    public static IServiceCollection ConfigurarServicios(this IServiceCollection services)
    {
        //EJEMPLO
        //services.AddScoped<IBackendApiClient, BackendApiClient>();

        return services;
    }

    public static IServiceCollection ConfigurarHttpClients(this IServiceCollection services, IConfiguration configuration)
    {
        var backendUrl = configuration["BackendUrl"];

        if (string.IsNullOrWhiteSpace(backendUrl))
        {
            throw new InvalidOperationException("No se ha configurado BackendUrl.");
        }

        services.AddHttpClient<IBackendApiClient, BackendApiClient>(client =>
        {
            client.BaseAddress = new Uri(backendUrl);
        });

        //services.AddHttpClient<IGDPClient, GDPClient>(client =>
        //{
        //    client.BaseAddress = new Uri(backendUrl);
        //    client.Timeout = TimeSpan.FromSeconds(30);
        //});

        return services;
    }
}

