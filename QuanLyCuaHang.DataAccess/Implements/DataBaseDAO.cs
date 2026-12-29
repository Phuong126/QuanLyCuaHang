using System.Data;
using Microsoft.EntityFrameworkCore;

namespace QuanLyCuaHang.DataAccess.Implements;

public sealed class DataBaseDAO(StoreDbContext context) : IDataBaseDAO
{
    // Serializable: hai máy bán cùng lúc không thể cùng trừ một lượng tồn kho.
    public async Task BeginTransactionAsync() =>
        await context.Database.BeginTransactionAsync(IsolationLevel.Serializable);

    public Task CommitTransactionAsync() => context.Database.CommitTransactionAsync();

    public async Task RollbackTransactionAsync()
    {
        try
        {
            await context.Database.RollbackTransactionAsync();
        }
        finally
        {
            context.ChangeTracker.Clear();
        }
    }
}
