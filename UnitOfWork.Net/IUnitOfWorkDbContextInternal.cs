namespace UnitOfWork.Net;

internal interface IUnitOfWorkDbContextInternal : IUnitOfWorkDbContext
{
    Task BeginTransactionAsync();
    Task CommitTransactionAsync();
    Task RollbackTransactionAsync();
}
