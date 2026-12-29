using Microsoft.EntityFrameworkCore;
using QuanLyCuaHang.DataAccess.Entities;
using QuanLyCuaHang.DataAccess.Utilities;

namespace QuanLyCuaHang.DataAccess.Implements;

public sealed class BrandDAO(StoreDbContext context) : IBrandDAO
{
    public async Task<IReadOnlyList<Brand>> GetAllAsync() =>
        await context.Brands.AsNoTracking().OrderBy(x => x.Name).ToListAsync();

    public Task<Brand?> GetByIdAsync(string id) =>
        context.Brands.AsNoTracking().FirstOrDefaultAsync(x => x.BrandId == id);

    public Task<bool> NameExistsAsync(string name, string? exceptId = null) =>
        context.Brands.AnyAsync(x => x.Name == name && x.BrandId != exceptId);

    public Task<bool> HasProductsAsync(string brandId) =>
        context.Products.AnyAsync(x => x.BrandId == brandId);

    public async Task<string> GetNextIdAsync() =>
        CodeGenerator.Next("HG", 3, await context.Brands.Select(x => x.BrandId).ToListAsync());

    public async Task AddAsync(Brand entity)
    {
        EntityValidator.ThrowIfInvalid(entity.IsInValid());
        await context.Brands.AddAsync(entity);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Brand entity)
    {
        EntityValidator.ThrowIfInvalid(entity.IsInValid());
        var existing = await context.Brands.FirstOrDefaultAsync(x => x.BrandId == entity.BrandId)
            ?? throw new InvalidOperationException($"Không tìm thấy hãng {entity.BrandId}.");
        context.Entry(existing).CurrentValues.SetValues(entity);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(string id)
    {
        var existing = await context.Brands.FirstOrDefaultAsync(x => x.BrandId == id)
            ?? throw new InvalidOperationException($"Không tìm thấy hãng {id}.");
        context.Brands.Remove(existing);
        await context.SaveChangesAsync();
    }
}
