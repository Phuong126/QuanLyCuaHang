using Microsoft.EntityFrameworkCore;
using QuanLyCuaHang.DataAccess.Entities;
using QuanLyCuaHang.DataAccess.Utilities;

namespace QuanLyCuaHang.DataAccess.Implements;

public sealed class CustomerDAO(StoreDbContext context) : ICustomerDAO
{
    public async Task<IReadOnlyList<Customer>> SearchAsync(string? keyword)
    {
        var query = context.Customers.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(keyword))
            query = query.Where(x => x.FullName.Contains(keyword) || x.Phone.Contains(keyword)
                || x.CustomerId.Contains(keyword));
        return await query.OrderBy(x => x.CustomerId).ToListAsync();
    }

    public Task<Customer?> GetByIdAsync(string id) =>
        context.Customers.AsNoTracking().FirstOrDefaultAsync(x => x.CustomerId == id);

    public Task<Customer?> GetByPhoneAsync(string phone) =>
        context.Customers.AsNoTracking().FirstOrDefaultAsync(x => x.Phone == phone);

    public Task<bool> PhoneExistsAsync(string phone, string? exceptId = null) =>
        context.Customers.AnyAsync(x => x.Phone == phone && x.CustomerId != exceptId);

    public async Task<string> GetNextIdAsync() =>
        CodeGenerator.Next("KH", 4, await context.Customers.Select(x => x.CustomerId).ToListAsync());

    public Task<bool> HasInvoicesAsync(string customerId) =>
        context.Invoices.AnyAsync(x => x.CustomerId == customerId);

    public async Task AddAsync(Customer entity)
    {
        EntityValidator.ThrowIfInvalid(entity.IsInValid());
        await context.Customers.AddAsync(entity);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Customer entity)
    {
        EntityValidator.ThrowIfInvalid(entity.IsInValid());
        var existing = await context.Customers.FirstOrDefaultAsync(x => x.CustomerId == entity.CustomerId)
            ?? throw new InvalidOperationException($"Không tìm thấy khách hàng {entity.CustomerId}.");
        context.Entry(existing).CurrentValues.SetValues(entity);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(string id)
    {
        var existing = await context.Customers.FirstOrDefaultAsync(x => x.CustomerId == id)
            ?? throw new InvalidOperationException($"Không tìm thấy khách hàng {id}.");
        context.Customers.Remove(existing);
        await context.SaveChangesAsync();
    }
}
