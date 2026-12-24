using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lab3_PJ.Models
{
    [Table("VanDongVien")]
    public class VanDongVien
    {
        [Key]
        [MaxLength(10)]
        [Required]
        public string MaVDV { get; set; } = string.Empty;

        [MaxLength(100)]
        [Required]
        public string TenVDV { get; set; } = string.Empty;

        public bool GioiTinh { get; set; }

        [MaxLength(50)]
        [Required]
        public string QuocGia { get; set; } = string.Empty;

        public virtual ICollection<HuyChuong> HuyChuongs { get; set; } = new List<HuyChuong>();
    }
}
