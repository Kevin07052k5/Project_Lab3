namespace Lab3_PJ
{
    partial class frmQuanLyVDV
    {
        private System.ComponentModel.IContainer components = null;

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
            lblTieuDe = new Label();
            grpThongTin = new GroupBox();
            lblMaVDV = new Label();
            txtMaVDV = new TextBox();
            lblTenVDV = new Label();
            txtTenVDV = new TextBox();
            lblGioiTinh = new Label();
            rdoNam = new RadioButton();
            rdoNu = new RadioButton();
            lblQuocGia = new Label();
            cboQuocGia = new ComboBox();
            btnCapNhat = new Button();
            btnXoa = new Button();
            dgvVDV = new DataGridView();
            colMaVDV = new DataGridViewTextBoxColumn();
            colHoTen = new DataGridViewTextBoxColumn();
            colGioiTinh = new DataGridViewTextBoxColumn();
            colQuocGia = new DataGridViewTextBoxColumn();
            grpThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVDV).BeginInit();
            SuspendLayout();

            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new Font("Segoe UI", 17F, FontStyle.Bold, GraphicsUnit.Point);
            lblTieuDe.ForeColor = Color.Red;
            lblTieuDe.Location = new Point(281, 18);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(304, 31);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "Danh Sách Vận Động Viên";

            grpThongTin.Controls.Add(btnXoa);
            grpThongTin.Controls.Add(btnCapNhat);
            grpThongTin.Controls.Add(cboQuocGia);
            grpThongTin.Controls.Add(lblQuocGia);
            grpThongTin.Controls.Add(rdoNu);
            grpThongTin.Controls.Add(rdoNam);
            grpThongTin.Controls.Add(lblGioiTinh);
            grpThongTin.Controls.Add(txtTenVDV);
            grpThongTin.Controls.Add(lblTenVDV);
            grpThongTin.Controls.Add(txtMaVDV);
            grpThongTin.Controls.Add(lblMaVDV);
            grpThongTin.Location = new Point(19, 64);
            grpThongTin.Name = "grpThongTin";
            grpThongTin.Size = new Size(319, 286);
            grpThongTin.TabIndex = 1;
            grpThongTin.TabStop = false;
            grpThongTin.Text = "Thông tin";

            lblMaVDV.AutoSize = true;
            lblMaVDV.Location = new Point(17, 37);
            lblMaVDV.Name = "lblMaVDV";
            lblMaVDV.Size = new Size(53, 15);
            lblMaVDV.TabIndex = 0;
            lblMaVDV.Text = "Mã VĐV:";

            txtMaVDV.Location = new Point(102, 33);
            txtMaVDV.MaxLength = 10;
            txtMaVDV.Name = "txtMaVDV";
            txtMaVDV.Size = new Size(194, 23);
            txtMaVDV.TabIndex = 1;

            lblTenVDV.AutoSize = true;
            lblTenVDV.Location = new Point(18, 80);
            lblTenVDV.Name = "lblTenVDV";
            lblTenVDV.Size = new Size(54, 15);
            lblTenVDV.TabIndex = 2;
            lblTenVDV.Text = "Tên VĐV:";

            txtTenVDV.Location = new Point(101, 76);
            txtTenVDV.MaxLength = 100;
            txtTenVDV.Name = "txtTenVDV";
            txtTenVDV.Size = new Size(195, 23);
            txtTenVDV.TabIndex = 3;

            lblGioiTinh.AutoSize = true;
            lblGioiTinh.Location = new Point(16, 123);
            lblGioiTinh.Name = "lblGioiTinh";
            lblGioiTinh.Size = new Size(55, 15);
            lblGioiTinh.TabIndex = 4;
            lblGioiTinh.Text = "Giới tính:";

            rdoNam.AutoSize = true;
            rdoNam.Location = new Point(103, 121);
            rdoNam.Name = "rdoNam";
            rdoNam.Size = new Size(52, 19);
            rdoNam.TabIndex = 5;
            rdoNam.Text = "Nam";
            rdoNam.UseVisualStyleBackColor = true;

            rdoNu.AutoSize = true;
            rdoNu.Checked = true;
            rdoNu.Location = new Point(182, 121);
            rdoNu.Name = "rdoNu";
            rdoNu.Size = new Size(42, 19);
            rdoNu.TabIndex = 6;
            rdoNu.TabStop = true;
            rdoNu.Text = "Nữ";
            rdoNu.UseVisualStyleBackColor = true;

            lblQuocGia.AutoSize = true;
            lblQuocGia.Location = new Point(18, 166);
            lblQuocGia.Name = "lblQuocGia";
            lblQuocGia.Size = new Size(58, 15);
            lblQuocGia.TabIndex = 7;
            lblQuocGia.Text = "Quốc gia:";

            cboQuocGia.DropDownStyle = ComboBoxStyle.DropDownList;
            cboQuocGia.FormattingEnabled = true;
            cboQuocGia.Location = new Point(102, 162);
            cboQuocGia.Name = "cboQuocGia";
            cboQuocGia.Size = new Size(194, 23);
            cboQuocGia.TabIndex = 8;

            btnCapNhat.Location = new Point(53, 221);
            btnCapNhat.Name = "btnCapNhat";
            btnCapNhat.Size = new Size(97, 34);
            btnCapNhat.TabIndex = 9;
            btnCapNhat.Text = "Cập nhật";
            btnCapNhat.UseVisualStyleBackColor = true;
            btnCapNhat.Click += btnCapNhat_Click;

            btnXoa.Location = new Point(174, 222);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(92, 33);
            btnXoa.TabIndex = 10;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;

            dgvVDV.AllowUserToAddRows = false;
            dgvVDV.AllowUserToDeleteRows = false;
            dgvVDV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvVDV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVDV.Columns.AddRange(new DataGridViewColumn[] { colMaVDV, colHoTen, colGioiTinh, colQuocGia });
            dgvVDV.Location = new Point(355, 71);
            dgvVDV.Name = "dgvVDV";
            dgvVDV.ReadOnly = true;
            dgvVDV.RowHeadersVisible = false;
            dgvVDV.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvVDV.Size = new Size(503, 279);
            dgvVDV.TabIndex = 2;
            dgvVDV.CellClick += dgvVDV_CellClick;

            colMaVDV.HeaderText = "Mã VĐV";
            colMaVDV.Name = "colMaVDV";
            colMaVDV.ReadOnly = true;

            colHoTen.HeaderText = "Họ tên";
            colHoTen.Name = "colHoTen";
            colHoTen.ReadOnly = true;

            colGioiTinh.HeaderText = "Giới tính";
            colGioiTinh.Name = "colGioiTinh";
            colGioiTinh.ReadOnly = true;

            colQuocGia.HeaderText = "Quốc gia";
            colQuocGia.Name = "colQuocGia";
            colQuocGia.ReadOnly = true;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(879, 374);
            Controls.Add(dgvVDV);
            Controls.Add(grpThongTin);
            Controls.Add(lblTieuDe);
            Name = "frmQuanLyVDV";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Quản lý vận động viên";
            Load += frmQuanLyVDV_Load;
            grpThongTin.ResumeLayout(false);
            grpThongTin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVDV).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTieuDe;
        private GroupBox grpThongTin;
        private Label lblMaVDV;
        private TextBox txtMaVDV;
        private Label lblTenVDV;
        private TextBox txtTenVDV;
        private Label lblGioiTinh;
        private RadioButton rdoNam;
        private RadioButton rdoNu;
        private Label lblQuocGia;
        private ComboBox cboQuocGia;
        private Button btnCapNhat;
        private Button btnXoa;
        private DataGridView dgvVDV;
        private DataGridViewTextBoxColumn colMaVDV;
        private DataGridViewTextBoxColumn colHoTen;
        private DataGridViewTextBoxColumn colGioiTinh;
        private DataGridViewTextBoxColumn colQuocGia;
    }
}
