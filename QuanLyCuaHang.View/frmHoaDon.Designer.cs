namespace QuanLyCuaHang.View;

partial class frmHoaDon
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
        lblTuNgay = new Label();
        dtpTuNgay = new DateTimePicker();
        lblDenNgay = new Label();
        dtpDenNgay = new DateTimePicker();
        btnXem = new Button();
        dgvHoaDon = new DataGridView();
        lblChiTiet = new Label();
        dgvChiTiet = new DataGridView();
        lblTongKet = new Label();
        ((System.ComponentModel.ISupportInitialize)dgvHoaDon).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvChiTiet).BeginInit();
        SuspendLayout();
        // 
        // lblTuNgay
        // 
        lblTuNgay.AutoSize = true;
        lblTuNgay.Location = new Point(12, 16);
        lblTuNgay.Name = "lblTuNgay";
        lblTuNgay.TabIndex = 0;
        lblTuNgay.Text = "Từ ngày:";
        // 
        // dtpTuNgay
        // 
        dtpTuNgay.Format = DateTimePickerFormat.Short;
        dtpTuNgay.Location = new Point(75, 12);
        dtpTuNgay.Name = "dtpTuNgay";
        dtpTuNgay.Size = new Size(130, 23);
        dtpTuNgay.TabIndex = 1;
        // 
        // lblDenNgay
        // 
        lblDenNgay.AutoSize = true;
        lblDenNgay.Location = new Point(220, 16);
        lblDenNgay.Name = "lblDenNgay";
        lblDenNgay.TabIndex = 2;
        lblDenNgay.Text = "Đến ngày:";
        // 
        // dtpDenNgay
        // 
        dtpDenNgay.Format = DateTimePickerFormat.Short;
        dtpDenNgay.Location = new Point(285, 12);
        dtpDenNgay.Name = "dtpDenNgay";
        dtpDenNgay.Size = new Size(130, 23);
        dtpDenNgay.TabIndex = 3;
        // 
        // btnXem
        // 
        btnXem.Location = new Point(430, 10);
        btnXem.Name = "btnXem";
        btnXem.Size = new Size(85, 27);
        btnXem.TabIndex = 4;
        btnXem.Text = "Xem";
        btnXem.UseVisualStyleBackColor = true;
        btnXem.Click += btnXem_Click;
        // 
        // dgvHoaDon
        // 
        dgvHoaDon.AllowUserToAddRows = false;
        dgvHoaDon.AllowUserToDeleteRows = false;
        dgvHoaDon.AllowUserToResizeRows = false;
        dgvHoaDon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvHoaDon.BackgroundColor = SystemColors.Window;
        dgvHoaDon.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvHoaDon.Location = new Point(12, 48);
        dgvHoaDon.MultiSelect = false;
        dgvHoaDon.Name = "dgvHoaDon";
        dgvHoaDon.ReadOnly = true;
        dgvHoaDon.RowHeadersVisible = false;
        dgvHoaDon.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvHoaDon.Size = new Size(1076, 260);
        dgvHoaDon.TabIndex = 5;
        dgvHoaDon.SelectionChanged += dgvHoaDon_SelectionChanged;
        // 
        // lblChiTiet
        // 
        lblChiTiet.AutoSize = true;
        lblChiTiet.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblChiTiet.Location = new Point(12, 320);
        lblChiTiet.Name = "lblChiTiet";
        lblChiTiet.TabIndex = 6;
        lblChiTiet.Text = "Chi tiết hóa đơn";
        // 
        // dgvChiTiet
        // 
        dgvChiTiet.AllowUserToAddRows = false;
        dgvChiTiet.AllowUserToDeleteRows = false;
        dgvChiTiet.AllowUserToResizeRows = false;
        dgvChiTiet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvChiTiet.BackgroundColor = SystemColors.Window;
        dgvChiTiet.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvChiTiet.Location = new Point(12, 342);
        dgvChiTiet.MultiSelect = false;
        dgvChiTiet.Name = "dgvChiTiet";
        dgvChiTiet.ReadOnly = true;
        dgvChiTiet.RowHeadersVisible = false;
        dgvChiTiet.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvChiTiet.Size = new Size(1076, 250);
        dgvChiTiet.TabIndex = 7;
        // 
        // lblTongKet
        // 
        lblTongKet.AutoSize = true;
        lblTongKet.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblTongKet.Location = new Point(12, 605);
        lblTongKet.Name = "lblTongKet";
        lblTongKet.TabIndex = 8;
        lblTongKet.Text = "";
        // 
        // frmHoaDon
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1100, 640);
        Controls.Add(lblTongKet);
        Controls.Add(dgvChiTiet);
        Controls.Add(lblChiTiet);
        Controls.Add(dgvHoaDon);
        Controls.Add(btnXem);
        Controls.Add(dtpDenNgay);
        Controls.Add(lblDenNgay);
        Controls.Add(dtpTuNgay);
        Controls.Add(lblTuNgay);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "frmHoaDon";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Tra cứu hóa đơn";
        Load += frmHoaDon_Load;
        FormClosing += frm_FormClosing;
        ((System.ComponentModel.ISupportInitialize)dgvHoaDon).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvChiTiet).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblTuNgay;
    private DateTimePicker dtpTuNgay;
    private Label lblDenNgay;
    private DateTimePicker dtpDenNgay;
    private Button btnXem;
    private DataGridView dgvHoaDon;
    private Label lblChiTiet;
    private DataGridView dgvChiTiet;
    private Label lblTongKet;
}
