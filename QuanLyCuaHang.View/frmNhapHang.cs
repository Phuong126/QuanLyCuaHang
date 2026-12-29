using Microsoft.Extensions.DependencyInjection;
using QuanLyCuaHang.Business;
using QuanLyCuaHang.DataAccess.Entities;

namespace QuanLyCuaHang.View;

/// <summary>Nhập hàng từ nhà cung cấp (Thành viên 1). Lưu phiếu chạy trong một giao tác.</summary>
public partial class frmNhapHang : Form
{
    /// <summary>Một dòng của phiếu đang lập.</summary>
    private sealed class ReceiptItem
    {
        public string ProductId { get; init; } = "";
        public string Name { get; init; } = "";
        public int Quantity { get; set; }
        public decimal UnitCost { get; set; }
        public decimal LineTotal => UnitCost * Quantity;
    }

    private readonly IImportService importService = null!;
    private readonly List<ReceiptItem> items = [];
    private IReadOnlyList<Product> products = [];

    public frmNhapHang() => InitializeComponent();

    [ActivatorUtilitiesConstructor]
    public frmNhapHang(IImportService importService) : this() => this.importService = importService;

    private async void frmNhapHang_Load(object? sender, EventArgs e)
    {
        RefreshItems();
        await FormActions.RunAsync(this, async () =>
        {
            await LoadProductsAsync();
            await LoadReceiptsAsync();
        });
    }

    private async Task LoadProductsAsync()
    {
        products = await importService.GetProductsAsync(txtTimSanPham.Text);
        FormActions.Bind(dgvSanPham, products.Select(p => new
            {
                p.ProductId,
                p.Name,
                BrandName = p.Brand?.Name,
                p.Quantity
            }),
            new GridColumn("ProductId", "Mã SP", Weight: 55),
            new GridColumn("Name", "Tên sản phẩm", Weight: 180),
            new GridColumn("BrandName", "Hãng", Weight: 65),
            new GridColumn("Quantity", "Tồn", "N0", 50));
    }

    private async Task LoadReceiptsAsync()
    {
        var receipts = await importService.GetRecentReceiptsAsync();
        FormActions.Bind(dgvPhieuNhap, receipts.Select(r => new
            {
                r.ReceiptId,
                CreatedAt = r.CreatedAt.ToString("dd/MM/yyyy HH:mm"),
                r.Supplier,
                Quantity = r.Details.Sum(d => d.Quantity),
                r.TotalAmount
            }),
            new GridColumn("ReceiptId", "Số", Weight: 35),
            new GridColumn("CreatedAt", "Ngày nhập", Weight: 95),
            new GridColumn("Supplier", "Nhà cung cấp", Weight: 110),
            new GridColumn("Quantity", "SL", "N0", 40),
            new GridColumn("TotalAmount", "Tổng tiền", "N0", 90));
    }

    private async void btnTimSanPham_Click(object? sender, EventArgs e) =>
        await FormActions.RunAsync(this, LoadProductsAsync);

    private void txtTimSanPham_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter) return;
        e.SuppressKeyPress = true;
        btnTimSanPham.PerformClick();
    }

    /// <summary>Thêm sản phẩm đang chọn; đã có trong phiếu thì cộng số lượng và dùng giá nhập mới.</summary>
    private void btnThemVaoPhieu_Click(object? sender, EventArgs e)
    {
        var id = FormActions.SelectedValue<string>(dgvSanPham, "ProductId");
        var product = products.FirstOrDefault(p => p.ProductId == id);
        if (product is null || nudGiaNhap.Value == 0)
        {
            MessageBox.Show(this, product is null ? "Hãy chọn một sản phẩm." : "Hãy nhập giá nhập.", Text,
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var item = items.FirstOrDefault(x => x.ProductId == product.ProductId);
        if (item is null)
            items.Add(item = new ReceiptItem { ProductId = product.ProductId, Name = product.Name });
        item.Quantity += (int)nudSoLuong.Value;
        item.UnitCost = nudGiaNhap.Value;

        nudSoLuong.Value = 1;
        nudGiaNhap.Value = 0;
        RefreshItems();
    }

    private void RefreshItems()
    {
        FormActions.Bind(dgvChiTiet, items,
            new GridColumn(nameof(ReceiptItem.ProductId), "Mã SP", Weight: 55),
            new GridColumn(nameof(ReceiptItem.Name), "Tên sản phẩm", Weight: 150),
            new GridColumn(nameof(ReceiptItem.Quantity), "SL", "N0", 45),
            new GridColumn(nameof(ReceiptItem.UnitCost), "Giá nhập", "N0", 75),
            new GridColumn(nameof(ReceiptItem.LineTotal), "Thành tiền", "N0", 90));
        lblTongTien.Text = FormActions.Money(items.Sum(x => x.LineTotal));
        btnLuuPhieu.Enabled = items.Count > 0;
    }

    private void btnXoaDong_Click(object? sender, EventArgs e)
    {
        var id = FormActions.SelectedValue<string>(dgvChiTiet, nameof(ReceiptItem.ProductId));
        if (id is null) return;
        items.RemoveAll(x => x.ProductId == id);
        RefreshItems();
    }

    private async void btnLuuPhieu_Click(object? sender, EventArgs e)
    {
        if (!FormActions.Confirm(this,
                $"Lưu phiếu nhập {items.Count} sản phẩm, tổng {FormActions.Money(items.Sum(x => x.LineTotal))}?"))
            return;

        await FormActions.RunAsync(this, async () =>
        {
            var lines = items.Select(x => new ImportLine(x.ProductId, x.Quantity, x.UnitCost)).ToList();
            int receiptId = await importService.CreateReceiptAsync(txtNhaCungCap.Text, lines, txtGhiChu.Text);
            items.Clear();
            txtNhaCungCap.Clear();
            txtGhiChu.Clear();
            RefreshItems();
            await LoadProductsAsync();
            await LoadReceiptsAsync();
            FormActions.Info(this, $"Đã lưu phiếu nhập số {receiptId}.");
        });
    }

    private void frm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (!Enabled && e.CloseReason == CloseReason.UserClosing)
            e.Cancel = true;
    }
}
