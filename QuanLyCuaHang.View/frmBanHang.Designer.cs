namespace QuanLyCuaHang.View;

partial class frmBanHang
{
    /// <summary>Required designer variable.</summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>Clean up any resources being used.</summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        grpKhachHang = new GroupBox();
        lblSoDienThoai = new Label();
        txtSoDienThoai = new TextBox();
        btnTimKhach = new Button();
        btnThemKhach = new Button();
        lblKhachHang = new Label();
        lblSanPham = new Label();
        txtTimSanPham = new TextBox();
        btnTimSanPham = new Button();
        dgvSanPham = new DataGridView();
        lblSoLuong = new Label();
        nudSoLuong = new NumericUpDown();
        btnThemVaoGio = new Button();
        lblGioHang = new Label();
        dgvGioHang = new DataGridView();
        btnXoaDong = new Button();
        btnXoaGio = new Button();
        lblGhiChu = new Label();
        txtGhiChu = new TextBox();
        lblTongTienTieuDe = new Label();
        lblTongTien = new Label();
        btnThanhToan = new Button();
        grpKhachHang.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvSanPham).BeginInit();
        ((System.ComponentModel.ISupportInitialize)nudSoLuong).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvGioHang).BeginInit();
        SuspendLayout();
        // 
        // grpKhachHang
        // 
        grpKhachHang.Controls.Add(lblKhachHang);
        grpKhachHang.Controls.Add(btnThemKhach);
        grpKhachHang.Controls.Add(btnTimKhach);
        grpKhachHang.Controls.Add(txtSoDienThoai);
        grpKhachHang.Controls.Add(lblSoDienThoai);
        grpKhachHang.Location = new Point(12, 8);
        grpKhachHang.Name = "grpKhachHang";
        grpKhachHang.Size = new Size(1076, 62);
        grpKhachHang.TabIndex = 0;
        grpKhachHang.Text = "Khách hàng";
        // 
        // lblSoDienThoai
        // 
        lblSoDienThoai.AutoSize = true;
        lblSoDienThoai.Location = new Point(15, 28);
        lblSoDienThoai.Name = "lblSoDienThoai";
        lblSoDienThoai.TabIndex = 0;
        lblSoDienThoai.Text = "SĐT khách:";
        // 
        // txtSoDienThoai
        // 
        txtSoDienThoai.Location = new Point(95, 25);
        txtSoDienThoai.MaxLength = 10;
        txtSoDienThoai.Name = "txtSoDienThoai";
        txtSoDienThoai.Size = new Size(150, 23);
        txtSoDienThoai.TabIndex = 1;
        txtSoDienThoai.TextChanged += txtSoDienThoai_TextChanged;
        txtSoDienThoai.KeyDown += txtSoDienThoai_KeyDown;
        // 
        // btnTimKhach
        // 
        btnTimKhach.Location = new Point(255, 23);
        btnTimKhach.Name = "btnTimKhach";
        btnTimKhach.Size = new Size(80, 27);
        btnTimKhach.TabIndex = 2;
        btnTimKhach.Text = "Tìm";
        btnTimKhach.UseVisualStyleBackColor = true;
        btnTimKhach.Click += btnTimKhach_Click;
        // 
        // btnThemKhach
        // 
        btnThemKhach.Location = new Point(345, 23);
        btnThemKhach.Name = "btnThemKhach";
        btnThemKhach.Size = new Size(130, 27);
        btnThemKhach.TabIndex = 3;
        btnThemKhach.Text = "Thêm khách mới";
        btnThemKhach.UseVisualStyleBackColor = true;
        btnThemKhach.Click += btnThemKhach_Click;
        // 
        // lblKhachHang
        // 
        lblKhachHang.AutoSize = true;
        lblKhachHang.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblKhachHang.Location = new Point(495, 28);
        lblKhachHang.Name = "lblKhachHang";
        lblKhachHang.TabIndex = 4;
        lblKhachHang.Text = "Chưa chọn khách hàng.";
        // 
        // lblSanPham
        // 
        lblSanPham.AutoSize = true;
        lblSanPham.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblSanPham.Location = new Point(12, 82);
        lblSanPham.Name = "lblSanPham";
        lblSanPham.TabIndex = 1;
        lblSanPham.Text = "Sản phẩm còn hàng";
        // 
        // txtTimSanPham
        // 
        txtTimSanPham.Location = new Point(12, 104);
        txtTimSanPham.Name = "txtTimSanPham";
        txtTimSanPham.PlaceholderText = "Mã hoặc tên sản phẩm";
        txtTimSanPham.Size = new Size(410, 23);
        txtTimSanPham.TabIndex = 2;
        txtTimSanPham.KeyDown += txtTimSanPham_KeyDown;
        // 
        // btnTimSanPham
        // 
        btnTimSanPham.Location = new Point(432, 102);
        btnTimSanPham.Name = "btnTimSanPham";
        btnTimSanPham.Size = new Size(100, 27);
        btnTimSanPham.TabIndex = 3;
        btnTimSanPham.Text = "Tìm";
        btnTimSanPham.UseVisualStyleBackColor = true;
        btnTimSanPham.Click += btnTimSanPham_Click;
        // 
        // dgvSanPham
        // 
        dgvSanPham.AllowUserToAddRows = false;
        dgvSanPham.AllowUserToDeleteRows = false;
        dgvSanPham.AllowUserToResizeRows = false;
        dgvSanPham.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvSanPham.BackgroundColor = SystemColors.Window;
        dgvSanPham.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvSanPham.Location = new Point(12, 138);
        dgvSanPham.MultiSelect = false;
        dgvSanPham.Name = "dgvSanPham";
        dgvSanPham.ReadOnly = true;
        dgvSanPham.RowHeadersVisible = false;
        dgvSanPham.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvSanPham.Size = new Size(520, 400);
        dgvSanPham.TabIndex = 4;
        dgvSanPham.CellDoubleClick += dgvSanPham_CellDoubleClick;
        // 
        // lblSoLuong
        // 
        lblSoLuong.AutoSize = true;
        lblSoLuong.Location = new Point(12, 556);
        lblSoLuong.Name = "lblSoLuong";
        lblSoLuong.TabIndex = 5;
        lblSoLuong.Text = "Số lượng:";
        // 
        // nudSoLuong
        // 
        nudSoLuong.Location = new Point(80, 553);
        nudSoLuong.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
        nudSoLuong.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        nudSoLuong.Name = "nudSoLuong";
        nudSoLuong.Size = new Size(80, 23);
        nudSoLuong.TabIndex = 6;
        nudSoLuong.Value = new decimal(new int[] { 1, 0, 0, 0 });
        // 
        // btnThemVaoGio
        // 
        btnThemVaoGio.Location = new Point(180, 549);
        btnThemVaoGio.Name = "btnThemVaoGio";
        btnThemVaoGio.Size = new Size(150, 30);
        btnThemVaoGio.TabIndex = 7;
        btnThemVaoGio.Text = "Thêm vào giỏ >>";
        btnThemVaoGio.UseVisualStyleBackColor = true;
        btnThemVaoGio.Click += btnThemVaoGio_Click;
        // 
        // lblGioHang
        // 
        lblGioHang.AutoSize = true;
        lblGioHang.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblGioHang.Location = new Point(550, 82);
        lblGioHang.Name = "lblGioHang";
        lblGioHang.TabIndex = 8;
        lblGioHang.Text = "Giỏ hàng";
        // 
        // dgvGioHang
        // 
        dgvGioHang.AllowUserToAddRows = false;
        dgvGioHang.AllowUserToDeleteRows = false;
        dgvGioHang.AllowUserToResizeRows = false;
        dgvGioHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvGioHang.BackgroundColor = SystemColors.Window;
        dgvGioHang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvGioHang.Location = new Point(550, 138);
        dgvGioHang.MultiSelect = false;
        dgvGioHang.Name = "dgvGioHang";
        dgvGioHang.ReadOnly = true;
        dgvGioHang.RowHeadersVisible = false;
        dgvGioHang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvGioHang.Size = new Size(538, 400);
        dgvGioHang.TabIndex = 9;
        // 
        // btnXoaDong
        // 
        btnXoaDong.Location = new Point(550, 549);
        btnXoaDong.Name = "btnXoaDong";
        btnXoaDong.Size = new Size(100, 30);
        btnXoaDong.TabIndex = 10;
        btnXoaDong.Text = "Xóa dòng";
        btnXoaDong.UseVisualStyleBackColor = true;
        btnXoaDong.Click += btnXoaDong_Click;
        // 
        // btnXoaGio
        // 
        btnXoaGio.Location = new Point(658, 549);
        btnXoaGio.Name = "btnXoaGio";
        btnXoaGio.Size = new Size(100, 30);
        btnXoaGio.TabIndex = 11;
        btnXoaGio.Text = "Xóa giỏ";
        btnXoaGio.UseVisualStyleBackColor = true;
        btnXoaGio.Click += btnXoaGio_Click;
        // 
        // lblGhiChu
        // 
        lblGhiChu.AutoSize = true;
        lblGhiChu.Location = new Point(550, 598);
        lblGhiChu.Name = "lblGhiChu";
        lblGhiChu.TabIndex = 12;
        lblGhiChu.Text = "Ghi chú:";
        // 
        // txtGhiChu
        // 
        txtGhiChu.Location = new Point(610, 595);
        txtGhiChu.MaxLength = 250;
        txtGhiChu.Name = "txtGhiChu";
        txtGhiChu.Size = new Size(300, 23);
        txtGhiChu.TabIndex = 13;
        // 
        // lblTongTienTieuDe
        // 
        lblTongTienTieuDe.AutoSize = true;
        lblTongTienTieuDe.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblTongTienTieuDe.Location = new Point(12, 598);
        lblTongTienTieuDe.Name = "lblTongTienTieuDe";
        lblTongTienTieuDe.TabIndex = 14;
        lblTongTienTieuDe.Text = "Tổng tiền:";
        // 
        // lblTongTien
        // 
        lblTongTien.AutoSize = true;
        lblTongTien.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblTongTien.ForeColor = Color.Firebrick;
        lblTongTien.Location = new Point(90, 590);
        lblTongTien.Name = "lblTongTien";
        lblTongTien.TabIndex = 15;
        lblTongTien.Text = "0 ₫";
        // 
        // btnThanhToan
        // 
        btnThanhToan.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnThanhToan.Location = new Point(938, 585);
        btnThanhToan.Name = "btnThanhToan";
        btnThanhToan.Size = new Size(150, 42);
        btnThanhToan.TabIndex = 16;
        btnThanhToan.Text = "Thanh toán";
        btnThanhToan.UseVisualStyleBackColor = true;
        btnThanhToan.Click += btnThanhToan_Click;
        // 
        // frmBanHang
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1100, 640);
        Controls.Add(btnThanhToan);
        Controls.Add(lblTongTien);
        Controls.Add(lblTongTienTieuDe);
        Controls.Add(txtGhiChu);
        Controls.Add(lblGhiChu);
        Controls.Add(btnXoaGio);
        Controls.Add(btnXoaDong);
        Controls.Add(dgvGioHang);
        Controls.Add(lblGioHang);
        Controls.Add(btnThemVaoGio);
        Controls.Add(nudSoLuong);
        Controls.Add(lblSoLuong);
        Controls.Add(dgvSanPham);
        Controls.Add(btnTimSanPham);
        Controls.Add(txtTimSanPham);
        Controls.Add(lblSanPham);
        Controls.Add(grpKhachHang);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "frmBanHang";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Bán hàng - Lập hóa đơn";
        Load += frmBanHang_Load;
        FormClosing += frm_FormClosing;
        grpKhachHang.ResumeLayout(false);
        grpKhachHang.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvSanPham).EndInit();
        ((System.ComponentModel.ISupportInitialize)nudSoLuong).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvGioHang).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private GroupBox grpKhachHang;
    private Label lblSoDienThoai;
    private TextBox txtSoDienThoai;
    private Button btnTimKhach;
    private Button btnThemKhach;
    private Label lblKhachHang;
    private Label lblSanPham;
    private TextBox txtTimSanPham;
    private Button btnTimSanPham;
    private DataGridView dgvSanPham;
    private Label lblSoLuong;
    private NumericUpDown nudSoLuong;
    private Button btnThemVaoGio;
    private Label lblGioHang;
    private DataGridView dgvGioHang;
    private Button btnXoaDong;
    private Button btnXoaGio;
    private Label lblGhiChu;
    private TextBox txtGhiChu;
    private Label lblTongTienTieuDe;
    private Label lblTongTien;
    private Button btnThanhToan;
}
