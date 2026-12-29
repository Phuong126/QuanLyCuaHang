using QuanLyCuaHang.DataAccess;
using QuanLyCuaHang.DataAccess.Entities;

namespace QuanLyCuaHang.Business.Implements;

public sealed class InvoiceService(IInvoiceDAO invoices) : IInvoiceService
{
    public Task<IReadOnlyList<Invoice>> GetByDateAsync(DateTime from, DateTime to)
    {
        if (from.Date > to.Date)
            throw new InvalidOperationException("Ngày bắt đầu phải nhỏ hơn hoặc bằng ngày kết thúc.");
        return invoices.GetByDateAsync(from, to);
    }

    public Task<Invoice?> GetDetailAsync(int invoiceId) => invoices.GetWithDetailsAsync(invoiceId);
}
