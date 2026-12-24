using Lab3_PJ.Models;

namespace Lab3_PJ
{
    public partial class frmThemNoiDung : Form
    {
        public frmThemNoiDung()
        {
            InitializeComponent();
        }

        private void btnThemMoi_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenNoiDung.Text))
            {
                MessageBox.Show("Tên nội dung không được để trống");
                txtTenNoiDung.Focus();
                return;
            }

            using (var db = new QLHuyChuongContext())
            {
                NoiDungThiDau nd = new NoiDungThiDau();
                nd.TenNoiDung = txtTenNoiDung.Text.Trim();
                nd.MonThi = string.IsNullOrWhiteSpace(txtMonThi.Text) ? null : txtMonThi.Text.Trim();

                db.NoiDungThiDaus.Add(nd);
                db.SaveChanges();
            }

            MessageBox.Show("Thêm môn thi đấu thành công!");
            this.Close();
        }
    }
}
