using Microsoft.Extensions.DependencyInjection;

namespace UnitOfWork.Net.Tests;

internal sealed class AccountService(IUnitOfWork unitOfWork, AccountReadRepository accountRead)
{
    public async Task TransferAsync(TransferRequest request, CancellationToken cancellationToken = default)
    {
        var src = new TransferEntity(request.FromAccountId, request.Amount);
        var dst = new TransferEntity(request.ToAccountId, request.Amount);

        await unitOfWork.Execute(async (serviceProvider, token) =>
        {
            var accountRepository = serviceProvider.GetRequiredService<AccountWriteRepository>();
            await accountRepository.DebitAsync(src, token);
            await accountRepository.CreditAsync(dst, token);
        }, cancellationToken);
    }

    public async Task<decimal> GetBalanceAsync(int accountId)
    {
        return await accountRead.GetBalanceAsync(accountId);
    }
}

internal sealed record TransferRequest(int FromAccountId, int ToAccountId, decimal Amount);
internal sealed record TransferEntity(int AccountId, decimal Amount);