using Microsoft.EntityFrameworkCore;
using QuanLyCuaHang.DataAccess.Entities;
using QuanLyCuaHang.DataAccess.Utilities;

namespace QuanLyCuaHang.DataAccess.Implements;

public sealed class ImportReceiptDAO(StoreDbContext context) : IImportReceiptDAO
{
    public async Task AddAsync(ImportReceipt entity)
    {
        EntityValidator.ThrowIfInvalid(entity.IsInValid());
        await context.ImportReceipts.AddAsync(entity);
        await context.SaveChangesAsync();
    }

    public async Task UpdateTotalAsync(int receiptId, decimal total)
    {
        var existing = await context.ImportReceipts.FirstOrDefaultAsync(x => x.ReceiptId == receiptId)
            ?? throw new InvalidOperationException($"Không tìm thấy phiếu nhập {receiptId}.");
        existing.TotalAmount = total;
        await context.SaveChangesAsync();
    }

    public async Task<IReadOnlyList<ImportReceipt>> GetRecentAsync(int count) =>
        await context.ImportReceipts.AsNoTracking().Include(x => x.Details)
            .OrderByDescending(x => x.ReceiptId).Take(count).ToListAsync();
}
