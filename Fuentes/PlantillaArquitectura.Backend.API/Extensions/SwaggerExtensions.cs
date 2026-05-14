using Microsoft.OpenApi;

namespace PlantillaArquitectura.Backend.API.Extensions;

public static class SwaggerExtensions
{
    public static IServiceCollection ConfigurarSwagger(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "PlantillaArquitectura API",
                Version = "v1",
                Description = "API REST de PlantillaArquitectura"
            });
        });

        return services;
    }
}

