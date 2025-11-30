using Microsoft.Extensions.DependencyInjection;
using System.Data;

namespace UnitOfWork.Net.Tests;

public class UnitTest1
{
    [Fact]
    public async Task Test1Async()
    {
        var sp = new ServiceCollection().AddUnitOfWork()
        .AddScoped<IDbConnection, DbConnection>().BuildServiceProvider();

        var uow = sp.GetRequiredService<IUnitOfWork>();
        await uow.Execute(async (serviceProvider, cancellationToken) =>
        {
            var dbContext = serviceProvider.GetRequiredService<IUnitOfWorkDbContext>();
            Assert.NotNull(dbContext.Connection);
            Assert.NotNull(dbContext.Transaction);
            await Task.CompletedTask;
        }, CancellationToken.None);
    }
}

class DbConnection : IDbConnection
{
    public string ConnectionString { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

    public int ConnectionTimeout => throw new NotImplementedException();

    public string Database => throw new NotImplementedException();

    public ConnectionState State => throw new NotImplementedException();

    public IDbTransaction BeginTransaction()
    {
        throw new NotImplementedException();
    }

    public IDbTransaction BeginTransaction(IsolationLevel il)
    {
        throw new NotImplementedException();
    }

    public void ChangeDatabase(string databaseName)
    {
        throw new NotImplementedException();
    }

    public void Close()
    {
        throw new NotImplementedException();
    }

    public IDbCommand CreateCommand()
    {
        throw new NotImplementedException();
    }

    public void Dispose()
    {
        throw new NotImplementedException();
    }

    public void Open()
    {
        throw new NotImplementedException();
    }
}