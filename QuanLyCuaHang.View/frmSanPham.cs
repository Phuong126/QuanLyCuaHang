using Microsoft.Extensions.DependencyInjection;
using QuanLyCuaHang.Business;
using QuanLyCuaHang.DataAccess.Entities;

namespace QuanLyCuaHang.View;

/// <summary>Quản lý sản phẩm kèm hãng (Thành viên 1).</summary>
public partial class frmSanPham : Form
{
    private readonly IProductService productService = null!;
    private readonly IFormDialogs dialogs = null!;
    private IReadOnlyList<Product> products = [];
    private bool isNew;
    private byte[]? loadedVersion;

    public frmSanPham() => InitializeComponent();

    [ActivatorUtilitiesConstructor]
    public frmSanPham(IProductService productService, IFormDialogs dialogs) : this()
    {
        this.productService = productService;
        this.dialogs = dialogs;
    }

    private async void frmSanPham_Load(object? sender, EventArgs e) =>
        await FormActions.RunAsync(this, async () =>
        {
            cboLocLoai.Items.Add(new Choice<ProductType?>(null, "(Tất cả)"));
            foreach (var type in FormActions.TypeChoices())
                cboLocLoai.Items.Add(new Choice<ProductType?>(type.Value, type.Text));
            cboLocLoai.SelectedIndex = 0;
            cboLoai.Items.AddRange(FormActions.TypeChoices());
            cboLoai.SelectedIndex = 0;

            await LoadBrandsAsync();
            await SearchAsync();
        });

    /// <summary>Nạp hãng vào 2 ComboBox (lọc và nhập liệu), giữ lựa chọn hiện tại.</summary>
    private async Task LoadBrandsAsync()
    {
        var brands = await productService.GetBrandsAsync();
        var filter = (cboLocHang.SelectedItem as Choice<string?>)?.Value;
        var input = (cboHang.SelectedItem as Choice<string>)?.Value;

        cboLocHang.Items.Clear();
        cboLocHang.Items.Add(new Choice<string?>(null, "(Tất cả)"));
        cboHang.Items.Clear();
        foreach (var brand in brands)
        {
            cboLocHang.Items.Add(new Choice<string?>(brand.BrandId, brand.Name));
            cboHang.Items.Add(new Choice<string>(brand.BrandId, brand.Name));
        }
        SelectChoice(cboLocHang, filter);
        SelectChoice(cboHang, input);
    }

    private static void SelectChoice<T>(ComboBox combo, T value)
    {
        combo.SelectedIndex = combo.Items.Count > 0 ? 0 : -1;
        for (int i = 0; i < combo.Items.Count; i++)
            if (combo.Items[i] is Choice<T> choice && Equals(choice.Value, value))
                combo.SelectedIndex = i;
    }

    private async Task SearchAsync(string? selectId = null)
    {
        products = await productService.SearchAsync(txtTimKiem.Text,
            (cboLocHang.SelectedItem as Choice<string?>)?.Value,
            (cboLocLoai.SelectedItem as Choice<ProductType?>)?.Value);

        FormActions.Bind(dgvSanPham, products.Select(p => new
            {
                p.ProductId,
                p.Name,
                BrandName = p.Brand?.Name,
                TypeText = FormActions.TypeText(p.ProductType),
                p.Price,
                p.Quantity,
                Status = p.IsActive ? "Đang bán" : "Ngừng kinh doanh"
            }),
            new GridColumn("ProductId", "Mã SP", Weight: 60),
            new GridColumn("Name", "Tên sản phẩm", Weight: 200),
            new GridColumn("BrandName", "Hãng", Weight: 70),
            new GridColumn("TypeText", "Loại", Weight: 70),
            new GridColumn("Price", "Giá bán", "N0", 80),
            new GridColumn("Quantity", "Tồn kho", "N0", 55),
            new GridColumn("Status", "Trạng thái", Weight: 80));

        if (selectId is not null)
            foreach (DataGridViewRow row in dgvSanPham.Rows)
                if (Equals(row.Cells["ProductId"].Value, selectId))
                    dgvSanPham.CurrentCell = row.Cells["Name"];

        lblTrangThai.Text = $"{products.Count} sản phẩm, tổng tồn kho {products.Sum(p => p.Quantity):N0}.";
        ShowSelected();
    }

    private void dgvSanPham_SelectionChanged(object? sender, EventArgs e) => ShowSelected();

