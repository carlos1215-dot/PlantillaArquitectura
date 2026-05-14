using PlantillaArquitectura.Backend.Application.Common;

namespace PlantillaArquitectura.Backend.Infrastructure.DataBase;

public class UnitOfWork(DataContext dataContext) : IUnitOfWork
{
    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await dataContext.SaveChangesAsync(cancellationToken);
    }
}

