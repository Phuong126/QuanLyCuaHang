using Microsoft.Extensions.DependencyInjection;
using QuanLyCuaHang.Business;
using QuanLyCuaHang.DataAccess.Entities;

namespace QuanLyCuaHang.View;

/// <summary>Quản lý khách hàng (Thành viên 2).</summary>
public partial class frmKhachHang : Form
{
    private readonly ICustomerService customerService = null!;
    private IReadOnlyList<Customer> customers = [];
    private bool isNew;
    private string? presetPhone;

    public frmKhachHang() => InitializeComponent();

    [ActivatorUtilitiesConstructor]
    public frmKhachHang(ICustomerService customerService) : this() => this.customerService = customerService;

    /// <summary>Khách hàng vừa được lưu (dùng khi mở từ màn hình bán hàng).</summary>
    public Customer? SavedCustomer { get; private set; }

    /// <summary>Mở form ở chế độ thêm mới với số điện thoại điền sẵn.</summary>
    public void PrepareNew(string phone) => presetPhone = phone;

    private async void frmKhachHang_Load(object? sender, EventArgs e) =>
        await FormActions.RunAsync(this, async () =>
        {
            await SearchAsync();
            if (presetPhone is not null)
            {
                StartNew();
                txtSoDienThoai.Text = presetPhone;
            }
        });

    private async Task SearchAsync(string? selectId = null)
    {
        customers = await customerService.SearchAsync(txtTimKiem.Text);
        FormActions.Bind(dgvKhachHang, customers,
            new GridColumn(nameof(Customer.CustomerId), "Mã KH", Weight: 50),
            new GridColumn(nameof(Customer.FullName), "Họ tên", Weight: 120),
            new GridColumn(nameof(Customer.Phone), "Điện thoại", Weight: 70),
            new GridColumn(nameof(Customer.Email), "Email", Weight: 100),
            new GridColumn(nameof(Customer.Address), "Địa chỉ", Weight: 120));
        if (selectId is not null)
            foreach (DataGridViewRow row in dgvKhachHang.Rows)
                if (Equals(row.Cells[nameof(Customer.CustomerId)].Value, selectId))
                    dgvKhachHang.CurrentCell = row.Cells[nameof(Customer.FullName)];
        ShowSelected();
    }

    private void dgvKhachHang_SelectionChanged(object? sender, EventArgs e) => ShowSelected();

    private void ShowSelected()
    {
        var id = FormActions.SelectedValue<string>(dgvKhachHang, nameof(Customer.CustomerId));
        var customer = customers.FirstOrDefault(x => x.CustomerId == id);
        isNew = false;
        txtMaKhachHang.Text = customer?.CustomerId;
        txtHoTen.Text = customer?.FullName;
        txtSoDienThoai.Text = customer?.Phone;
        txtEmail.Text = customer?.Email;
        txtDiaChi.Text = customer?.Address;
    }

    private void StartNew()
    {
        isNew = true;
        foreach (var box in new[] { txtMaKhachHang, txtHoTen, txtSoDienThoai, txtEmail, txtDiaChi })
            box.Clear();
        txtHoTen.Focus();
    }

    private async void btnTim_Click(object? sender, EventArgs e) =>
        await FormActions.RunAsync(this, () => SearchAsync());

    private void txtTimKiem_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter) return;
        e.SuppressKeyPress = true;
        btnTim.PerformClick();
    }

    private void btnThemMoi_Click(object? sender, EventArgs e) => StartNew();

    private async void btnLuu_Click(object? sender, EventArgs e) =>
        await FormActions.RunAsync(this, async () =>
        {
            if (!isNew && txtMaKhachHang.Text.Length == 0)
                throw new InvalidOperationException("Hãy chọn một khách hàng hoặc bấm \"Thêm mới\".");
            var customer = new Customer
            {
                CustomerId = txtMaKhachHang.Text,
                FullName = txtHoTen.Text,
                Phone = txtSoDienThoai.Text,
                Email = txtEmail.Text,
                Address = txtDiaChi.Text
            };
            if (isNew)
                customer = await customerService.AddAsync(customer);
            else
                await customerService.UpdateAsync(customer);
            SavedCustomer = customer;
            txtTimKiem.Clear();
            await SearchAsync(customer.CustomerId);
            FormActions.Info(this, $"Đã lưu khách hàng {customer.CustomerId}.");
            if (presetPhone is not null)
            {
                DialogResult = DialogResult.OK;
            }
        });

    private async void btnXoa_Click(object? sender, EventArgs e)
    {
        var id = FormActions.SelectedValue<string>(dgvKhachHang, nameof(Customer.CustomerId));
        if (id is null || !FormActions.Confirm(this, $"Xóa khách hàng {id}?"))
            return;
        await FormActions.RunAsync(this, async () =>
        {
            await customerService.DeleteAsync(id);
            await SearchAsync();
        });
    }

    private void btnDong_Click(object? sender, EventArgs e) => Close();

    private void frm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (!Enabled && e.CloseReason == CloseReason.UserClosing)
            e.Cancel = true;
    }
}
