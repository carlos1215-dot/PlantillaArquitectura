
using Microsoft.EntityFrameworkCore;

namespace PlantillaArquitectura.Backend.Infrastructure.DataBase;

public class DataContext(DbContextOptions<DataContext> options) : DbContext(options)
{
    // EJEMPLO
    //public DbSet<Filo> Filos => Set<Filo>();
    

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(DataContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}

