using QuanLyCuaHang.DataAccess.Entities;

namespace QuanLyCuaHang.Business;

public interface IProductService
{
    Task<IReadOnlyList<Product>> SearchAsync(string? keyword, string? brandId, ProductType? type);
    Task<IReadOnlyList<Brand>> GetBrandsAsync();
    Task<string> GetNextIdAsync();
    Task AddAsync(Product product);
    Task UpdateAsync(Product product);

    /// <summary>Xóa sản phẩm. Trả về false nếu sản phẩm đã bán hoặc đã nhập hàng nên chỉ chuyển sang ngừng kinh doanh.</summary>
    Task<bool> DeleteAsync(string productId);
}
