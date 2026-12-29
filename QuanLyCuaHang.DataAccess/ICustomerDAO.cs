using QuanLyCuaHang.DataAccess.Entities;

namespace QuanLyCuaHang.DataAccess;

public interface ICustomerDAO
{
    Task<IReadOnlyList<Customer>> SearchAsync(string? keyword);
    Task<Customer?> GetByIdAsync(string id);
    Task<Customer?> GetByPhoneAsync(string phone);
    Task<bool> PhoneExistsAsync(string phone, string? exceptId = null);
    Task<string> GetNextIdAsync();
    Task<bool> HasInvoicesAsync(string customerId);
    Task AddAsync(Customer entity);
    Task UpdateAsync(Customer entity);
    Task DeleteAsync(string id);
}
