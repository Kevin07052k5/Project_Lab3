namespace Lab3_PJ
{
    partial class frmThemNoiDung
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
            lblTenNoiDung = new Label();
            txtTenNoiDung = new TextBox();
            lblMonThi = new Label();
            txtMonThi = new TextBox();
            btnThemMoi = new Button();
            SuspendLayout();

            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new Font("Segoe UI", 17F, FontStyle.Bold, GraphicsUnit.Point);
            lblTieuDe.ForeColor = Color.Red;
            lblTieuDe.Location = new Point(108, 21);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(206, 31);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "Nội dung thi đấu";

            lblTenNoiDung.AutoSize = true;
            lblTenNoiDung.Location = new Point(33, 79);
            lblTenNoiDung.Name = "lblTenNoiDung";
            lblTenNoiDung.Size = new Size(81, 15);
            lblTenNoiDung.TabIndex = 1;
            lblTenNoiDung.Text = "Tên nội dung:";

            txtTenNoiDung.Location = new Point(136, 75);
            txtTenNoiDung.MaxLength = 100;
            txtTenNoiDung.Name = "txtTenNoiDung";
            txtTenNoiDung.Size = new Size(247, 23);
            txtTenNoiDung.TabIndex = 2;

            lblMonThi.AutoSize = true;
            lblMonThi.Location = new Point(35, 122);
            lblMonThi.Name = "lblMonThi";
            lblMonThi.Size = new Size(52, 15);
            lblMonThi.TabIndex = 3;
            lblMonThi.Text = "Môn thi:";

            txtMonThi.Location = new Point(135, 118);
            txtMonThi.MaxLength = 50;
            txtMonThi.Name = "txtMonThi";
            txtMonThi.Size = new Size(248, 23);
            txtMonThi.TabIndex = 4;

            btnThemMoi.Location = new Point(161, 166);
            btnThemMoi.Name = "btnThemMoi";
            btnThemMoi.Size = new Size(104, 33);
            btnThemMoi.TabIndex = 5;
            btnThemMoi.Text = "Thêm mới";
            btnThemMoi.UseVisualStyleBackColor = true;
            btnThemMoi.Click += btnThemMoi_Click;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(423, 224);
            Controls.Add(btnThemMoi);
            Controls.Add(txtMonThi);
            Controls.Add(lblMonThi);
            Controls.Add(txtTenNoiDung);
            Controls.Add(lblTenNoiDung);
            Controls.Add(lblTieuDe);
            Name = "frmThemNoiDung";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Thêm mới nội dung thi đấu";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTieuDe;
        private Label lblTenNoiDung;
        private TextBox txtTenNoiDung;
        private Label lblMonThi;
        private TextBox txtMonThi;
        private Button btnThemMoi;
    }
}
