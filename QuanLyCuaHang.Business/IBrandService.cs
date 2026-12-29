using QuanLyCuaHang.DataAccess.Entities;

namespace QuanLyCuaHang.Business;

public interface IBrandService
{
    Task<IReadOnlyList<Brand>> GetAllAsync();
    Task<string> GetNextIdAsync();
    Task AddAsync(Brand brand);
    Task UpdateAsync(Brand brand);
    Task DeleteAsync(string brandId);
}
