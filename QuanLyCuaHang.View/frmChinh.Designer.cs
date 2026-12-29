namespace QuanLyCuaHang.View;

partial class frmChinh
{
    /// <summary>Required designer variable.</summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>Clean up any resources being used.</summary>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        menuStrip = new MenuStrip();
        mnuDanhMuc = new ToolStripMenuItem();
        mnuSanPham = new ToolStripMenuItem();
        mnuHang = new ToolStripMenuItem();
        mnuNhapHang = new ToolStripMenuItem();
        mnuKhachHang = new ToolStripMenuItem();
        mnuBanHangGoc = new ToolStripMenuItem();
        mnuBanHang = new ToolStripMenuItem();
        mnuHoaDon = new ToolStripMenuItem();
        mnuThoat = new ToolStripMenuItem();
        lblTieuDe = new Label();
        lblHuongDan = new Label();
        btnBanHang = new Button();
        btnSanPham = new Button();
        btnKhachHang = new Button();
        btnHoaDon = new Button();
        btnNhapHang = new Button();
        btnHang = new Button();
        menuStrip.SuspendLayout();
        SuspendLayout();
        // 
        // menuStrip
        // 
        menuStrip.Items.AddRange(new ToolStripItem[] { mnuDanhMuc, mnuBanHangGoc, mnuThoat });
        menuStrip.Location = new Point(0, 0);
        menuStrip.Name = "menuStrip";
        menuStrip.Size = new Size(1100, 24);
        menuStrip.TabIndex = 0;
        // 
        // mnuDanhMuc
        // 
        mnuDanhMuc.DropDownItems.AddRange(new ToolStripItem[] { mnuSanPham, mnuHang, mnuNhapHang, mnuKhachHang });
        mnuDanhMuc.Name = "mnuDanhMuc";
        mnuDanhMuc.Text = "&Danh mục";
        // 
        // mnuSanPham
        // 
        mnuSanPham.Name = "mnuSanPham";
        mnuSanPham.Text = "&Sản phẩm";
        mnuSanPham.Click += mnuSanPham_Click;
        // 
        // mnuHang
        // 
        mnuHang.Name = "mnuHang";
        mnuHang.Text = "&Hãng";
        mnuHang.Click += mnuHang_Click;
        // 
        // mnuNhapHang
        // 
        mnuNhapHang.Name = "mnuNhapHang";
        mnuNhapHang.Text = "&Nhập hàng";
        mnuNhapHang.Click += mnuNhapHang_Click;
        // 
        // mnuKhachHang
        // 
        mnuKhachHang.Name = "mnuKhachHang";
        mnuKhachHang.Text = "&Khách hàng";
        mnuKhachHang.Click += mnuKhachHang_Click;
        // 
        // mnuBanHangGoc
        // 
        mnuBanHangGoc.DropDownItems.AddRange(new ToolStripItem[] { mnuBanHang, mnuHoaDon });
        mnuBanHangGoc.Name = "mnuBanHangGoc";
        mnuBanHangGoc.Text = "&Bán hàng";
        // 
        // mnuBanHang
        // 
        mnuBanHang.Name = "mnuBanHang";
        mnuBanHang.Text = "&Lập hóa đơn";
        mnuBanHang.Click += mnuBanHang_Click;
        // 
        // mnuHoaDon
        // 
        mnuHoaDon.Name = "mnuHoaDon";
        mnuHoaDon.Text = "&Tra cứu hóa đơn";
        mnuHoaDon.Click += mnuHoaDon_Click;
        // 
        // mnuThoat
        // 
        mnuThoat.Name = "mnuThoat";
        mnuThoat.Text = "T&hoát";
        mnuThoat.Click += mnuThoat_Click;
        // 
        // lblTieuDe
        // 
        lblTieuDe.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        lblTieuDe.Location = new Point(12, 215);
        lblTieuDe.Name = "lblTieuDe";
        lblTieuDe.Size = new Size(1076, 40);
        lblTieuDe.TabIndex = 1;
        lblTieuDe.Text = "CỬA HÀNG ĐIỆN THOẠI - LAPTOP";
        lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblHuongDan
        // 
        lblHuongDan.Location = new Point(12, 260);
        lblHuongDan.Name = "lblHuongDan";
        lblHuongDan.Size = new Size(1076, 23);
        lblHuongDan.TabIndex = 2;
        lblHuongDan.Text = "Chọn chức năng bên dưới hoặc trên thanh menu.";
        lblHuongDan.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // btnBanHang
        // 
        btnBanHang.Location = new Point(310, 305);
        btnBanHang.Name = "btnBanHang";
        btnBanHang.Size = new Size(230, 60);
        btnBanHang.TabIndex = 3;
        btnBanHang.Text = "Lập hóa đơn bán hàng";
        btnBanHang.UseVisualStyleBackColor = true;
        btnBanHang.Click += mnuBanHang_Click;
        // 
        // btnSanPham
        // 
        btnSanPham.Location = new Point(560, 305);
        btnSanPham.Name = "btnSanPham";
        btnSanPham.Size = new Size(230, 60);
        btnSanPham.TabIndex = 4;
        btnSanPham.Text = "Quản lý sản phẩm";
        btnSanPham.UseVisualStyleBackColor = true;
        btnSanPham.Click += mnuSanPham_Click;
        // 
        // btnKhachHang
        // 
        btnKhachHang.Location = new Point(310, 380);
        btnKhachHang.Name = "btnKhachHang";
        btnKhachHang.Size = new Size(230, 60);
        btnKhachHang.TabIndex = 5;
        btnKhachHang.Text = "Quản lý khách hàng";
        btnKhachHang.UseVisualStyleBackColor = true;
        btnKhachHang.Click += mnuKhachHang_Click;
        // 
        // btnHoaDon
        // 
        btnHoaDon.Location = new Point(560, 380);
        btnHoaDon.Name = "btnHoaDon";
        btnHoaDon.Size = new Size(230, 60);
        btnHoaDon.TabIndex = 6;
        btnHoaDon.Text = "Tra cứu hóa đơn";
        btnHoaDon.UseVisualStyleBackColor = true;
        btnHoaDon.Click += mnuHoaDon_Click;
        // 
        // btnNhapHang
        // 
        btnNhapHang.Location = new Point(310, 455);
        btnNhapHang.Name = "btnNhapHang";
        btnNhapHang.Size = new Size(230, 60);
        btnNhapHang.TabIndex = 7;
        btnNhapHang.Text = "Nhập hàng";
        btnNhapHang.UseVisualStyleBackColor = true;
        btnNhapHang.Click += mnuNhapHang_Click;
        // 
        // btnHang
        // 
        btnHang.Location = new Point(560, 455);
        btnHang.Name = "btnHang";
        btnHang.Size = new Size(230, 60);
        btnHang.TabIndex = 8;
        btnHang.Text = "Quản lý hãng";
        btnHang.UseVisualStyleBackColor = true;
        btnHang.Click += mnuHang_Click;
        // 
        // frmChinh
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1100, 640);
        Controls.Add(btnHang);
        Controls.Add(btnNhapHang);
        Controls.Add(btnHoaDon);
        Controls.Add(btnKhachHang);
        Controls.Add(btnSanPham);
        Controls.Add(btnBanHang);
        Controls.Add(lblHuongDan);
        Controls.Add(lblTieuDe);
        Controls.Add(menuStrip);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MainMenuStrip = menuStrip;
        MaximizeBox = false;
        Name = "frmChinh";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Quản lý cửa hàng điện thoại - laptop";
        menuStrip.ResumeLayout(false);
        menuStrip.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private MenuStrip menuStrip;
    private ToolStripMenuItem mnuDanhMuc;
    private ToolStripMenuItem mnuSanPham;
    private ToolStripMenuItem mnuHang;
    private ToolStripMenuItem mnuNhapHang;
    private ToolStripMenuItem mnuKhachHang;
    private ToolStripMenuItem mnuBanHangGoc;
    private ToolStripMenuItem mnuBanHang;
    private ToolStripMenuItem mnuHoaDon;
    private ToolStripMenuItem mnuThoat;
    private Label lblTieuDe;
    private Label lblHuongDan;
    private Button btnBanHang;
    private Button btnSanPham;
    private Button btnKhachHang;
    private Button btnHoaDon;
    private Button btnNhapHang;
    private Button btnHang;
}
