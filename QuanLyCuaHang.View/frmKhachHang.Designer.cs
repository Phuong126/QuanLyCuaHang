namespace QuanLyCuaHang.View;

partial class frmKhachHang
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
        btnTim = new Button();
        dgvKhachHang = new DataGridView();
        grpThongTin = new GroupBox();
        lblMaKhachHang = new Label();
        txtMaKhachHang = new TextBox();
        lblHoTen = new Label();
        txtHoTen = new TextBox();
        lblSoDienThoai = new Label();
        txtSoDienThoai = new TextBox();
        lblEmail = new Label();
        txtEmail = new TextBox();
        lblDiaChi = new Label();
        txtDiaChi = new TextBox();
        btnThemMoi = new Button();
        btnLuu = new Button();
        btnXoa = new Button();
        btnDong = new Button();
        grpThongTin.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvKhachHang).BeginInit();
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
        txtTimKiem.PlaceholderText = "Mã, họ tên hoặc số điện thoại";
        txtTimKiem.Size = new Size(300, 23);
        txtTimKiem.TabIndex = 1;
        txtTimKiem.KeyDown += txtTimKiem_KeyDown;
        // 
        // btnTim
        // 
        btnTim.Location = new Point(392, 10);
        btnTim.Name = "btnTim";
        btnTim.Size = new Size(85, 27);
        btnTim.TabIndex = 2;
        btnTim.Text = "Tìm";
        btnTim.UseVisualStyleBackColor = true;
        btnTim.Click += btnTim_Click;
        // 
        // dgvKhachHang
        // 
        dgvKhachHang.AllowUserToAddRows = false;
        dgvKhachHang.AllowUserToDeleteRows = false;
        dgvKhachHang.AllowUserToResizeRows = false;
        dgvKhachHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvKhachHang.BackgroundColor = SystemColors.Window;
        dgvKhachHang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvKhachHang.Location = new Point(12, 48);
        dgvKhachHang.MultiSelect = false;
        dgvKhachHang.Name = "dgvKhachHang";
        dgvKhachHang.ReadOnly = true;
        dgvKhachHang.RowHeadersVisible = false;
        dgvKhachHang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvKhachHang.Size = new Size(1076, 385);
        dgvKhachHang.TabIndex = 3;
        dgvKhachHang.SelectionChanged += dgvKhachHang_SelectionChanged;
        // 
        // grpThongTin
        // 
        grpThongTin.Controls.Add(txtDiaChi);
        grpThongTin.Controls.Add(lblDiaChi);
        grpThongTin.Controls.Add(txtEmail);
        grpThongTin.Controls.Add(lblEmail);
        grpThongTin.Controls.Add(txtSoDienThoai);
        grpThongTin.Controls.Add(lblSoDienThoai);
        grpThongTin.Controls.Add(txtHoTen);
        grpThongTin.Controls.Add(lblHoTen);
        grpThongTin.Controls.Add(txtMaKhachHang);
        grpThongTin.Controls.Add(lblMaKhachHang);
        grpThongTin.Location = new Point(12, 443);
        grpThongTin.Name = "grpThongTin";
        grpThongTin.Size = new Size(1076, 140);
        grpThongTin.TabIndex = 4;
        grpThongTin.Text = "Thông tin khách hàng";
        // 
        // lblMaKhachHang
        // 
        lblMaKhachHang.AutoSize = true;
        lblMaKhachHang.Location = new Point(15, 33);
        lblMaKhachHang.Name = "lblMaKhachHang";
        lblMaKhachHang.TabIndex = 0;
        lblMaKhachHang.Text = "Mã KH:";
        // 
        // txtMaKhachHang
        // 
        txtMaKhachHang.Location = new Point(100, 30);
        txtMaKhachHang.Name = "txtMaKhachHang";
        txtMaKhachHang.PlaceholderText = "Tự cấp";
        txtMaKhachHang.ReadOnly = true;
        txtMaKhachHang.Size = new Size(120, 23);
        txtMaKhachHang.TabIndex = 1;
        // 
        // lblHoTen
        // 
        lblHoTen.AutoSize = true;
        lblHoTen.Location = new Point(240, 33);
        lblHoTen.Name = "lblHoTen";
        lblHoTen.TabIndex = 2;
        lblHoTen.Text = "Họ tên:";
        // 
        // txtHoTen
        // 
        txtHoTen.Location = new Point(320, 30);
        txtHoTen.Name = "txtHoTen";
        txtHoTen.Size = new Size(400, 23);
        txtHoTen.TabIndex = 3;
        // 
        // lblSoDienThoai
        // 
        lblSoDienThoai.AutoSize = true;
        lblSoDienThoai.Location = new Point(740, 33);
        lblSoDienThoai.Name = "lblSoDienThoai";
        lblSoDienThoai.TabIndex = 4;
        lblSoDienThoai.Text = "Điện thoại:";
        // 
        // txtSoDienThoai
        // 
        txtSoDienThoai.Location = new Point(820, 30);
        txtSoDienThoai.MaxLength = 10;
        txtSoDienThoai.Name = "txtSoDienThoai";
        txtSoDienThoai.Size = new Size(150, 23);
        txtSoDienThoai.TabIndex = 5;
        // 
        // lblEmail
        // 
        lblEmail.AutoSize = true;
        lblEmail.Location = new Point(15, 68);
        lblEmail.Name = "lblEmail";
        lblEmail.TabIndex = 6;
        lblEmail.Text = "Email:";
        // 
        // txtEmail
        // 
        txtEmail.Location = new Point(100, 65);
        txtEmail.Name = "txtEmail";
        txtEmail.Size = new Size(250, 23);
        txtEmail.TabIndex = 7;
        // 
        // lblDiaChi
        // 
        lblDiaChi.AutoSize = true;
        lblDiaChi.Location = new Point(15, 103);
        lblDiaChi.Name = "lblDiaChi";
        lblDiaChi.TabIndex = 8;
        lblDiaChi.Text = "Địa chỉ:";
        // 
        // txtDiaChi
        // 
        txtDiaChi.Location = new Point(100, 100);
        txtDiaChi.Name = "txtDiaChi";
        txtDiaChi.Size = new Size(960, 23);
        txtDiaChi.TabIndex = 9;
        // 
        // btnThemMoi
        // 
        btnThemMoi.Location = new Point(12, 595);
        btnThemMoi.Name = "btnThemMoi";
        btnThemMoi.Size = new Size(100, 30);
        btnThemMoi.TabIndex = 5;
        btnThemMoi.Text = "Thêm mới";
        btnThemMoi.UseVisualStyleBackColor = true;
        btnThemMoi.Click += btnThemMoi_Click;
        // 
        // btnLuu
        // 
        btnLuu.Location = new Point(120, 595);
        btnLuu.Name = "btnLuu";
        btnLuu.Size = new Size(100, 30);
        btnLuu.TabIndex = 6;
        btnLuu.Text = "Lưu";
        btnLuu.UseVisualStyleBackColor = true;
        btnLuu.Click += btnLuu_Click;
        // 
        // btnXoa
        // 
        btnXoa.Location = new Point(228, 595);
        btnXoa.Name = "btnXoa";
        btnXoa.Size = new Size(100, 30);
        btnXoa.TabIndex = 7;
        btnXoa.Text = "Xóa";
        btnXoa.UseVisualStyleBackColor = true;
        btnXoa.Click += btnXoa_Click;
        // 
        // btnDong
        // 
        btnDong.Location = new Point(988, 595);
        btnDong.Name = "btnDong";
        btnDong.Size = new Size(100, 30);
        btnDong.TabIndex = 8;
        btnDong.Text = "Đóng";
        btnDong.UseVisualStyleBackColor = true;
        btnDong.Click += btnDong_Click;
        // 
        // frmKhachHang
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1100, 640);
        Controls.Add(btnDong);
        Controls.Add(btnXoa);
        Controls.Add(btnLuu);
        Controls.Add(btnThemMoi);
        Controls.Add(grpThongTin);
        Controls.Add(dgvKhachHang);
        Controls.Add(btnTim);
        Controls.Add(txtTimKiem);
        Controls.Add(lblTimKiem);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "frmKhachHang";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Quản lý khách hàng";
        Load += frmKhachHang_Load;
        FormClosing += frm_FormClosing;
        grpThongTin.ResumeLayout(false);
        grpThongTin.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvKhachHang).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblTimKiem;
    private TextBox txtTimKiem;
    private Button btnTim;
    private DataGridView dgvKhachHang;
    private GroupBox grpThongTin;
    private Label lblMaKhachHang;
    private TextBox txtMaKhachHang;
    private Label lblHoTen;
    private TextBox txtHoTen;
    private Label lblSoDienThoai;
    private TextBox txtSoDienThoai;
    private Label lblEmail;
    private TextBox txtEmail;
    private Label lblDiaChi;
    private TextBox txtDiaChi;
    private Button btnThemMoi;
    private Button btnLuu;
    private Button btnXoa;
    private Button btnDong;
}
