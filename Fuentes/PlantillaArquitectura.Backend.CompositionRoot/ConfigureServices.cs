using PlantillaArquitectura.Backend.Application.Common;
using PlantillaArquitectura.Backend.Infrastructure.DataBase;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace PlantillaArquitectura.Backend.CompositionRoot;

public static class ConfigureServices
{
    public static IServiceCollection ConfigurarBaseDeDatos(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<DataContext>(options =>
            options.UseNpgsql(
                configuration.GetConnectionString("DefaultConnection"),
                npgsql => npgsql.UseNetTopologySuite()));
        return services;
    }

    public static IServiceCollection ConfigurarRepositorios(this IServiceCollection services)
    {
        // EJEMPLO
        //services.AddScoped<IFiloRepository, FiloRepository>();
        

        
        return services;
    }

    public static IServiceCollection ConfigurarServicios(this IServiceCollection services)
    {
        // EJEMPLO
        //services.AddScoped<CreateFiloUseCase>();
       

        return services;
    }

    public static IServiceCollection ConfigurarUnitOfWork(this IServiceCollection services)
    {
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}

