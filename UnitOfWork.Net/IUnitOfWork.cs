using Microsoft.Extensions.DependencyInjection;

namespace UnitOfWork.Net;

public interface IUnitOfWork
{
    // TODO: add overloads with return values
    // TODO: add overloads with cancellation tokens
    Task Execute(Func<IServiceProvider, CancellationToken, Task> func, CancellationToken cancellationToken);
}

internal sealed class UnitOfWork(IServiceScopeFactory serviceScopeFactory) : IUnitOfWork
{
    public async Task Execute(Func<IServiceProvider, CancellationToken, Task> func, CancellationToken cancellationToken)
    {
        await using var scope = serviceScopeFactory.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<IUnitOfWorkDbContextInternal>();
        try
        {
            await dbContext.BeginTransactionAsync();
            await func(scope.ServiceProvider, cancellationToken);
            await dbContext.CommitTransactionAsync();
        }
        catch (Exception)
        {
            await dbContext.RollbackTransactionAsync();
            throw;
        }
    }
}
