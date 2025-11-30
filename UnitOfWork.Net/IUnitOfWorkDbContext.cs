using System.Data;

namespace UnitOfWork.Net;

public interface IUnitOfWorkDbContext
{
    IDbConnection Connection { get; }
    IDbTransaction? Transaction { get; }
}
