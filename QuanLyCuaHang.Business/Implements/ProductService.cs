using QuanLyCuaHang.DataAccess;
using QuanLyCuaHang.DataAccess.Entities;
using QuanLyCuaHang.DataAccess.Utilities;

namespace QuanLyCuaHang.Business.Implements;

public sealed class ProductService(IProductDAO products, IBrandDAO brands) : IProductService
{
    public Task<IReadOnlyList<Product>> SearchAsync(string? keyword, string? brandId, ProductType? type) =>
        products.SearchAsync(keyword?.Trim(), brandId, type);

    public Task<IReadOnlyList<Brand>> GetBrandsAsync() => brands.GetAllAsync();

    public Task<string> GetNextIdAsync() => products.GetNextIdAsync();

    public async Task AddAsync(Product product)
    {
        Normalize(product);
        EntityValidator.ThrowIfInvalid(product.IsInValid());
        if (await products.GetByIdAsync(product.ProductId) is not null)
            throw new InvalidOperationException($"Mã sản phẩm {product.ProductId} đã tồn tại.");
        await EnsureBrandExistsAsync(product.BrandId);
        await products.AddAsync(product);
    }

    public async Task UpdateAsync(Product product)
    {
        Normalize(product);
        EntityValidator.ThrowIfInvalid(product.IsInValid());
        await EnsureBrandExistsAsync(product.BrandId);
        await products.UpdateAsync(product);
    }

    public async Task<bool> DeleteAsync(string productId)
    {
        var product = await products.GetByIdAsync(productId)
            ?? throw new InvalidOperationException($"Không tìm thấy sản phẩm {productId}.");

        if (await products.IsSoldAsync(productId) || await products.HasImportsAsync(productId))
        {
            // Giữ lại để không mất lịch sử hóa đơn và phiếu nhập.
            product.IsActive = false;
            product.Brand = null;
            await products.UpdateAsync(product);
            return false;
        }

        await products.DeleteAsync(productId);
        return true;
    }

    private async Task EnsureBrandExistsAsync(string brandId)
    {
        if (await brands.GetByIdAsync(brandId) is null)
            throw new InvalidOperationException("Hãng đã chọn không tồn tại.");
    }

    private static void Normalize(Product product)
    {
        product.Name = product.Name.Trim();
        product.Specs = string.IsNullOrWhiteSpace(product.Specs) ? null : product.Specs.Trim();
        product.Brand = null;
    }
}
