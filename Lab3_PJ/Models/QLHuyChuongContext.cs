using Microsoft.EntityFrameworkCore;

namespace Lab3_PJ.Models
{
    public class QLHuyChuongContext : DbContext
    {
        public DbSet<VanDongVien> VanDongViens { get; set; }
        public DbSet<NoiDungThiDau> NoiDungThiDaus { get; set; }
        public DbSet<HuyChuong> HuyChuongs { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Server=.;Database=QL_HUYCHUONG;Trusted_Connection=True;TrustServerCertificate=True;");
            }
        }
    }
}
