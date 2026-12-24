using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lab3_PJ.Models
{
    [Table("NoiDungThiDau")]
    public class NoiDungThiDau
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MaNoiDung { get; set; }

        [MaxLength(100)]
        [Required]
        public string TenNoiDung { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? MonThi { get; set; }

        public virtual ICollection<HuyChuong> HuyChuongs { get; set; } = new List<HuyChuong>();
    }
}
