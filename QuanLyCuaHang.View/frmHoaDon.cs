using Microsoft.Extensions.DependencyInjection;
using QuanLyCuaHang.Business;
using QuanLyCuaHang.DataAccess.Entities;

namespace QuanLyCuaHang.View;

/// <summary>Tra cứu hóa đơn theo khoảng ngày (Thành viên 2, tùy chọn).</summary>
public partial class frmHoaDon : Form
{
    private readonly IInvoiceService invoiceService = null!;
    private IReadOnlyList<Invoice> invoices = [];

    public frmHoaDon() => InitializeComponent();

    [ActivatorUtilitiesConstructor]
    public frmHoaDon(IInvoiceService invoiceService) : this() => this.invoiceService = invoiceService;

    private async void frmHoaDon_Load(object? sender, EventArgs e)
    {
        dtpTuNgay.Value = DateTime.Today.AddDays(-30);
        dtpDenNgay.Value = DateTime.Today;
        await FormActions.RunAsync(this, LoadInvoicesAsync);
    }

    private async void btnXem_Click(object? sender, EventArgs e) =>
        await FormActions.RunAsync(this, LoadInvoicesAsync);

    private async Task LoadInvoicesAsync()
    {
        invoices = await invoiceService.GetByDateAsync(dtpTuNgay.Value, dtpDenNgay.Value);
        FormActions.Bind(dgvHoaDon, invoices.Select(x => new
            {
                x.InvoiceId,
                x.CreatedAt,
                CustomerName = x.Customer?.FullName,
                Phone = x.Customer?.Phone,
                x.TotalAmount,
                x.Note
            }),
            new GridColumn("InvoiceId", "Số HĐ", Weight: 40),
            new GridColumn("CreatedAt", "Ngày lập", Weight: 80),
            new GridColumn("CustomerName", "Khách hàng", Weight: 110),
            new GridColumn("Phone", "Điện thoại", Weight: 70),
            new GridColumn("TotalAmount", "Tổng tiền", "N0", 80),
            new GridColumn("Note", "Ghi chú", Weight: 110));
        dgvHoaDon.Columns["CreatedAt"]!.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";

        lblTongKet.Text = $"{invoices.Count} hóa đơn - doanh thu {FormActions.Money(invoices.Sum(x => x.TotalAmount))}";
        await ShowDetailAsync();
    }

    private async void dgvHoaDon_SelectionChanged(object? sender, EventArgs e) =>
        await FormActions.RunAsync(this, ShowDetailAsync);

    private async Task ShowDetailAsync()
    {
        int id = FormActions.SelectedValue<int>(dgvHoaDon, "InvoiceId");
        var invoice = id == 0 ? null : await invoiceService.GetDetailAsync(id);
        FormActions.Bind(dgvChiTiet, (invoice?.Details ?? []).Select(d => new
            {
                d.ProductId,
                ProductName = d.Product?.Name,
                d.Quantity,
                d.UnitPrice,
                d.LineTotal
            }),
            new GridColumn("ProductId", "Mã SP", Weight: 50),
            new GridColumn("ProductName", "Tên sản phẩm", Weight: 180),
            new GridColumn("Quantity", "SL", "N0", 35),
            new GridColumn("UnitPrice", "Đơn giá", "N0", 80),
            new GridColumn("LineTotal", "Thành tiền", "N0", 80));
    }

    private void frm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (!Enabled && e.CloseReason == CloseReason.UserClosing)
            e.Cancel = true;
    }
}
