using Domain.Interfaces;
using Persistence.Context;

namespace Persistence.Repositories;

public class UnitOfWork(AppDbContext dbContext) : IUnitOfWork
{
    public async Task CommitAsync(CancellationToken cancellationToken)
    {
            await dbContext.SaveChangesAsync(cancellationToken);
    }
}