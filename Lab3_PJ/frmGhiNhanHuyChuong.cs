using Lab3_PJ.Models;

namespace Lab3_PJ
{
    public partial class frmGhiNhanHuyChuong : Form
    {
        public frmGhiNhanHuyChuong()
        {
            InitializeComponent();
        }

        private void frmGhiNhanHuyChuong_Load(object sender, EventArgs e)
        {
            using (var db = new QLHuyChuongContext())
            {
                var listVDV = db.VanDongViens.ToList();
                cboVDV.DisplayMember = "TenVDV";
                cboVDV.ValueMember = "MaVDV";
                cboVDV.DataSource = listVDV;

                var listND = db.NoiDungThiDaus.ToList();
                cboNoiDung.DisplayMember = "TenNoiDung";
                cboNoiDung.ValueMember = "MaNoiDung";
                cboNoiDung.DataSource = listND;
            }

            cboHuyChuong.Items.Clear();
            cboHuyChuong.Items.AddRange(new string[] { "Vàng", "Bạc", "Đồng" });
            cboHuyChuong.SelectedIndex = 0;

            CapNhatQuocTich();
            CapNhatMonThi();
        }

        private void CapNhatQuocTich()
        {
            if (cboVDV.SelectedItem is VanDongVien vdv)
            {
                txtQuocTich.Text = vdv.QuocGia;
            }
            else
            {
                txtQuocTich.Text = "";
            }
        }

        private void CapNhatMonThi()
        {
            if (cboNoiDung.SelectedItem is NoiDungThiDau nd)
            {
                txtMonThi.Text = nd.MonThi ?? "";
            }
            else
            {
                txtMonThi.Text = "";
            }
        }

        private void cboVDV_SelectedIndexChanged(object sender, EventArgs e)
        {
            CapNhatQuocTich();
        }

        private void cboNoiDung_SelectedIndexChanged(object sender, EventArgs e)
        {
            CapNhatMonThi();
        }

        private void btnThemMoi_Click(object sender, EventArgs e)
        {
            if (cboVDV.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn vận động viên!");
                return;
            }

            if (cboNoiDung.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn nội dung thi đấu!");
                return;
            }

            if (cboHuyChuong.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn loại huy chương!");
                return;
            }

            string maVDV = cboVDV.SelectedValue.ToString()!;
            int maND = Convert.ToInt32(cboNoiDung.SelectedValue);
            string loaiHC = cboHuyChuong.SelectedItem.ToString()!;

            using (var db = new QLHuyChuongContext())
            {
                bool daCo = db.HuyChuongs.Any(h => h.MaVDV == maVDV && h.MaNoiDung == maND);
                if (daCo)
                {
                    MessageBox.Show("Vận động viên này đã có huy chương ở nội dung thi đấu này rồi!");
                    return;
                }

                HuyChuong hc = new HuyChuong();
                hc.MaVDV = maVDV;
                hc.MaNoiDung = maND;
                hc.LoaiHuyChuong = loaiHC;

                db.HuyChuongs.Add(hc);
                db.SaveChanges();
            }

            MessageBox.Show("Thêm mới thành công!");
        }
    }
}
