using QuanLyCuaHang.DataAccess;
using QuanLyCuaHang.DataAccess.Entities;
using QuanLyCuaHang.DataAccess.Utilities;

namespace QuanLyCuaHang.Business.Implements;

public sealed class ImportService(IProductDAO products, IImportReceiptDAO receipts,
    IImportReceiptDetailDAO details, IDataBaseDAO database) : IImportService
{
    /// <summary>Sức chứa tối đa của kho cho mỗi sản phẩm.</summary>
    private const int MaxStock = 100_000;
    private const int RecentCount = 50;

    public async Task<IReadOnlyList<Product>> GetProductsAsync(string? keyword) =>
        (await products.SearchAsync(keyword?.Trim(), null, null)).Where(p => p.IsActive).ToList();

    public Task<IReadOnlyList<ImportReceipt>> GetRecentReceiptsAsync() => receipts.GetRecentAsync(RecentCount);

    public async Task<int> CreateReceiptAsync(string supplier, IReadOnlyList<ImportLine> lines, string? note)
    {
        if (lines.Count == 0)
            throw new InvalidOperationException("Phiếu nhập chưa có sản phẩm.");
        if (lines.DistinctBy(l => l.ProductId).Count() != lines.Count)
            throw new InvalidOperationException("Mỗi sản phẩm chỉ được có một dòng trong phiếu nhập.");

        var receipt = new ImportReceipt
        {
            Supplier = supplier.Trim(),
            CreatedAt = DateTime.Now,
            Note = string.IsNullOrWhiteSpace(note) ? null : note.Trim()
        };
        EntityValidator.ThrowIfInvalid(receipt.IsInValid());

        await database.BeginTransactionAsync();
        try
        {
            // 1. Thêm phiếu nhập (tổng tiền cập nhật sau).
            await receipts.AddAsync(receipt);

            decimal total = 0;
            // Khóa sản phẩm theo thứ tự mã, giống lúc bán hàng, để tránh deadlock.
            foreach (var line in lines.OrderBy(l => l.ProductId, StringComparer.Ordinal))
            {
                var product = await products.GetForUpdateAsync(line.ProductId)
                    ?? throw new InvalidOperationException($"Không tìm thấy sản phẩm {line.ProductId}.");
                if (!product.IsActive)
                    throw new InvalidOperationException($"\"{product.Name}\" đã ngừng kinh doanh.");

                // 2. Thêm chi tiết phiếu nhập.
                await details.AddAsync(new ImportReceiptDetail
                {
                    ReceiptId = receipt.ReceiptId,
                    ProductId = product.ProductId,
                    Quantity = line.Quantity,
                    UnitCost = line.UnitCost
                });

                // 3. Cộng tồn kho.
                if (line.Quantity > MaxStock - product.Quantity)
                    throw new InvalidOperationException(
                        $"\"{product.Name}\" đang tồn {product.Quantity:N0}, nhập thêm {line.Quantity:N0} "
                        + $"sẽ vượt mức tối đa {MaxStock:N0}.");
                product.Quantity += line.Quantity;
                await products.UpdateAsync(product);

                total += line.Quantity * line.UnitCost;
            }

            await receipts.UpdateTotalAsync(receipt.ReceiptId, total);
            await database.CommitTransactionAsync();
            return receipt.ReceiptId;
        }
        catch (Exception original)
        {
            try
            {
                await database.RollbackTransactionAsync();
            }
            catch (Exception rollback)
            {
                throw new AggregateException("Giao dịch và thao tác hoàn tác đều gặp lỗi.", original, rollback);
            }
            throw;
        }
    }
}
