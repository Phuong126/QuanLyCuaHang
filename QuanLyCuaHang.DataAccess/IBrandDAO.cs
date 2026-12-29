using QuanLyCuaHang.DataAccess.Entities;

namespace QuanLyCuaHang.DataAccess;

public interface IBrandDAO
{
    Task<IReadOnlyList<Brand>> GetAllAsync();
    Task<Brand?> GetByIdAsync(string id);
    Task<bool> NameExistsAsync(string name, string? exceptId = null);
    Task<bool> HasProductsAsync(string brandId);
    Task<string> GetNextIdAsync();
    Task AddAsync(Brand entity);
    Task UpdateAsync(Brand entity);
    Task DeleteAsync(string id);
}
