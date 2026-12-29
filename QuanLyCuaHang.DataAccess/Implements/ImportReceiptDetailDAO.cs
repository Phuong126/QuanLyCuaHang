using QuanLyCuaHang.DataAccess.Entities;
using QuanLyCuaHang.DataAccess.Utilities;

namespace QuanLyCuaHang.DataAccess.Implements;

public sealed class ImportReceiptDetailDAO(StoreDbContext context) : IImportReceiptDetailDAO
{
    public async Task AddAsync(ImportReceiptDetail entity)
    {
        EntityValidator.ThrowIfInvalid(entity.IsInValid());
        await context.ImportReceiptDetails.AddAsync(entity);
        await context.SaveChangesAsync();
    }
}
