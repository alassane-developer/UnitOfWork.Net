using Microsoft.Data.SqlClient;

namespace UnitOfWork.Net.Tests;

internal sealed class AccountReadRepository(IUnitOfWorkDbContext dbContext)
{
    public async Task<decimal> GetBalanceAsync(int accountId)
    {
        var cmdText = "SELECT Balance FROM Accounts WHERE AccountId = @AccountId";
        var cmd = new SqlCommand
        {
            CommandText = cmdText,
            Connection = dbContext.Connection as SqlConnection,
        };
        cmd.Parameters.AddWithValue("@AccountId", accountId);
        var result = await cmd.ExecuteScalarAsync();
        return (decimal)result!;
    }
}