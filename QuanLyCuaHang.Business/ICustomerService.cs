using QuanLyCuaHang.DataAccess.Entities;

namespace QuanLyCuaHang.Business;

public interface ICustomerService
{
    Task<IReadOnlyList<Customer>> SearchAsync(string? keyword);
    Task<Customer?> GetByPhoneAsync(string phone);

    /// <summary>Thêm khách hàng, tự cấp mã KHxxxx. Trả về khách hàng đã lưu.</summary>
    Task<Customer> AddAsync(Customer customer);
    Task UpdateAsync(Customer customer);
    Task DeleteAsync(string customerId);
}
