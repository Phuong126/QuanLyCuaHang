using Microsoft.Extensions.DependencyInjection;
using QuanLyCuaHang.Business;
using QuanLyCuaHang.DataAccess.Entities;

namespace QuanLyCuaHang.View;

/// <summary>Bán hàng - lập hóa đơn (Thành viên 2). Thanh toán chạy trong một giao tác.</summary>
public partial class frmBanHang : Form
{
    /// <summary>Một dòng trong giỏ hàng.</summary>
    private sealed class CartItem
    {
        public string ProductId { get; init; } = "";
        public string Name { get; init; } = "";
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal LineTotal => UnitPrice * Quantity;
    }

    private readonly ISalesService salesService = null!;
    private readonly IFormDialogs dialogs = null!;
    private readonly List<CartItem> cart = [];
    private IReadOnlyList<Product> products = [];
    private Customer? customer;

    public frmBanHang() => InitializeComponent();

    [ActivatorUtilitiesConstructor]
    public frmBanHang(ISalesService salesService, IFormDialogs dialogs) : this()
    {
        this.salesService = salesService;
        this.dialogs = dialogs;
    }

    private async void frmBanHang_Load(object? sender, EventArgs e)
    {
        RefreshCart();
        await FormActions.RunAsync(this, LoadProductsAsync);
    }

    // ---------------- Khách hàng ----------------

    private async void btnTimKhach_Click(object? sender, EventArgs e) =>
        await FormActions.RunAsync(this, FindCustomerAsync);

