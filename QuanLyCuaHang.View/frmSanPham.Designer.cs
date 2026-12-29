namespace QuanLyCuaHang.View;

partial class frmSanPham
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
        lblTimKiem = new Label();
        txtTimKiem = new TextBox();
        lblLocHang = new Label();
        cboLocHang = new ComboBox();
        lblLocLoai = new Label();
        cboLocLoai = new ComboBox();
        btnTim = new Button();
        dgvSanPham = new DataGridView();
        grpThongTin = new GroupBox();
        lblMaSanPham = new Label();
        txtMaSanPham = new TextBox();
        lblTenSanPham = new Label();
        txtTenSanPham = new TextBox();
        chkDangKinhDoanh = new CheckBox();
        lblHang = new Label();
        cboHang = new ComboBox();
        lblLoai = new Label();
        cboLoai = new ComboBox();
        btnQuanLyHang = new Button();
        lblGia = new Label();
        nudGia = new NumericUpDown();
        lblSoLuong = new Label();
        nudSoLuong = new NumericUpDown();
        lblCauHinh = new Label();
        txtCauHinh = new TextBox();
        btnThemMoi = new Button();
        btnLuu = new Button();
        btnXoa = new Button();
        btnLamMoi = new Button();
        lblTrangThai = new Label();
        grpThongTin.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvSanPham).BeginInit();
        ((System.ComponentModel.ISupportInitialize)nudGia).BeginInit();
        ((System.ComponentModel.ISupportInitialize)nudSoLuong).BeginInit();
        SuspendLayout();
        // 
        // lblTimKiem
        // 
        lblTimKiem.AutoSize = true;
        lblTimKiem.Location = new Point(12, 16);
        lblTimKiem.Name = "lblTimKiem";
        lblTimKiem.TabIndex = 0;
        lblTimKiem.Text = "Tìm kiếm:";
        // 
        // txtTimKiem
        // 
        txtTimKiem.Location = new Point(80, 12);
        txtTimKiem.Name = "txtTimKiem";
        txtTimKiem.PlaceholderText = "Mã hoặc tên sản phẩm";
        txtTimKiem.Size = new Size(230, 23);
        txtTimKiem.TabIndex = 1;
        txtTimKiem.KeyDown += txtTimKiem_KeyDown;
        // 
        // lblLocHang
        // 
        lblLocHang.AutoSize = true;
        lblLocHang.Location = new Point(325, 16);
        lblLocHang.Name = "lblLocHang";
        lblLocHang.TabIndex = 2;
        lblLocHang.Text = "Hãng:";
        // 
        // cboLocHang
        // 
        cboLocHang.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocHang.FormattingEnabled = true;
        cboLocHang.Location = new Point(368, 12);
        cboLocHang.Name = "cboLocHang";
        cboLocHang.Size = new Size(150, 23);
        cboLocHang.TabIndex = 3;
        // 
        // lblLocLoai
        // 
        lblLocLoai.AutoSize = true;
        lblLocLoai.Location = new Point(533, 16);
        lblLocLoai.Name = "lblLocLoai";
        lblLocLoai.TabIndex = 4;
        lblLocLoai.Text = "Loại:";
        // 
        // cboLocLoai
        // 
        cboLocLoai.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocLoai.FormattingEnabled = true;
        cboLocLoai.Location = new Point(572, 12);
        cboLocLoai.Name = "cboLocLoai";
        cboLocLoai.Size = new Size(130, 23);
        cboLocLoai.TabIndex = 5;
        // 
        // btnTim
        // 
        btnTim.Location = new Point(717, 10);
        btnTim.Name = "btnTim";
        btnTim.Size = new Size(85, 27);
        btnTim.TabIndex = 6;
        btnTim.Text = "Tìm";
        btnTim.UseVisualStyleBackColor = true;
        btnTim.Click += btnTim_Click;
        // 
        // dgvSanPham
        // 
        dgvSanPham.AllowUserToAddRows = false;
        dgvSanPham.AllowUserToDeleteRows = false;
        dgvSanPham.AllowUserToResizeRows = false;
        dgvSanPham.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvSanPham.BackgroundColor = SystemColors.Window;
        dgvSanPham.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvSanPham.Location = new Point(12, 48);
        dgvSanPham.MultiSelect = false;
        dgvSanPham.Name = "dgvSanPham";
        dgvSanPham.ReadOnly = true;
        dgvSanPham.RowHeadersVisible = false;
        dgvSanPham.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvSanPham.Size = new Size(1076, 350);
        dgvSanPham.TabIndex = 7;
        dgvSanPham.SelectionChanged += dgvSanPham_SelectionChanged;
        // 
        // grpThongTin
        // 
        grpThongTin.Controls.Add(txtCauHinh);
        grpThongTin.Controls.Add(lblCauHinh);
        grpThongTin.Controls.Add(nudSoLuong);
        grpThongTin.Controls.Add(lblSoLuong);
        grpThongTin.Controls.Add(nudGia);
        grpThongTin.Controls.Add(lblGia);
        grpThongTin.Controls.Add(btnQuanLyHang);
        grpThongTin.Controls.Add(cboLoai);
        grpThongTin.Controls.Add(lblLoai);
        grpThongTin.Controls.Add(cboHang);
        grpThongTin.Controls.Add(lblHang);
        grpThongTin.Controls.Add(chkDangKinhDoanh);
        grpThongTin.Controls.Add(txtTenSanPham);
        grpThongTin.Controls.Add(lblTenSanPham);
        grpThongTin.Controls.Add(txtMaSanPham);
        grpThongTin.Controls.Add(lblMaSanPham);
        grpThongTin.Location = new Point(12, 408);
        grpThongTin.Name = "grpThongTin";
        grpThongTin.Size = new Size(1076, 175);
        grpThongTin.TabIndex = 8;
        grpThongTin.Text = "Thông tin sản phẩm";
        // 
        // lblMaSanPham
        // 
        lblMaSanPham.AutoSize = true;
        lblMaSanPham.Location = new Point(15, 33);
        lblMaSanPham.Name = "lblMaSanPham";
        lblMaSanPham.TabIndex = 0;
        lblMaSanPham.Text = "Mã sản phẩm:";
        // 
        // txtMaSanPham
        // 
        txtMaSanPham.Location = new Point(110, 30);
        txtMaSanPham.Name = "txtMaSanPham";
        txtMaSanPham.ReadOnly = true;
        txtMaSanPham.Size = new Size(150, 23);
        txtMaSanPham.TabIndex = 1;
        // 
        // lblTenSanPham
        // 
        lblTenSanPham.AutoSize = true;
        lblTenSanPham.Location = new Point(285, 33);
        lblTenSanPham.Name = "lblTenSanPham";
        lblTenSanPham.TabIndex = 2;
        lblTenSanPham.Text = "Tên sản phẩm:";
        // 
        // txtTenSanPham
        // 
        txtTenSanPham.Location = new Point(380, 30);
        txtTenSanPham.Name = "txtTenSanPham";
        txtTenSanPham.Size = new Size(430, 23);
        txtTenSanPham.TabIndex = 3;
        // 
        // chkDangKinhDoanh
        // 
        chkDangKinhDoanh.AutoSize = true;
        chkDangKinhDoanh.CheckState = CheckState.Checked;
        chkDangKinhDoanh.Checked = true;
        chkDangKinhDoanh.Location = new Point(840, 32);
        chkDangKinhDoanh.Name = "chkDangKinhDoanh";
        chkDangKinhDoanh.TabIndex = 4;
        chkDangKinhDoanh.Text = "Đang kinh doanh";
        chkDangKinhDoanh.UseVisualStyleBackColor = true;
        // 
        // lblHang
        // 
        lblHang.AutoSize = true;
        lblHang.Location = new Point(15, 68);
        lblHang.Name = "lblHang";
        lblHang.TabIndex = 5;
        lblHang.Text = "Hãng:";
        // 
        // cboHang
        // 
        cboHang.DropDownStyle = ComboBoxStyle.DropDownList;
        cboHang.FormattingEnabled = true;
        cboHang.Location = new Point(110, 65);
        cboHang.Name = "cboHang";
        cboHang.Size = new Size(150, 23);
        cboHang.TabIndex = 6;
        // 
        // lblLoai
        // 
        lblLoai.AutoSize = true;
        lblLoai.Location = new Point(285, 68);
        lblLoai.Name = "lblLoai";
        lblLoai.TabIndex = 7;
        lblLoai.Text = "Loại:";
        // 
        // cboLoai
        // 
        cboLoai.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLoai.FormattingEnabled = true;
        cboLoai.Location = new Point(380, 65);
        cboLoai.Name = "cboLoai";
        cboLoai.Size = new Size(150, 23);
        cboLoai.TabIndex = 8;
        // 
        // btnQuanLyHang
        // 
        btnQuanLyHang.Location = new Point(545, 63);
        btnQuanLyHang.Name = "btnQuanLyHang";
        btnQuanLyHang.Size = new Size(165, 27);
        btnQuanLyHang.TabIndex = 9;
        btnQuanLyHang.Text = "Quản lý hãng...";
        btnQuanLyHang.UseVisualStyleBackColor = true;
        btnQuanLyHang.Click += btnQuanLyHang_Click;
        // 
        // lblGia
        // 
        lblGia.AutoSize = true;
        lblGia.Location = new Point(15, 103);
        lblGia.Name = "lblGia";
        lblGia.TabIndex = 10;
        lblGia.Text = "Giá bán (₫):";
        // 
        // nudGia
        // 
        nudGia.Increment = new decimal(new int[] { 100000, 0, 0, 0 });
        nudGia.Location = new Point(110, 100);
        nudGia.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
        nudGia.Name = "nudGia";
        nudGia.Size = new Size(150, 23);
        nudGia.TabIndex = 11;
        nudGia.TextAlign = HorizontalAlignment.Right;
        nudGia.ThousandsSeparator = true;
        // 
        // lblSoLuong
        // 
        lblSoLuong.AutoSize = true;
        lblSoLuong.Location = new Point(285, 103);
        lblSoLuong.Name = "lblSoLuong";
        lblSoLuong.TabIndex = 12;
        lblSoLuong.Text = "Tồn kho:";
        // 
        // nudSoLuong
        // 
        nudSoLuong.Location = new Point(380, 100);
        nudSoLuong.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
        nudSoLuong.Name = "nudSoLuong";
        nudSoLuong.Size = new Size(100, 23);
        nudSoLuong.TabIndex = 13;
        nudSoLuong.TextAlign = HorizontalAlignment.Right;
        // 
        // lblCauHinh
        // 
        lblCauHinh.AutoSize = true;
        lblCauHinh.Location = new Point(15, 138);
        lblCauHinh.Name = "lblCauHinh";
        lblCauHinh.TabIndex = 14;
        lblCauHinh.Text = "Cấu hình:";
        // 
        // txtCauHinh
        // 
        txtCauHinh.Location = new Point(110, 135);
        txtCauHinh.Name = "txtCauHinh";
        txtCauHinh.Size = new Size(700, 23);
        txtCauHinh.TabIndex = 15;
        // 
        // btnThemMoi
        // 
        btnThemMoi.Location = new Point(12, 595);
        btnThemMoi.Name = "btnThemMoi";
        btnThemMoi.Size = new Size(100, 30);
        btnThemMoi.TabIndex = 9;
        btnThemMoi.Text = "Thêm mới";
        btnThemMoi.UseVisualStyleBackColor = true;
        btnThemMoi.Click += btnThemMoi_Click;
        // 
        // btnLuu
        // 
        btnLuu.Location = new Point(120, 595);
        btnLuu.Name = "btnLuu";
        btnLuu.Size = new Size(100, 30);
        btnLuu.TabIndex = 10;
        btnLuu.Text = "Lưu";
        btnLuu.UseVisualStyleBackColor = true;
        btnLuu.Click += btnLuu_Click;
        // 
        // btnXoa
        // 
        btnXoa.Location = new Point(228, 595);
        btnXoa.Name = "btnXoa";
        btnXoa.Size = new Size(100, 30);
        btnXoa.TabIndex = 11;
        btnXoa.Text = "Xóa";
        btnXoa.UseVisualStyleBackColor = true;
        btnXoa.Click += btnXoa_Click;
        // 
        // btnLamMoi
        // 
        btnLamMoi.Location = new Point(336, 595);
        btnLamMoi.Name = "btnLamMoi";
        btnLamMoi.Size = new Size(100, 30);
        btnLamMoi.TabIndex = 12;
        btnLamMoi.Text = "Làm mới";
        btnLamMoi.UseVisualStyleBackColor = true;
        btnLamMoi.Click += btnLamMoi_Click;
        // 
        // lblTrangThai
        // 
        lblTrangThai.AutoSize = true;
        lblTrangThai.Location = new Point(450, 602);
        lblTrangThai.Name = "lblTrangThai";
        lblTrangThai.TabIndex = 13;
        lblTrangThai.Text = "";
        // 
        // frmSanPham
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1100, 640);
        Controls.Add(lblTrangThai);
        Controls.Add(btnLamMoi);
        Controls.Add(btnXoa);
        Controls.Add(btnLuu);
        Controls.Add(btnThemMoi);
        Controls.Add(grpThongTin);
        Controls.Add(dgvSanPham);
        Controls.Add(btnTim);
        Controls.Add(cboLocLoai);
        Controls.Add(lblLocLoai);
        Controls.Add(cboLocHang);
        Controls.Add(lblLocHang);
        Controls.Add(txtTimKiem);
        Controls.Add(lblTimKiem);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "frmSanPham";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Quản lý sản phẩm";
        Load += frmSanPham_Load;
        FormClosing += frm_FormClosing;
        grpThongTin.ResumeLayout(false);
        grpThongTin.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvSanPham).EndInit();
        ((System.ComponentModel.ISupportInitialize)nudGia).EndInit();
        ((System.ComponentModel.ISupportInitialize)nudSoLuong).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblTimKiem;
    private TextBox txtTimKiem;
    private Label lblLocHang;
    private ComboBox cboLocHang;
    private Label lblLocLoai;
    private ComboBox cboLocLoai;
    private Button btnTim;
    private DataGridView dgvSanPham;
    private GroupBox grpThongTin;
    private Label lblMaSanPham;
    private TextBox txtMaSanPham;
    private Label lblTenSanPham;
    private TextBox txtTenSanPham;
    private CheckBox chkDangKinhDoanh;
    private Label lblHang;
    private ComboBox cboHang;
    private Label lblLoai;
    private ComboBox cboLoai;
    private Button btnQuanLyHang;
    private Label lblGia;
    private NumericUpDown nudGia;
    private Label lblSoLuong;
    private NumericUpDown nudSoLuong;
    private Label lblCauHinh;
    private TextBox txtCauHinh;
    private Button btnThemMoi;
    private Button btnLuu;
    private Button btnXoa;
    private Button btnLamMoi;
    private Label lblTrangThai;
}
