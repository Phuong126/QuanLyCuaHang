using QuanLyCuaHang.DataAccess.Entities;

namespace QuanLyCuaHang.DataAccess;

public interface IInvoiceDAO
{
    /// <summary>Thêm hóa đơn; sau khi lưu, entity.InvoiceId có giá trị do SQL Server cấp.</summary>
    Task AddAsync(Invoice entity);
    Task UpdateTotalAsync(int invoiceId, decimal total);
    Task<IReadOnlyList<Invoice>> GetByDateAsync(DateTime from, DateTime to);
    Task<Invoice?> GetWithDetailsAsync(int invoiceId);
}
