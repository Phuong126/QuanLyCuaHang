using Microsoft.Extensions.DependencyInjection;
using QuanLyCuaHang.Business;
using QuanLyCuaHang.DataAccess.Entities;

namespace QuanLyCuaHang.View;

/// <summary>Quản lý danh mục hãng (Thành viên 1).</summary>
public partial class frmHang : Form
{
    private readonly IBrandService brandService = null!;
    private IReadOnlyList<Brand> brands = [];
    private bool isNew;

    public frmHang() => InitializeComponent();

    [ActivatorUtilitiesConstructor]
    public frmHang(IBrandService brandService) : this() => this.brandService = brandService;

    private async void frmHang_Load(object? sender, EventArgs e) =>
        await FormActions.RunAsync(this, LoadBrandsAsync);

    private async Task LoadBrandsAsync(string? selectId)
    {
        brands = await brandService.GetAllAsync();
        FormActions.Bind(dgvHang, brands,
            new GridColumn(nameof(Brand.BrandId), "Mã hãng", Weight: 60),
            new GridColumn(nameof(Brand.Name), "Tên hãng"),
            new GridColumn(nameof(Brand.Country), "Quốc gia"));
        SelectRow(selectId);
        ShowSelected();
    }

    private Task LoadBrandsAsync() => LoadBrandsAsync(null);

    private void SelectRow(string? id)
    {
        if (id is null) return;
        foreach (DataGridViewRow row in dgvHang.Rows)
            if (Equals(row.Cells[nameof(Brand.BrandId)].Value, id))
                dgvHang.CurrentCell = row.Cells[nameof(Brand.Name)];
    }

    private void dgvHang_SelectionChanged(object? sender, EventArgs e) => ShowSelected();

    private void ShowSelected()
    {
        var id = FormActions.SelectedValue<string>(dgvHang, nameof(Brand.BrandId));
        var brand = brands.FirstOrDefault(x => x.BrandId == id);
        isNew = false;
        txtMaHang.Text = brand?.BrandId;
        txtTenHang.Text = brand?.Name;
        txtQuocGia.Text = brand?.Country;
    }

    private async void btnThemMoi_Click(object? sender, EventArgs e)
    {
        await FormActions.RunAsync(this, async () =>
        {
            isNew = true;
            txtMaHang.Text = await brandService.GetNextIdAsync();
            txtTenHang.Clear();
            txtQuocGia.Clear();
        });
        txtTenHang.Focus();
    }

    private async void btnLuu_Click(object? sender, EventArgs e) =>
        await FormActions.RunAsync(this, async () =>
        {
            if (txtMaHang.Text.Length == 0)
                throw new InvalidOperationException("Hãy chọn một hãng hoặc bấm \"Thêm mới\".");
            var brand = new Brand { BrandId = txtMaHang.Text, Name = txtTenHang.Text, Country = txtQuocGia.Text };
            if (isNew)
                await brandService.AddAsync(brand);
            else
                await brandService.UpdateAsync(brand);
            await LoadBrandsAsync(brand.BrandId);
            FormActions.Info(this, "Đã lưu hãng.");
        });

    private async void btnXoa_Click(object? sender, EventArgs e)
    {
        var id = FormActions.SelectedValue<string>(dgvHang, nameof(Brand.BrandId));
        if (id is null || !FormActions.Confirm(this, $"Xóa hãng {id}?"))
            return;
        await FormActions.RunAsync(this, async () =>
        {
            await brandService.DeleteAsync(id);
            await LoadBrandsAsync();
        });
    }

    private void btnDong_Click(object? sender, EventArgs e) => Close();

    private void frm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (!Enabled && e.CloseReason == CloseReason.UserClosing)
            e.Cancel = true;
    }
}
