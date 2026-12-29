using QuanLyCuaHang.DataAccess.Entities;

namespace QuanLyCuaHang.Business;

public interface IInvoiceService
{
    Task<IReadOnlyList<Invoice>> GetByDateAsync(DateTime from, DateTime to);
    Task<Invoice?> GetDetailAsync(int invoiceId);
}
