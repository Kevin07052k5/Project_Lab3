using Lab3_PJ.Models;

namespace Lab3_PJ
{
    public partial class frmQuanLyVDV : Form
    {
        string[] dsQuocGia = new string[]
        {
            "Thái Lan", "Indonesia", "Việt Nam", "Philippines", "Singapore",
            "Malaysia", "Myanmar", "Lào", "Brunei", "Đông Timor", "Campuchia"
        };

        public frmQuanLyVDV()
        {
            InitializeComponent();
        }

        private void frmQuanLyVDV_Load(object sender, EventArgs e)
        {
            cboQuocGia.Items.Clear();
            cboQuocGia.Items.AddRange(dsQuocGia);
            cboQuocGia.SelectedIndex = 0;
            rdoNu.Checked = true;
            LoadDanhSachVDV();
        }

        private void LoadDanhSachVDV()
        {
            using (var db = new QLHuyChuongContext())
            {
                var listVDV = db.VanDongViens.ToList();
                dgvVDV.Rows.Clear();
                foreach (var vdv in listVDV)
                {
                    string gt = vdv.GioiTinh ? "Nam" : "Nữ";
                    dgvVDV.Rows.Add(vdv.MaVDV, vdv.TenVDV, gt, vdv.QuocGia);
                }
            }
        }

        private void LamMoiO()
        {
            txtMaVDV.Clear();
            txtTenVDV.Clear();
            rdoNu.Checked = true;
            if (cboQuocGia.Items.Count > 0)
            {
                cboQuocGia.SelectedIndex = 0;
            }
        }

        private void dgvVDV_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvVDV.Rows.Count)
            {
                var row = dgvVDV.Rows[e.RowIndex];
                txtMaVDV.Text = row.Cells[0].Value?.ToString() ?? "";
                txtTenVDV.Text = row.Cells[1].Value?.ToString() ?? "";
                string gt = row.Cells[2].Value?.ToString() ?? "Nữ";
                if (gt == "Nam")
                {
                    rdoNam.Checked = true;
                }
                else
                {
                    rdoNu.Checked = true;
                }

                string qg = row.Cells[3].Value?.ToString() ?? "";
                if (cboQuocGia.Items.Contains(qg))
                {
                    cboQuocGia.SelectedItem = qg;
                }
            }
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaVDV.Text))
            {
                MessageBox.Show("Mã vận động viên không được để trống!");
                txtMaVDV.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTenVDV.Text))
            {
                MessageBox.Show("Tên vận động viên không được để trống!");
                txtTenVDV.Focus();
                return;
            }

            string maVDV = txtMaVDV.Text.Trim();
            string tenVDV = txtTenVDV.Text.Trim();
            bool gioiTinh = rdoNam.Checked;
            string quocGia = cboQuocGia.SelectedItem?.ToString() ?? dsQuocGia[0];

            using (var db = new QLHuyChuongContext())
            {
                var vdv = db.VanDongViens.FirstOrDefault(v => v.MaVDV == maVDV);
                if (vdv == null)
                {
                    vdv = new VanDongVien();
                    vdv.MaVDV = maVDV;
                    vdv.TenVDV = tenVDV;
                    vdv.GioiTinh = gioiTinh;
                    vdv.QuocGia = quocGia;
                    db.VanDongViens.Add(vdv);
                }
                else
                {
                    vdv.TenVDV = tenVDV;
                    vdv.GioiTinh = gioiTinh;
                    vdv.QuocGia = quocGia;
                }

                db.SaveChanges();
            }

            MessageBox.Show("cập nhật vận động viên thành công!");
            LoadDanhSachVDV();
            LamMoiO();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaVDV.Text))
            {
                MessageBox.Show("Vui lòng nhập hoặc chọn mã vận động viên cần xóa!");
                return;
            }

            string maVDV = txtMaVDV.Text.Trim();

            using (var db = new QLHuyChuongContext())
            {
                var vdv = db.VanDongViens.FirstOrDefault(v => v.MaVDV == maVDV);
                if (vdv == null)
                {
                    MessageBox.Show("Không tìm thấy vận động viên cần xóa!");
                    return;
                }

                bool coHuyChuong = db.HuyChuongs.Any(h => h.MaVDV == maVDV);
                if (!coHuyChuong)
                {
                    db.VanDongViens.Remove(vdv);
                    db.SaveChanges();
                    MessageBox.Show("Xóa vận động viên thành công!");
                    LoadDanhSachVDV();
                    LamMoiO();
                }
                else
                {
                    DialogResult kq = MessageBox.Show(
                        "Vận động viên này đã có huy chương. Bạn có chắc chắn muốn xóa vận động viên và toàn bộ huy chương liên quan không?",
                        "Xác nhận xóa",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question
                    );

                    if (kq == DialogResult.Yes)
                    {
                        var dsHC = db.HuyChuongs.Where(h => h.MaVDV == maVDV).ToList();
                        db.HuyChuongs.RemoveRange(dsHC);
                        db.VanDongViens.Remove(vdv);
                        db.SaveChanges();
                        MessageBox.Show("Xóa vận động viên thành công!");
                        LoadDanhSachVDV();
                        LamMoiO();
                    }
                }
            }
        }
    }
}
