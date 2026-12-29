using QuanLyCuaHang.DataAccess.Entities;
using QuanLyCuaHang.DataAccess.Utilities;

namespace QuanLyCuaHang.DataAccess.Implements;

public sealed class InvoiceDetailDAO(StoreDbContext context) : IInvoiceDetailDAO
{
    public async Task AddAsync(InvoiceDetail entity)
    {
        EntityValidator.ThrowIfInvalid(entity.IsInValid());
        entity.Invoice = null;
        entity.Product = null;
        await context.InvoiceDetails.AddAsync(entity);
        await context.SaveChangesAsync();
    }
}
