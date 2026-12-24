namespace Lab3_PJ
{
    partial class frmBangXepHang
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
            menuStrip1 = new MenuStrip();
            mnuChucNang = new ToolStripMenuItem();
            mnuThemNoiDung = new ToolStripMenuItem();
            mnuQuanLyVDV = new ToolStripMenuItem();
            mnuGhiNhanHuyChuong = new ToolStripMenuItem();
            lblTieuDe = new Label();
            dgvBangXepHang = new DataGridView();
            colHang = new DataGridViewTextBoxColumn();
            colQuocGia = new DataGridViewTextBoxColumn();
            colVang = new DataGridViewTextBoxColumn();
            colBac = new DataGridViewTextBoxColumn();
            colDong = new DataGridViewTextBoxColumn();
            colTong = new DataGridViewTextBoxColumn();
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBangXepHang).BeginInit();
            SuspendLayout();

            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuChucNang });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(782, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";

            mnuChucNang.DropDownItems.AddRange(new ToolStripItem[] { mnuThemNoiDung, mnuQuanLyVDV, mnuGhiNhanHuyChuong });
            mnuChucNang.Name = "mnuChucNang";
            mnuChucNang.Size = new Size(92, 24);
            mnuChucNang.Text = "Chức năng";

            mnuThemNoiDung.Name = "mnuThemNoiDung";
            mnuThemNoiDung.ShortcutKeys = Keys.F1;
            mnuThemNoiDung.Size = new Size(248, 26);
            mnuThemNoiDung.Text = "Thêm nội dung thi đấu";
            mnuThemNoiDung.Click += mnuThemNoiDung_Click;

            mnuQuanLyVDV.Name = "mnuQuanLyVDV";
            mnuQuanLyVDV.ShortcutKeys = Keys.F2;
            mnuQuanLyVDV.Size = new Size(248, 26);
            mnuQuanLyVDV.Text = "Quản lý vận động viên";
            mnuQuanLyVDV.Click += mnuQuanLyVDV_Click;

            mnuGhiNhanHuyChuong.Name = "mnuGhiNhanHuyChuong";
            mnuGhiNhanHuyChuong.ShortcutKeys = Keys.F3;
            mnuGhiNhanHuyChuong.Size = new Size(248, 26);
            mnuGhiNhanHuyChuong.Text = "Ghi nhận huy chương";
            mnuGhiNhanHuyChuong.Click += mnuGhiNhanHuyChuong_Click;

            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new Font("Segoe UI", 17F, FontStyle.Bold, GraphicsUnit.Point);
            lblTieuDe.ForeColor = Color.Red;
            lblTieuDe.Location = new Point(227, 41);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(321, 31);
            lblTieuDe.TabIndex = 1;
            lblTieuDe.Text = "Bảng tổng sắp Huy Chương";

            dgvBangXepHang.AllowUserToAddRows = false;
            dgvBangXepHang.AllowUserToDeleteRows = false;
            dgvBangXepHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBangXepHang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBangXepHang.Columns.AddRange(new DataGridViewColumn[] { colHang, colQuocGia, colVang, colBac, colDong, colTong });
            dgvBangXepHang.Location = new Point(23, 86);
            dgvBangXepHang.Name = "dgvBangXepHang";
            dgvBangXepHang.ReadOnly = true;
            dgvBangXepHang.RowHeadersVisible = false;
            dgvBangXepHang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBangXepHang.Size = new Size(735, 343);
            dgvBangXepHang.TabIndex = 2;

            colHang.HeaderText = "Hạng";
            colHang.Name = "colHang";
            colHang.ReadOnly = true;

            colQuocGia.HeaderText = "Quốc gia";
            colQuocGia.Name = "colQuocGia";
            colQuocGia.ReadOnly = true;

            colVang.HeaderText = "Vàng";
            colVang.Name = "colVang";
            colVang.ReadOnly = true;

            colBac.HeaderText = "Bạc";
            colBac.Name = "colBac";
            colBac.ReadOnly = true;

            colDong.HeaderText = "Đồng";
            colDong.Name = "colDong";
            colDong.ReadOnly = true;

            colTong.HeaderText = "Tổng";
            colTong.Name = "colTong";
            colTong.ReadOnly = true;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(782, 453);
            Controls.Add(dgvBangXepHang);
            Controls.Add(lblTieuDe);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "frmBangXepHang";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Bảng xếp hạng";
            Load += frmBangXepHang_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBangXepHang).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem mnuChucNang;
        private ToolStripMenuItem mnuThemNoiDung;
        private ToolStripMenuItem mnuQuanLyVDV;
        private ToolStripMenuItem mnuGhiNhanHuyChuong;
        private Label lblTieuDe;
        private DataGridView dgvBangXepHang;
        private DataGridViewTextBoxColumn colHang;
        private DataGridViewTextBoxColumn colQuocGia;
        private DataGridViewTextBoxColumn colVang;
        private DataGridViewTextBoxColumn colBac;
        private DataGridViewTextBoxColumn colDong;
        private DataGridViewTextBoxColumn colTong;
    }
}
