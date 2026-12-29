using QuanLyCuaHang.DataAccess.Entities;

namespace QuanLyCuaHang.Business;

public interface IImportService
{
    /// <summary>Sản phẩm đang kinh doanh, kể cả đã hết hàng.</summary>
    Task<IReadOnlyList<Product>> GetProductsAsync(string? keyword);
    Task<IReadOnlyList<ImportReceipt>> GetRecentReceiptsAsync();

    /// <summary>
    /// Nhập hàng trong một giao tác: thêm Phiếu nhập, thêm Chi tiết, cộng tồn kho.
    /// Lỗi ở bất kỳ bước nào sẽ hoàn tác toàn bộ. Trả về mã phiếu nhập.
    /// </summary>
    Task<int> CreateReceiptAsync(string supplier, IReadOnlyList<ImportLine> lines, string? note);
}

public sealed record ImportLine(string ProductId, int Quantity, decimal UnitCost);
