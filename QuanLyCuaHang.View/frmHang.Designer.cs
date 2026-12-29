namespace QuanLyCuaHang.View;

partial class frmHang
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
        dgvHang = new DataGridView();
        lblMaHang = new Label();
        txtMaHang = new TextBox();
        lblTenHang = new Label();
        txtTenHang = new TextBox();
        lblQuocGia = new Label();
        txtQuocGia = new TextBox();
        btnThemMoi = new Button();
        btnLuu = new Button();
        btnXoa = new Button();
        btnDong = new Button();
        ((System.ComponentModel.ISupportInitialize)dgvHang).BeginInit();
        SuspendLayout();
        // 
        // dgvHang
        // 
        dgvHang.AllowUserToAddRows = false;
        dgvHang.AllowUserToDeleteRows = false;
        dgvHang.AllowUserToResizeRows = false;
        dgvHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvHang.BackgroundColor = SystemColors.Window;
        dgvHang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvHang.Location = new Point(12, 12);
        dgvHang.MultiSelect = false;
        dgvHang.Name = "dgvHang";
        dgvHang.ReadOnly = true;
        dgvHang.RowHeadersVisible = false;
        dgvHang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvHang.Size = new Size(1076, 485);
        dgvHang.TabIndex = 0;
        dgvHang.SelectionChanged += dgvHang_SelectionChanged;
        // 
        // lblMaHang
        // 
        lblMaHang.AutoSize = true;
        lblMaHang.Location = new Point(12, 518);
        lblMaHang.Name = "lblMaHang";
        lblMaHang.TabIndex = 1;
        lblMaHang.Text = "Mã hãng:";
        // 
        // txtMaHang
        // 
        txtMaHang.Location = new Point(100, 515);
        txtMaHang.Name = "txtMaHang";
        txtMaHang.ReadOnly = true;
        txtMaHang.Size = new Size(120, 23);
        txtMaHang.TabIndex = 2;
        // 
        // lblTenHang
        // 
        lblTenHang.AutoSize = true;
        lblTenHang.Location = new Point(240, 518);
        lblTenHang.Name = "lblTenHang";
        lblTenHang.TabIndex = 3;
        lblTenHang.Text = "Tên hãng:";
        // 
        // txtTenHang
        // 
        txtTenHang.Location = new Point(320, 515);
        txtTenHang.Name = "txtTenHang";
        txtTenHang.Size = new Size(768, 23);
        txtTenHang.TabIndex = 4;
        // 
        // lblQuocGia
        // 
        lblQuocGia.AutoSize = true;
        lblQuocGia.Location = new Point(12, 553);
        lblQuocGia.Name = "lblQuocGia";
        lblQuocGia.TabIndex = 5;
        lblQuocGia.Text = "Quốc gia:";
        // 
        // txtQuocGia
        // 
        txtQuocGia.Location = new Point(100, 550);
        txtQuocGia.Name = "txtQuocGia";
        txtQuocGia.Size = new Size(250, 23);
        txtQuocGia.TabIndex = 6;
        // 
        // btnThemMoi
        // 
        btnThemMoi.Location = new Point(12, 595);
        btnThemMoi.Name = "btnThemMoi";
        btnThemMoi.Size = new Size(100, 30);
        btnThemMoi.TabIndex = 7;
        btnThemMoi.Text = "Thêm mới";
        btnThemMoi.UseVisualStyleBackColor = true;
        btnThemMoi.Click += btnThemMoi_Click;
        // 
        // btnLuu
        // 
        btnLuu.Location = new Point(120, 595);
        btnLuu.Name = "btnLuu";
        btnLuu.Size = new Size(100, 30);
        btnLuu.TabIndex = 8;
        btnLuu.Text = "Lưu";
        btnLuu.UseVisualStyleBackColor = true;
        btnLuu.Click += btnLuu_Click;
        // 
        // btnXoa
        // 
        btnXoa.Location = new Point(228, 595);
        btnXoa.Name = "btnXoa";
        btnXoa.Size = new Size(100, 30);
        btnXoa.TabIndex = 9;
        btnXoa.Text = "Xóa";
        btnXoa.UseVisualStyleBackColor = true;
        btnXoa.Click += btnXoa_Click;
        // 
        // btnDong
        // 
        btnDong.Location = new Point(988, 595);
        btnDong.Name = "btnDong";
        btnDong.Size = new Size(100, 30);
        btnDong.TabIndex = 10;
        btnDong.Text = "Đóng";
        btnDong.UseVisualStyleBackColor = true;
        btnDong.Click += btnDong_Click;
        // 
        // frmHang
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1100, 640);
        Controls.Add(btnDong);
        Controls.Add(btnXoa);
        Controls.Add(btnLuu);
        Controls.Add(btnThemMoi);
        Controls.Add(txtQuocGia);
        Controls.Add(lblQuocGia);
        Controls.Add(txtTenHang);
        Controls.Add(lblTenHang);
        Controls.Add(txtMaHang);
        Controls.Add(lblMaHang);
        Controls.Add(dgvHang);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "frmHang";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Quản lý hãng";
        Load += frmHang_Load;
        FormClosing += frm_FormClosing;
        ((System.ComponentModel.ISupportInitialize)dgvHang).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private DataGridView dgvHang;
    private Label lblMaHang;
    private TextBox txtMaHang;
    private Label lblTenHang;
    private TextBox txtTenHang;
    private Label lblQuocGia;
    private TextBox txtQuocGia;
    private Button btnThemMoi;
    private Button btnLuu;
    private Button btnXoa;
    private Button btnDong;
}
