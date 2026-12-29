using QuanLyCuaHang.DataAccess.Entities;

namespace QuanLyCuaHang.Business;

public interface ISalesService
{
    Task<IReadOnlyList<Product>> GetAvailableProductsAsync(string? keyword);
    Task<Customer?> FindCustomerAsync(string phone);

    /// <summary>
    /// Lập hóa đơn trong một giao tác: thêm Hóa đơn, thêm Chi tiết, trừ tồn kho.
    /// Lỗi ở bất kỳ bước nào sẽ hoàn tác toàn bộ. Trả về mã hóa đơn.
    /// </summary>
    Task<int> CreateInvoiceAsync(string customerId, IReadOnlyList<CartLine> lines, string? note);
}

/// <summary>Một dòng giỏ hàng. UnitPrice là giá khách đã xem, phải khớp giá hiện tại khi lập hóa đơn.</summary>
public sealed record CartLine(string ProductId, int Quantity, decimal UnitPrice);
