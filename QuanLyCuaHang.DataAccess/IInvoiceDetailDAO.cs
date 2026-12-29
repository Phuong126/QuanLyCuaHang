using QuanLyCuaHang.DataAccess.Entities;

namespace QuanLyCuaHang.DataAccess;

public interface IInvoiceDetailDAO
{
    Task AddAsync(InvoiceDetail entity);
}
