using Microsoft.Extensions.DependencyInjection;

namespace QuanLyCuaHang.View;

/// <summary>Cửa sổ chính: điều hướng tới các màn hình quản lý.</summary>
public partial class frmChinh : Form
{
    private readonly IFormDialogs dialogs = null!;

    public frmChinh() => InitializeComponent();

    [ActivatorUtilitiesConstructor]
    public frmChinh(IFormDialogs dialogs) : this() => this.dialogs = dialogs;

    private void Open<TForm>() where TForm : Form =>
        dialogs.Show<TForm, DialogResult>(form => form.ShowDialog(this));

    private void mnuSanPham_Click(object? sender, EventArgs e) => Open<frmSanPham>();

    private void mnuHang_Click(object? sender, EventArgs e) => Open<frmHang>();

    private void mnuNhapHang_Click(object? sender, EventArgs e) => Open<frmNhapHang>();

    private void mnuKhachHang_Click(object? sender, EventArgs e) => Open<frmKhachHang>();

    private void mnuBanHang_Click(object? sender, EventArgs e) => Open<frmBanHang>();

    private void mnuHoaDon_Click(object? sender, EventArgs e) => Open<frmHoaDon>();

    private void mnuThoat_Click(object? sender, EventArgs e) => Close();
}
