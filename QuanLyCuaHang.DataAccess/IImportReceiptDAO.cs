using QuanLyCuaHang.DataAccess.Entities;

namespace QuanLyCuaHang.DataAccess;

public interface IImportReceiptDAO
{
    /// <summary>Thêm phiếu nhập; sau khi lưu, entity.ReceiptId có giá trị do SQL Server cấp.</summary>
    Task AddAsync(ImportReceipt entity);
    Task UpdateTotalAsync(int receiptId, decimal total);

    /// <summary>Các phiếu nhập mới nhất, kèm chi tiết.</summary>
    Task<IReadOnlyList<ImportReceipt>> GetRecentAsync(int count);
}
