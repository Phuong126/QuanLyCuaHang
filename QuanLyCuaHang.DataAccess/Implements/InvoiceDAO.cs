using Microsoft.EntityFrameworkCore;
using QuanLyCuaHang.DataAccess.Entities;
using QuanLyCuaHang.DataAccess.Utilities;

namespace QuanLyCuaHang.DataAccess.Implements;

public sealed class InvoiceDAO(StoreDbContext context) : IInvoiceDAO
{
    public async Task AddAsync(Invoice entity)
    {
        EntityValidator.ThrowIfInvalid(entity.IsInValid());
        entity.Customer = null;
        await context.Invoices.AddAsync(entity);
        await context.SaveChangesAsync();
    }

    public async Task UpdateTotalAsync(int invoiceId, decimal total)
    {
        var existing = await context.Invoices.FirstOrDefaultAsync(x => x.InvoiceId == invoiceId)
            ?? throw new InvalidOperationException($"Không tìm thấy hóa đơn {invoiceId}.");
        existing.TotalAmount = total;
        await context.SaveChangesAsync();
    }

    public async Task<IReadOnlyList<Invoice>> GetByDateAsync(DateTime from, DateTime to)
    {
        var start = from.Date;
        var end = to.Date.AddDays(1);
        return await context.Invoices.AsNoTracking().Include(x => x.Customer)
            .Where(x => x.CreatedAt >= start && x.CreatedAt < end)
            .OrderByDescending(x => x.CreatedAt).ToListAsync();
    }

    public Task<Invoice?> GetWithDetailsAsync(int invoiceId) =>
        context.Invoices.AsNoTracking()
            .Include(x => x.Customer)
            .Include(x => x.Details).ThenInclude(d => d.Product)
            .FirstOrDefaultAsync(x => x.InvoiceId == invoiceId);
}
