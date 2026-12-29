using Microsoft.EntityFrameworkCore;
using QuanLyCuaHang.DataAccess.Entities;
using QuanLyCuaHang.DataAccess.Utilities;

namespace QuanLyCuaHang.DataAccess.Implements;

public sealed class ProductDAO(StoreDbContext context) : IProductDAO
{
    public async Task<IReadOnlyList<Product>> SearchAsync(string? keyword, string? brandId, ProductType? type)
    {
        var query = context.Products.AsNoTracking().Include(x => x.Brand).AsQueryable();
        if (!string.IsNullOrWhiteSpace(keyword))
            query = query.Where(x => x.Name.Contains(keyword) || x.ProductId.Contains(keyword));
        if (!string.IsNullOrWhiteSpace(brandId))
            query = query.Where(x => x.BrandId == brandId);
        if (type is not null)
            query = query.Where(x => x.ProductType == type);
        return await query.OrderBy(x => x.ProductId).ToListAsync();
    }

    public async Task<IReadOnlyList<Product>> GetAvailableAsync(string? keyword)
    {
        var query = context.Products.AsNoTracking().Include(x => x.Brand)
            .Where(x => x.IsActive && x.Quantity > 0);
        if (!string.IsNullOrWhiteSpace(keyword))
            query = query.Where(x => x.Name.Contains(keyword) || x.ProductId.Contains(keyword));
        return await query.OrderBy(x => x.Name).ToListAsync();
    }

    public Task<Product?> GetByIdAsync(string id) =>
        context.Products.AsNoTracking().Include(x => x.Brand).FirstOrDefaultAsync(x => x.ProductId == id);

    public async Task<Product?> GetForUpdateAsync(string id) =>
        (await context.Products
            .FromSql($"SELECT * FROM Products WITH (UPDLOCK, ROWLOCK) WHERE ProductId = {id}")
            .AsNoTracking().ToListAsync()).SingleOrDefault();

    public async Task<string> GetNextIdAsync() =>
        CodeGenerator.Next("SP", 4, await context.Products.Select(x => x.ProductId).ToListAsync());

    public Task<bool> IsSoldAsync(string productId) =>
        context.InvoiceDetails.AnyAsync(x => x.ProductId == productId);

    public async Task AddAsync(Product entity)
    {
        EntityValidator.ThrowIfInvalid(entity.IsInValid());
        entity.Brand = null;
        await context.Products.AddAsync(entity);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Product entity)
    {
        EntityValidator.ThrowIfInvalid(entity.IsInValid());
        var existing = await context.Products.FirstOrDefaultAsync(x => x.ProductId == entity.ProductId)
            ?? throw new InvalidOperationException($"Không tìm thấy sản phẩm {entity.ProductId}.");
        var entry = context.Entry(existing);
        entry.CurrentValues.SetValues(entity);
        // So với phiên bản lúc người dùng mở, không phải phiên bản vừa đọc lại.
        if (entity.RowVersion is not null)
            entry.Property(x => x.RowVersion).OriginalValue = entity.RowVersion;
        try
        {
            await context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException ex)
        {
            throw new InvalidOperationException(
                $"Sản phẩm {entity.ProductId} vừa được thay đổi ở nơi khác (ví dụ vừa bán hàng). "
                + "Hãy bấm \"Làm mới\" rồi sửa lại.", ex);
        }
    }

    public async Task DeleteAsync(string id)
    {
        var existing = await context.Products.FirstOrDefaultAsync(x => x.ProductId == id)
            ?? throw new InvalidOperationException($"Không tìm thấy sản phẩm {id}.");
        context.Products.Remove(existing);
        await context.SaveChangesAsync();
    }

    public Task<bool> HasImportsAsync(string productId) =>
        context.ImportReceiptDetails.AnyAsync(x => x.ProductId == productId);
}
