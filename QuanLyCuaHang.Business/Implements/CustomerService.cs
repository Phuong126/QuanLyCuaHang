using QuanLyCuaHang.DataAccess;
using QuanLyCuaHang.DataAccess.Entities;
using QuanLyCuaHang.DataAccess.Utilities;

namespace QuanLyCuaHang.Business.Implements;

public sealed class CustomerService(ICustomerDAO customers) : ICustomerService
{
    public Task<IReadOnlyList<Customer>> SearchAsync(string? keyword) => customers.SearchAsync(keyword?.Trim());

    public Task<Customer?> GetByPhoneAsync(string phone) => customers.GetByPhoneAsync(phone.Trim());

    public async Task<Customer> AddAsync(Customer customer)
    {
        Normalize(customer);
        customer.CustomerId = await customers.GetNextIdAsync();
        EntityValidator.ThrowIfInvalid(customer.IsInValid());
        if (await customers.PhoneExistsAsync(customer.Phone))
            throw new InvalidOperationException($"Số điện thoại {customer.Phone} đã được đăng ký.");
        await customers.AddAsync(customer);
        return customer;
    }

    public async Task UpdateAsync(Customer customer)
    {
        Normalize(customer);
        EntityValidator.ThrowIfInvalid(customer.IsInValid());
        if (await customers.PhoneExistsAsync(customer.Phone, customer.CustomerId))
            throw new InvalidOperationException($"Số điện thoại {customer.Phone} đã được đăng ký.");
        await customers.UpdateAsync(customer);
    }

    public async Task DeleteAsync(string customerId)
    {
        if (await customers.HasInvoicesAsync(customerId))
            throw new InvalidOperationException("Không thể xóa khách hàng đã có hóa đơn.");
        await customers.DeleteAsync(customerId);
    }

    private static void Normalize(Customer customer)
    {
        customer.FullName = customer.FullName.Trim();
        customer.Phone = customer.Phone.Trim();
        customer.Email = string.IsNullOrWhiteSpace(customer.Email) ? null : customer.Email.Trim();
        customer.Address = string.IsNullOrWhiteSpace(customer.Address) ? null : customer.Address.Trim();
    }
}