    private void txtSoDienThoai_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter) return;
        e.SuppressKeyPress = true;
        btnTimKhach.PerformClick();
    }

    /// <summary>Đổi số điện thoại thì bỏ khách đã chọn, tránh lập hóa đơn nhầm người.</summary>
    private void txtSoDienThoai_TextChanged(object? sender, EventArgs e)
    {
        if (customer is null || customer.Phone == txtSoDienThoai.Text.Trim()) return;
        customer = null;
        lblKhachHang.Text = "Bấm \"Tìm\" để chọn khách hàng.";
        lblKhachHang.ForeColor = Color.Firebrick;
    }

    private async Task FindCustomerAsync()
    {
        var phone = txtSoDienThoai.Text.Trim();
        customer = phone.Length == 0 ? null : await salesService.FindCustomerAsync(phone);
        lblKhachHang.Text = customer is null
            ? (phone.Length == 0 ? "Chưa chọn khách hàng." : "Không tìm thấy - bấm \"Thêm khách mới\".")
            : $"{customer.CustomerId} - {customer.FullName}";
        lblKhachHang.ForeColor = customer is null ? Color.Firebrick : Color.DarkGreen;
    }

    private void btnThemKhach_Click(object? sender, EventArgs e)
    {
        var saved = dialogs.Show<frmKhachHang, Customer?>(form =>
        {
            form.PrepareNew(txtSoDienThoai.Text.Trim());
            form.ShowDialog(this);
            return form.SavedCustomer;
        });
        if (saved is null) return;
        customer = saved;
        txtSoDienThoai.Text = saved.Phone;
        lblKhachHang.Text = $"{saved.CustomerId} - {saved.FullName}";
        lblKhachHang.ForeColor = Color.DarkGreen;
    }

    // ---------------- Sản phẩm ----------------

    private async Task LoadProductsAsync()
    {
        products = await salesService.GetAvailableProductsAsync(txtTimSanPham.Text);
        FormActions.Bind(dgvSanPham, products.Select(p => new
            {
                p.ProductId,
                p.Name,
                BrandName = p.Brand?.Name,
                p.Price,
                p.Quantity
            }),
            new GridColumn("ProductId", "Mã SP", Weight: 55),
            new GridColumn("Name", "Tên sản phẩm", Weight: 170),
            new GridColumn("BrandName", "Hãng", Weight: 60),
            new GridColumn("Price", "Giá bán", "N0", 75),
            new GridColumn("Quantity", "Tồn", "N0", 40));
    }

    private async void btnTimSanPham_Click(object? sender, EventArgs e) =>
        await FormActions.RunAsync(this, LoadProductsAsync);

    private void txtTimSanPham_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter) return;
        e.SuppressKeyPress = true;
        btnTimSanPham.PerformClick();
    }

    private void dgvSanPham_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0) AddSelectedToCart();
    }

    private void btnThemVaoGio_Click(object? sender, EventArgs e) => AddSelectedToCart();

    private void AddSelectedToCart()
    {
        var id = FormActions.SelectedValue<string>(dgvSanPham, "ProductId");
        var product = products.FirstOrDefault(p => p.ProductId == id);
        if (product is null)
        {
            MessageBox.Show(this, "Hãy chọn một sản phẩm.", Text);
            return;
        }

        int quantity = (int)nudSoLuong.Value;
        var line = cart.FirstOrDefault(x => x.ProductId == product.ProductId);
        int inCart = line?.Quantity ?? 0;
        if (inCart + quantity > product.Quantity)
        {
            MessageBox.Show(this, $"\"{product.Name}\" chỉ còn {product.Quantity} sản phẩm (giỏ đã có {inCart}).",
                Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (line is null)
            cart.Add(new CartItem
            {
                ProductId = product.ProductId, Name = product.Name,
                UnitPrice = product.Price, Quantity = quantity
            });
        else
            line.Quantity += quantity;

        nudSoLuong.Value = 1;
        RefreshCart();
    }

    // ---------------- Giỏ hàng ----------------

    private void RefreshCart()
    {
        FormActions.Bind(dgvGioHang, cart,
            new GridColumn(nameof(CartItem.ProductId), "Mã SP", Weight: 55),
            new GridColumn(nameof(CartItem.Name), "Tên sản phẩm", Weight: 160),
            new GridColumn(nameof(CartItem.Quantity), "SL", "N0", 35),
            new GridColumn(nameof(CartItem.UnitPrice), "Đơn giá", "N0", 75),
            new GridColumn(nameof(CartItem.LineTotal), "Thành tiền", "N0", 85));
        lblTongTien.Text = FormActions.Money(cart.Sum(x => x.LineTotal));
        btnThanhToan.Enabled = cart.Count > 0;
    }

    private void btnXoaDong_Click(object? sender, EventArgs e)
    {
        var id = FormActions.SelectedValue<string>(dgvGioHang, nameof(CartItem.ProductId));
        if (id is null) return;
        cart.RemoveAll(x => x.ProductId == id);
        RefreshCart();
    }

    private void btnXoaGio_Click(object? sender, EventArgs e)
    {
        if (cart.Count == 0 || !FormActions.Confirm(this, "Xóa toàn bộ giỏ hàng?")) return;
        cart.Clear();
        RefreshCart();
    }

    /// <summary>Cập nhật giá trong giỏ theo giá hiện tại.</summary>
    private async Task RefreshCartPricesAsync()
    {
        var current = (await salesService.GetAvailableProductsAsync(null)).ToDictionary(p => p.ProductId);
        foreach (var line in cart)
            if (current.TryGetValue(line.ProductId, out var product))
                line.UnitPrice = product.Price;
        RefreshCart();
    }

    // ---------------- Thanh toán (transaction) ----------------

    private async void btnThanhToan_Click(object? sender, EventArgs e)
    {
        if (customer is null)
        {
            MessageBox.Show(this, "Vui lòng tìm hoặc thêm khách hàng trước khi thanh toán.", Text,
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtSoDienThoai.Focus();
            return;
        }
        if (!FormActions.Confirm(this,
                $"Lập hóa đơn cho {customer.FullName}, tổng {FormActions.Money(cart.Sum(x => x.LineTotal))}?"))
            return;

        await FormActions.RunAsync(this, async () =>
        {
            var lines = cart.Select(x => new CartLine(x.ProductId, x.Quantity, x.UnitPrice)).ToList();
            int invoiceId = await salesService.CreateInvoiceAsync(customer.CustomerId, lines, txtGhiChu.Text);
            FormActions.Info(this, $"Đã lập hóa đơn số {invoiceId}.");
            cart.Clear();
            txtGhiChu.Clear();
            RefreshCart();
        });
        if (IsDisposed) return;
        // Luôn nạp lại: sau khi bán thành công, hoặc khi thất bại do tồn kho hay giá đã thay đổi.
        await FormActions.RunAsync(this, async () =>
        {
            await LoadProductsAsync();
            if (cart.Count > 0)
                await RefreshCartPricesAsync();
        });
    }

    private void frm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (!Enabled && e.CloseReason == CloseReason.UserClosing)
            e.Cancel = true;
    }
}
