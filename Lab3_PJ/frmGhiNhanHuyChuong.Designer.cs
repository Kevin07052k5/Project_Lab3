namespace Lab3_PJ
{
    partial class frmGhiNhanHuyChuong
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
            grpGhiNhan = new GroupBox();
            lblVDV = new Label();
            cboVDV = new ComboBox();
            lblQuocTich = new Label();
            txtQuocTich = new TextBox();
            lblNoiDung = new Label();
            cboNoiDung = new ComboBox();
            lblMonThi = new Label();
            txtMonThi = new TextBox();
            lblHuyChuong = new Label();
            cboHuyChuong = new ComboBox();
            btnThemMoi = new Button();
            grpGhiNhan.SuspendLayout();
            SuspendLayout();

            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new Font("Segoe UI", 17F, FontStyle.Bold, GraphicsUnit.Point);
            lblTieuDe.ForeColor = Color.Red;
            lblTieuDe.Location = new Point(191, 17);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(271, 31);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "Thành tích Huy Chương";

            grpGhiNhan.Controls.Add(cboHuyChuong);
            grpGhiNhan.Controls.Add(lblHuyChuong);
            grpGhiNhan.Controls.Add(txtMonThi);
            grpGhiNhan.Controls.Add(lblMonThi);
            grpGhiNhan.Controls.Add(cboNoiDung);
            grpGhiNhan.Controls.Add(lblNoiDung);
            grpGhiNhan.Controls.Add(txtQuocTich);
            grpGhiNhan.Controls.Add(lblQuocTich);
            grpGhiNhan.Controls.Add(cboVDV);
            grpGhiNhan.Controls.Add(lblVDV);
            grpGhiNhan.Location = new Point(22, 62);
            grpGhiNhan.Name = "grpGhiNhan";
            grpGhiNhan.Size = new Size(609, 177);
            grpGhiNhan.TabIndex = 1;
            grpGhiNhan.TabStop = false;
            grpGhiNhan.Text = "Ghi nhận huy chương";

            lblVDV.AutoSize = true;
            lblVDV.Location = new Point(18, 38);
            lblVDV.Name = "lblVDV";
            lblVDV.Size = new Size(85, 15);
            lblVDV.TabIndex = 0;
            lblVDV.Text = "Vận động viên:";

            cboVDV.DropDownStyle = ComboBoxStyle.DropDownList;
            cboVDV.FormattingEnabled = true;
            cboVDV.Location = new Point(139, 34);
            cboVDV.Name = "cboVDV";
            cboVDV.Size = new Size(182, 23);
            cboVDV.TabIndex = 1;
            cboVDV.SelectedIndexChanged += cboVDV_SelectedIndexChanged;

            lblQuocTich.AutoSize = true;
            lblQuocTich.Location = new Point(343, 38);
            lblQuocTich.Name = "lblQuocTich";
            lblQuocTich.Size = new Size(61, 15);
            lblQuocTich.TabIndex = 2;
            lblQuocTich.Text = "Quốc tịch:";

            txtQuocTich.Location = new Point(421, 35);
            txtQuocTich.Name = "txtQuocTich";
            txtQuocTich.ReadOnly = true;
            txtQuocTich.Size = new Size(166, 23);
            txtQuocTich.TabIndex = 3;

            lblNoiDung.AutoSize = true;
            lblNoiDung.Location = new Point(17, 83);
            lblNoiDung.Name = "lblNoiDung";
            lblNoiDung.Size = new Size(102, 15);
            lblNoiDung.TabIndex = 4;
            lblNoiDung.Text = "Nội dung thi đấu:";

            cboNoiDung.DropDownStyle = ComboBoxStyle.DropDownList;
            cboNoiDung.FormattingEnabled = true;
            cboNoiDung.Location = new Point(138, 79);
            cboNoiDung.Name = "cboNoiDung";
            cboNoiDung.Size = new Size(183, 23);
            cboNoiDung.TabIndex = 5;
            cboNoiDung.SelectedIndexChanged += cboNoiDung_SelectedIndexChanged;

            lblMonThi.AutoSize = true;
            lblMonThi.Location = new Point(345, 82);
            lblMonThi.Name = "lblMonThi";
            lblMonThi.Size = new Size(52, 15);
            lblMonThi.TabIndex = 6;
            lblMonThi.Text = "Môn thi:";

            txtMonThi.Location = new Point(420, 80);
            txtMonThi.Name = "txtMonThi";
            txtMonThi.ReadOnly = true;
            txtMonThi.Size = new Size(167, 23);
            txtMonThi.TabIndex = 7;

            lblHuyChuong.AutoSize = true;
            lblHuyChuong.Location = new Point(19, 128);
            lblHuyChuong.Name = "lblHuyChuong";
            lblHuyChuong.Size = new Size(78, 15);
            lblHuyChuong.TabIndex = 8;
            lblHuyChuong.Text = "Huy Chương:";

            cboHuyChuong.DropDownStyle = ComboBoxStyle.DropDownList;
            cboHuyChuong.FormattingEnabled = true;
            cboHuyChuong.Location = new Point(139, 124);
            cboHuyChuong.Name = "cboHuyChuong";
            cboHuyChuong.Size = new Size(182, 23);
            cboHuyChuong.TabIndex = 9;

            btnThemMoi.Location = new Point(272, 256);
            btnThemMoi.Name = "btnThemMoi";
            btnThemMoi.Size = new Size(111, 34);
            btnThemMoi.TabIndex = 2;
            btnThemMoi.Text = "Thêm mới";
            btnThemMoi.UseVisualStyleBackColor = true;
            btnThemMoi.Click += btnThemMoi_Click;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(654, 311);
            Controls.Add(btnThemMoi);
            Controls.Add(grpGhiNhan);
            Controls.Add(lblTieuDe);
            Name = "frmGhiNhanHuyChuong";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Ghi nhận huy chương";
            Load += frmGhiNhanHuyChuong_Load;
            grpGhiNhan.ResumeLayout(false);
            grpGhiNhan.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTieuDe;
        private GroupBox grpGhiNhan;
        private Label lblVDV;
        private ComboBox cboVDV;
        private Label lblQuocTich;
        private TextBox txtQuocTich;
        private Label lblNoiDung;
        private ComboBox cboNoiDung;
        private Label lblMonThi;
        private TextBox txtMonThi;
        private Label lblHuyChuong;
        private ComboBox cboHuyChuong;
        private Button btnThemMoi;
    }
}
