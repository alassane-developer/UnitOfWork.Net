using Microsoft.Data.SqlClient;

namespace UnitOfWork.Net.Tests;

internal sealed class AccountWriteRepository(IUnitOfWorkDbContext dbContext)
{
    public async Task DebitAsync(TransferEntity entity, CancellationToken cancellationToken)
    {
        var cmdText = "UPDATE Accounts SET Balance = Balance - @Amount WHERE AccountId = @AccountId";
        var cmd = new SqlCommand
        {
            CommandText = cmdText,
            Connection = dbContext.Connection as SqlConnection,
            Transaction = dbContext.Transaction as SqlTransaction
        };
        cmd.Parameters.AddWithValue("@Amount", entity.Amount);
        cmd.Parameters.AddWithValue("@AccountId", entity.AccountId);
        await cmd.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task CreditAsync(TransferEntity entity, CancellationToken cancellationToken)
    {
        var cmdText = "UPDATE Accounts SET Balance = Balance + @Amount WHERE AccountId = @AccountId";
        var cmd = new SqlCommand
        {
            CommandText = cmdText,
            Connection = dbContext.Connection as SqlConnection,
            Transaction = dbContext.Transaction as SqlTransaction,
        };
        cmd.Parameters.AddWithValue("@Amount", entity.Amount);
        cmd.Parameters.AddWithValue("@AccountId", entity.AccountId);
        await cmd.ExecuteNonQueryAsync(cancellationToken);
    }
}
