using QuanLyCuaHang.DataAccess;
using QuanLyCuaHang.DataAccess.Entities;
using QuanLyCuaHang.DataAccess.Utilities;

namespace QuanLyCuaHang.Business.Implements;

public sealed class BrandService(IBrandDAO brands) : IBrandService
{
    public Task<IReadOnlyList<Brand>> GetAllAsync() => brands.GetAllAsync();

    public Task<string> GetNextIdAsync() => brands.GetNextIdAsync();

    public async Task AddAsync(Brand brand)
    {
        Normalize(brand);
        EntityValidator.ThrowIfInvalid(brand.IsInValid());
        if (await brands.GetByIdAsync(brand.BrandId) is not null)
            throw new InvalidOperationException($"Mã hãng {brand.BrandId} đã tồn tại.");
        if (await brands.NameExistsAsync(brand.Name))
            throw new InvalidOperationException($"Hãng \"{brand.Name}\" đã tồn tại.");
        await brands.AddAsync(brand);
    }

    public async Task UpdateAsync(Brand brand)
    {
        Normalize(brand);
        EntityValidator.ThrowIfInvalid(brand.IsInValid());
        if (await brands.NameExistsAsync(brand.Name, brand.BrandId))
            throw new InvalidOperationException($"Hãng \"{brand.Name}\" đã tồn tại.");
        await brands.UpdateAsync(brand);
    }

    public async Task DeleteAsync(string brandId)
    {
        if (await brands.HasProductsAsync(brandId))
            throw new InvalidOperationException("Không thể xóa hãng đang có sản phẩm.");
        await brands.DeleteAsync(brandId);
    }

    private static void Normalize(Brand brand)
    {
        brand.Name = brand.Name.Trim();
        brand.Country = string.IsNullOrWhiteSpace(brand.Country) ? null : brand.Country.Trim();
    }
}
