namespace QuanLyCuaHang.View;

partial class frmNhapHang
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
        grpPhieu = new GroupBox();
        lblNhaCungCap = new Label();
        txtNhaCungCap = new TextBox();
        lblGhiChu = new Label();
        txtGhiChu = new TextBox();
        lblSanPham = new Label();
        txtTimSanPham = new TextBox();
        btnTimSanPham = new Button();
        dgvSanPham = new DataGridView();
        lblSoLuong = new Label();
        nudSoLuong = new NumericUpDown();
        lblGiaNhap = new Label();
        nudGiaNhap = new NumericUpDown();
        btnThemVaoPhieu = new Button();
        lblChiTiet = new Label();
        dgvChiTiet = new DataGridView();
        btnXoaDong = new Button();
        lblTongTienTieuDe = new Label();
        lblTongTien = new Label();
        btnLuuPhieu = new Button();
        lblPhieuNhap = new Label();
        dgvPhieuNhap = new DataGridView();
        grpPhieu.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvSanPham).BeginInit();
        ((System.ComponentModel.ISupportInitialize)nudSoLuong).BeginInit();
        ((System.ComponentModel.ISupportInitialize)nudGiaNhap).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvChiTiet).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvPhieuNhap).BeginInit();
        SuspendLayout();
        // 
        // grpPhieu
        // 
        grpPhieu.Controls.Add(txtGhiChu);
        grpPhieu.Controls.Add(lblGhiChu);
        grpPhieu.Controls.Add(txtNhaCungCap);
        grpPhieu.Controls.Add(lblNhaCungCap);
        grpPhieu.Location = new Point(12, 8);
        grpPhieu.Name = "grpPhieu";
        grpPhieu.Size = new Size(1076, 62);
        grpPhieu.TabIndex = 0;
        grpPhieu.Text = "Thông tin phiếu nhập";
        // 
        // lblNhaCungCap
        // 
        lblNhaCungCap.AutoSize = true;
        lblNhaCungCap.Location = new Point(15, 28);
        lblNhaCungCap.Name = "lblNhaCungCap";
        lblNhaCungCap.TabIndex = 0;
        lblNhaCungCap.Text = "Nhà cung cấp:";
        // 
        // txtNhaCungCap
        // 
        txtNhaCungCap.Location = new Point(110, 25);
        txtNhaCungCap.MaxLength = 150;
        txtNhaCungCap.Name = "txtNhaCungCap";
        txtNhaCungCap.Size = new Size(350, 23);
        txtNhaCungCap.TabIndex = 1;
        // 
        // lblGhiChu
        // 
        lblGhiChu.AutoSize = true;
        lblGhiChu.Location = new Point(490, 28);
        lblGhiChu.Name = "lblGhiChu";
        lblGhiChu.TabIndex = 2;
        lblGhiChu.Text = "Ghi chú:";
        // 
        // txtGhiChu
        // 
        txtGhiChu.Location = new Point(550, 25);
        txtGhiChu.MaxLength = 250;
        txtGhiChu.Name = "txtGhiChu";
        txtGhiChu.Size = new Size(510, 23);
        txtGhiChu.TabIndex = 3;
        // 
        // lblSanPham
        // 
        lblSanPham.AutoSize = true;
        lblSanPham.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblSanPham.Location = new Point(12, 82);
        lblSanPham.Name = "lblSanPham";
        lblSanPham.TabIndex = 1;
        lblSanPham.Text = "Chọn sản phẩm";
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
        dgvSanPham.Size = new Size(520, 430);
        dgvSanPham.TabIndex = 4;
        // 
        // lblSoLuong
        // 
        lblSoLuong.AutoSize = true;
        lblSoLuong.Location = new Point(12, 592);
        lblSoLuong.Name = "lblSoLuong";
        lblSoLuong.TabIndex = 5;
        lblSoLuong.Text = "Số lượng:";
        // 
        // nudSoLuong
        // 
        nudSoLuong.Location = new Point(75, 589);
        nudSoLuong.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
        nudSoLuong.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        nudSoLuong.Name = "nudSoLuong";
        nudSoLuong.Size = new Size(75, 23);
        nudSoLuong.TabIndex = 6;
        nudSoLuong.TextAlign = HorizontalAlignment.Right;
        nudSoLuong.Value = new decimal(new int[] { 1, 0, 0, 0 });
        // 
        // lblGiaNhap
        // 
        lblGiaNhap.AutoSize = true;
        lblGiaNhap.Location = new Point(165, 592);
        lblGiaNhap.Name = "lblGiaNhap";
        lblGiaNhap.TabIndex = 7;
        lblGiaNhap.Text = "Giá nhập (₫):";
        // 
        // nudGiaNhap
        // 
        nudGiaNhap.Increment = new decimal(new int[] { 100000, 0, 0, 0 });
        nudGiaNhap.Location = new Point(247, 589);
        nudGiaNhap.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
        nudGiaNhap.Name = "nudGiaNhap";
        nudGiaNhap.Size = new Size(120, 23);
        nudGiaNhap.TabIndex = 8;
        nudGiaNhap.TextAlign = HorizontalAlignment.Right;
        nudGiaNhap.ThousandsSeparator = true;
        // 
        // btnThemVaoPhieu
        // 
        btnThemVaoPhieu.Location = new Point(382, 585);
        btnThemVaoPhieu.Name = "btnThemVaoPhieu";
        btnThemVaoPhieu.Size = new Size(150, 30);
        btnThemVaoPhieu.TabIndex = 9;
        btnThemVaoPhieu.Text = "Thêm vào phiếu >>";
        btnThemVaoPhieu.UseVisualStyleBackColor = true;
        btnThemVaoPhieu.Click += btnThemVaoPhieu_Click;
        // 
        // lblChiTiet
        // 
        lblChiTiet.AutoSize = true;
        lblChiTiet.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblChiTiet.Location = new Point(550, 82);
        lblChiTiet.Name = "lblChiTiet";
        lblChiTiet.TabIndex = 10;
        lblChiTiet.Text = "Phiếu đang lập";
        // 
        // dgvChiTiet
        // 
        dgvChiTiet.AllowUserToAddRows = false;
        dgvChiTiet.AllowUserToDeleteRows = false;
        dgvChiTiet.AllowUserToResizeRows = false;
        dgvChiTiet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvChiTiet.BackgroundColor = SystemColors.Window;
        dgvChiTiet.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvChiTiet.Location = new Point(550, 104);
        dgvChiTiet.MultiSelect = false;
        dgvChiTiet.Name = "dgvChiTiet";
        dgvChiTiet.ReadOnly = true;
        dgvChiTiet.RowHeadersVisible = false;
        dgvChiTiet.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvChiTiet.Size = new Size(538, 220);
        dgvChiTiet.TabIndex = 11;
        // 
        // btnXoaDong
        // 
        btnXoaDong.Location = new Point(550, 335);
        btnXoaDong.Name = "btnXoaDong";
        btnXoaDong.Size = new Size(100, 30);
        btnXoaDong.TabIndex = 12;
        btnXoaDong.Text = "Xóa dòng";
        btnXoaDong.UseVisualStyleBackColor = true;
        btnXoaDong.Click += btnXoaDong_Click;
        // 
        // lblTongTienTieuDe
        // 
        lblTongTienTieuDe.AutoSize = true;
        lblTongTienTieuDe.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblTongTienTieuDe.Location = new Point(665, 342);
        lblTongTienTieuDe.Name = "lblTongTienTieuDe";
        lblTongTienTieuDe.TabIndex = 13;
        lblTongTienTieuDe.Text = "Tổng tiền:";
        // 
        // lblTongTien
        // 
        lblTongTien.AutoSize = true;
        lblTongTien.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblTongTien.ForeColor = Color.Firebrick;
        lblTongTien.Location = new Point(735, 335);
        lblTongTien.Name = "lblTongTien";
        lblTongTien.TabIndex = 14;
        lblTongTien.Text = "0 ₫";
        // 
        // btnLuuPhieu
        // 
        btnLuuPhieu.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnLuuPhieu.Location = new Point(938, 333);
        btnLuuPhieu.Name = "btnLuuPhieu";
        btnLuuPhieu.Size = new Size(150, 36);
        btnLuuPhieu.TabIndex = 15;
        btnLuuPhieu.Text = "Lưu phiếu nhập";
        btnLuuPhieu.UseVisualStyleBackColor = true;
        btnLuuPhieu.Click += btnLuuPhieu_Click;
        // 
        // lblPhieuNhap
        // 
        lblPhieuNhap.AutoSize = true;
        lblPhieuNhap.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblPhieuNhap.Location = new Point(550, 385);
        lblPhieuNhap.Name = "lblPhieuNhap";
        lblPhieuNhap.TabIndex = 16;
        lblPhieuNhap.Text = "Phiếu nhập gần đây";
        // 
        // dgvPhieuNhap
        // 
        dgvPhieuNhap.AllowUserToAddRows = false;
        dgvPhieuNhap.AllowUserToDeleteRows = false;
        dgvPhieuNhap.AllowUserToResizeRows = false;
        dgvPhieuNhap.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvPhieuNhap.BackgroundColor = SystemColors.Window;
        dgvPhieuNhap.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvPhieuNhap.Location = new Point(550, 407);
        dgvPhieuNhap.MultiSelect = false;
        dgvPhieuNhap.Name = "dgvPhieuNhap";
        dgvPhieuNhap.ReadOnly = true;
        dgvPhieuNhap.RowHeadersVisible = false;
        dgvPhieuNhap.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvPhieuNhap.Size = new Size(538, 208);
        dgvPhieuNhap.TabIndex = 17;
        // 
        // frmNhapHang
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1100, 640);
        Controls.Add(dgvPhieuNhap);
        Controls.Add(lblPhieuNhap);
        Controls.Add(btnLuuPhieu);
        Controls.Add(lblTongTien);
        Controls.Add(lblTongTienTieuDe);
        Controls.Add(btnXoaDong);
        Controls.Add(dgvChiTiet);
        Controls.Add(lblChiTiet);
        Controls.Add(btnThemVaoPhieu);
        Controls.Add(nudGiaNhap);
        Controls.Add(lblGiaNhap);
        Controls.Add(nudSoLuong);
        Controls.Add(lblSoLuong);
        Controls.Add(dgvSanPham);
        Controls.Add(btnTimSanPham);
        Controls.Add(txtTimSanPham);
        Controls.Add(lblSanPham);
        Controls.Add(grpPhieu);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "frmNhapHang";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Nhập hàng";
        Load += frmNhapHang_Load;
        FormClosing += frm_FormClosing;
        grpPhieu.ResumeLayout(false);
        grpPhieu.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvSanPham).EndInit();
        ((System.ComponentModel.ISupportInitialize)nudSoLuong).EndInit();
        ((System.ComponentModel.ISupportInitialize)nudGiaNhap).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvChiTiet).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvPhieuNhap).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private GroupBox grpPhieu;
    private Label lblNhaCungCap;
    private TextBox txtNhaCungCap;
    private Label lblGhiChu;
    private TextBox txtGhiChu;
    private Label lblSanPham;
    private TextBox txtTimSanPham;
    private Button btnTimSanPham;
    private DataGridView dgvSanPham;
    private Label lblSoLuong;
    private NumericUpDown nudSoLuong;
    private Label lblGiaNhap;
    private NumericUpDown nudGiaNhap;
    private Button btnThemVaoPhieu;
    private Label lblChiTiet;
    private DataGridView dgvChiTiet;
    private Button btnXoaDong;
    private Label lblTongTienTieuDe;
    private Label lblTongTien;
    private Button btnLuuPhieu;
    private Label lblPhieuNhap;
    private DataGridView dgvPhieuNhap;
}