    private void ShowSelected()
    {
        var id = FormActions.SelectedValue<string>(dgvSanPham, "ProductId");
        var product = products.FirstOrDefault(p => p.ProductId == id);
        isNew = false;
        if (product is null)
        {
            ClearInputs();
            return;
        }
        loadedVersion = product.RowVersion;
        txtMaSanPham.Text = product.ProductId;
        txtTenSanPham.Text = product.Name;
        SelectChoice(cboHang, product.BrandId);
        SelectChoice(cboLoai, product.ProductType);
        nudGia.Value = Math.Min(product.Price, nudGia.Maximum);
        nudSoLuong.Value = Math.Min(product.Quantity, nudSoLuong.Maximum);
        txtCauHinh.Text = product.Specs;
        chkDangKinhDoanh.Checked = product.IsActive;
    }

    private void ClearInputs()
    {
        loadedVersion = null;
        txtMaSanPham.Clear();
        txtTenSanPham.Clear();
        txtCauHinh.Clear();
        nudGia.Value = 0;
        nudSoLuong.Value = 0;
        chkDangKinhDoanh.Checked = true;
    }

    private Product ReadInput() => new()
    {
        ProductId = txtMaSanPham.Text,
        Name = txtTenSanPham.Text,
        BrandId = (cboHang.SelectedItem as Choice<string>)?.Value ?? string.Empty,
        ProductType = (cboLoai.SelectedItem as Choice<ProductType>)?.Value ?? ProductType.DienThoai,
        Price = nudGia.Value,
        Quantity = (int)nudSoLuong.Value,
        Specs = txtCauHinh.Text,
        IsActive = chkDangKinhDoanh.Checked,
        RowVersion = loadedVersion
    };

    private async void btnTim_Click(object? sender, EventArgs e) =>
        await FormActions.RunAsync(this, () => SearchAsync());

    private void txtTimKiem_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter) return;
        e.SuppressKeyPress = true;
        btnTim.PerformClick();
    }

    private async void btnThemMoi_Click(object? sender, EventArgs e)
    {
        await FormActions.RunAsync(this, async () =>
        {
            var id = await productService.GetNextIdAsync();
            isNew = true;
            ClearInputs();
            txtMaSanPham.Text = id;
        });
        txtTenSanPham.Focus();
    }

    private async void btnLuu_Click(object? sender, EventArgs e) =>
        await FormActions.RunAsync(this, async () =>
        {
            if (txtMaSanPham.Text.Length == 0)
                throw new InvalidOperationException("Hãy chọn một sản phẩm hoặc bấm \"Thêm mới\".");
            var product = ReadInput();
            if (isNew)
                await productService.AddAsync(product);
            else
                await productService.UpdateAsync(product);
            await SearchAsync(product.ProductId);
            FormActions.Info(this, "Đã lưu sản phẩm.");
        });

    private async void btnXoa_Click(object? sender, EventArgs e)
    {
        var id = FormActions.SelectedValue<string>(dgvSanPham, "ProductId");
        if (id is null || !FormActions.Confirm(this, $"Xóa sản phẩm {id}?"))
            return;
        await FormActions.RunAsync(this, async () =>
        {
            bool deleted = await productService.DeleteAsync(id);
            await SearchAsync();
            FormActions.Info(this, deleted
                ? "Đã xóa sản phẩm."
                : "Sản phẩm đã có trong hóa đơn hoặc phiếu nhập nên được chuyển sang \"Ngừng kinh doanh\".");
        });
    }

    private async void btnLamMoi_Click(object? sender, EventArgs e) =>
        await FormActions.RunAsync(this, async () =>
        {
            txtTimKiem.Clear();
            cboLocHang.SelectedIndex = 0;
            cboLocLoai.SelectedIndex = 0;
            await LoadBrandsAsync();
            await SearchAsync();
        });

    private async void btnQuanLyHang_Click(object? sender, EventArgs e)
    {
        dialogs.Show<frmHang, DialogResult>(form => form.ShowDialog(this));
        await FormActions.RunAsync(this, async () =>
        {
            await LoadBrandsAsync();
            // Đang nhập sản phẩm mới thì giữ nguyên dữ liệu đang gõ.
            if (!isNew)
                await SearchAsync(txtMaSanPham.Text);
        });
    }

    private void frm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (!Enabled && e.CloseReason == CloseReason.UserClosing)
            e.Cancel = true;
    }
}
