using Lab3_PJ.Models;
using Microsoft.EntityFrameworkCore;

namespace Lab3_PJ
{
    public partial class frmBangXepHang : Form
    {
        string[] dsQuocGia = new string[]
        {
            "Thái Lan", "Indonesia", "Việt Nam", "Philippines", "Singapore",
            "Malaysia", "Myanmar", "Lào", "Brunei", "Đông Timor", "Campuchia"
        };

        public frmBangXepHang()
        {
            InitializeComponent();
        }

        private void frmBangXepHang_Load(object sender, EventArgs e)
        {
            LoadBangXepHang();
        }

        private void LoadBangXepHang()
        {
            using (var db = new QLHuyChuongContext())
            {
                var listHC = db.HuyChuongs.Include(h => h.VanDongVien).ToList();

                var bangTongSap = dsQuocGia.Select(qg =>
                {
                    int vang = listHC.Count(h => h.VanDongVien != null && h.VanDongVien.QuocGia == qg && h.LoaiHuyChuong == "Vàng");
                    int bac = listHC.Count(h => h.VanDongVien != null && h.VanDongVien.QuocGia == qg && h.LoaiHuyChuong == "Bạc");
                    int dong = listHC.Count(h => h.VanDongVien != null && h.VanDongVien.QuocGia == qg && h.LoaiHuyChuong == "Đồng");
                    return new
                    {
                        QuocGia = qg,
                        Vang = vang,
                        Bac = bac,
                        Dong = dong,
                        Tong = vang + bac + dong
                    };
                })
                .OrderByDescending(x => x.Vang)
                .ThenByDescending(x => x.Bac)
                .ThenByDescending(x => x.Dong)
                .ToList();

                dgvBangXepHang.Rows.Clear();
                int hang = 1;
                for (int i = 0; i < bangTongSap.Count; i++)
                {
                    if (i > 0)
                    {
                        var truoc = bangTongSap[i - 1];
                        var hienTai = bangTongSap[i];
                        if (hienTai.Vang != truoc.Vang || hienTai.Bac != truoc.Bac || hienTai.Dong != truoc.Dong)
                        {
                            hang = i + 1;
                        }
                    }

                    dgvBangXepHang.Rows.Add(
                        hang,
                        bangTongSap[i].QuocGia,
                        bangTongSap[i].Vang,
                        bangTongSap[i].Bac,
                        bangTongSap[i].Dong,
                        bangTongSap[i].Tong
                    );
                }
            }
        }

        private void mnuThemNoiDung_Click(object sender, EventArgs e)
        {
            frmThemNoiDung f = new frmThemNoiDung();
            f.ShowDialog();
            LoadBangXepHang();
        }

        private void mnuQuanLyVDV_Click(object sender, EventArgs e)
        {
            frmQuanLyVDV f = new frmQuanLyVDV();
            f.ShowDialog();
            LoadBangXepHang();
        }

        private void mnuGhiNhanHuyChuong_Click(object sender, EventArgs e)
        {
            frmGhiNhanHuyChuong f = new frmGhiNhanHuyChuong();
            f.ShowDialog();
            LoadBangXepHang();
        }
    }
}
