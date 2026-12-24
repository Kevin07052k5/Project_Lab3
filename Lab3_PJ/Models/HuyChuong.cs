using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lab3_PJ.Models
{
    [Table("HuyChuong")]
    public class HuyChuong
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MaHuyChuong { get; set; }

        [MaxLength(10)]
        [Required]
        [ForeignKey("VanDongVien")]
        public string MaVDV { get; set; } = string.Empty;

        [Required]
        [ForeignKey("NoiDungThiDau")]
        public int MaNoiDung { get; set; }

        [MaxLength(20)]
        public string? LoaiHuyChuong { get; set; }

        public virtual VanDongVien? VanDongVien { get; set; }

        public virtual NoiDungThiDau? NoiDungThiDau { get; set; }
    }
}
