using QuanLyCuaHang.DataAccess;
using QuanLyCuaHang.DataAccess.Entities;

namespace QuanLyCuaHang.Business.Implements;

public sealed class SalesService(IProductDAO products, ICustomerDAO customers, IInvoiceDAO invoices,
    IInvoiceDetailDAO details, IDataBaseDAO database) : ISalesService
{
    public Task<IReadOnlyList<Product>> GetAvailableProductsAsync(string? keyword) =>
        products.GetAvailableAsync(keyword?.Trim());

    public Task<Customer?> FindCustomerAsync(string phone) => customers.GetByPhoneAsync(phone.Trim());

    public async Task<int> CreateInvoiceAsync(string customerId, IReadOnlyList<CartLine> lines, string? note)
    {
        if (string.IsNullOrWhiteSpace(customerId))
            throw new InvalidOperationException("Vui lòng chọn khách hàng.");
        if (lines.Count == 0)
            throw new InvalidOperationException("Giỏ hàng đang trống.");
        if (lines.Any(l => l.Quantity <= 0))
            throw new InvalidOperationException("Số lượng mỗi sản phẩm phải lớn hơn 0.");

        // Gộp các dòng trùng sản phẩm để kiểm tra tồn kho chính xác.
        // Sắp theo mã để mọi máy khóa sản phẩm theo cùng thứ tự, tránh deadlock.
        var merged = lines.GroupBy(l => (l.ProductId, l.UnitPrice))
            .Select(g => new CartLine(g.Key.ProductId, g.Sum(x => x.Quantity), g.Key.UnitPrice))
            .OrderBy(l => l.ProductId, StringComparer.Ordinal).ToList();
        if (merged.DistinctBy(l => l.ProductId).Count() != merged.Count)
            throw new InvalidOperationException("Giỏ hàng có cùng một sản phẩm với hai mức giá khác nhau.");

        await database.BeginTransactionAsync();
        try
        {
            _ = await customers.GetByIdAsync(customerId)
                ?? throw new InvalidOperationException("Không tìm thấy khách hàng.");

            // 1. Thêm hóa đơn (tổng tiền cập nhật sau).
            var invoice = new Invoice
            {
                CustomerId = customerId,
                CreatedAt = DateTime.Now,
                Note = string.IsNullOrWhiteSpace(note) ? null : note.Trim()
            };
            await invoices.AddAsync(invoice);

            decimal total = 0;
            foreach (var line in merged)
            {
                var product = await products.GetForUpdateAsync(line.ProductId)
                    ?? throw new InvalidOperationException($"Không tìm thấy sản phẩm {line.ProductId}.");
                if (!product.IsActive)
                    throw new InvalidOperationException($"\"{product.Name}\" đã ngừng kinh doanh.");
                if (product.Price != line.UnitPrice)
                    throw new InvalidOperationException(
                        $"Giá \"{product.Name}\" vừa đổi từ {line.UnitPrice:N0} ₫ thành {product.Price:N0} ₫. "
                        + "Hãy kiểm tra lại giỏ hàng rồi thanh toán.");
                if (product.Quantity < line.Quantity)
                    throw new InvalidOperationException(
                        $"\"{product.Name}\" chỉ còn {product.Quantity} sản phẩm, không đủ {line.Quantity}.");

                // 2. Thêm chi tiết hóa đơn, chốt giá tại thời điểm bán.
                await details.AddAsync(new InvoiceDetail
                {
                    InvoiceId = invoice.InvoiceId,
                    ProductId = product.ProductId,
                    Quantity = line.Quantity,
                    UnitPrice = product.Price
                });

                // 3. Trừ tồn kho.
                product.Quantity -= line.Quantity;
                await products.UpdateAsync(product);

                total += line.Quantity * product.Price;
            }

            await invoices.UpdateTotalAsync(invoice.InvoiceId, total);
            await database.CommitTransactionAsync();
            return invoice.InvoiceId;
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
