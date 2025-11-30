using System.Data;

namespace UnitOfWork.Net;

internal sealed class UnitOfWorkDbContext(IDbConnection connection) : IUnitOfWorkDbContextInternal
{
    public IDbConnection Connection { get; set; } = connection;
    public IDbTransaction? Transaction { get; set; }

    public async Task BeginTransactionAsync()
    {
        Transaction = Connection.BeginTransaction();
        await Task.CompletedTask;
    }
    public Task CommitTransactionAsync()
    {
        Transaction?.Commit();
        return Task.CompletedTask;
    }

    public Task RollbackTransactionAsync()
    {
        Transaction?.Rollback();
        return Task.CompletedTask;
    }
}
