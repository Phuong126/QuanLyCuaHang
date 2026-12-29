using QuanLyCuaHang.DataAccess.Entities;

namespace QuanLyCuaHang.DataAccess;

public interface IProductDAO
{
    Task<IReadOnlyList<Product>> SearchAsync(string? keyword, string? brandId, ProductType? type);
    Task<IReadOnlyList<Product>> GetAvailableAsync(string? keyword);
    Task<Product?> GetByIdAsync(string id);

    /// <summary>Đọc và khóa sản phẩm đến hết giao tác, máy khác phải chờ. Chỉ gọi trong giao tác.</summary>
    Task<Product?> GetForUpdateAsync(string id);
    Task<string> GetNextIdAsync();
    Task<bool> IsSoldAsync(string productId);
    Task<bool> HasImportsAsync(string productId);
    Task AddAsync(Product entity);
    Task UpdateAsync(Product entity);
    Task DeleteAsync(string id);
}
