using Lab3_PJ.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

#nullable disable

namespace Lab3_PJ.Migrations
{
    [DbContext(typeof(QLHuyChuongContext))]
    [Migration("20261224075842_InitialCreate")]
    partial class InitialCreate
    {
        protected override void BuildTargetModel(ModelBuilder modelBuilder)
        {
#pragma warning disable 612, 618
            modelBuilder
                .HasAnnotation("ProductVersion", "10.0.16")
                .HasAnnotation("Relational:MaxIdentifierLength", 128);

            SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder);

            modelBuilder.Entity("Lab3_PJ.Models.HuyChuong", b =>
                {
                    b.Property<int>("MaHuyChuong")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("MaHuyChuong"));

                    b.Property<string>("LoaiHuyChuong")
                        .HasMaxLength(20)
                        .HasColumnType("nvarchar(20)");

                    b.Property<int>("MaNoiDung")
                        .HasColumnType("int");

                    b.Property<string>("MaVDV")
                        .IsRequired()
                        .HasMaxLength(10)
                        .HasColumnType("nvarchar(10)");

                    b.HasKey("MaHuyChuong");

                    b.HasIndex("MaNoiDung");

                    b.HasIndex("MaVDV");

                    b.ToTable("HuyChuong");
                });

            modelBuilder.Entity("Lab3_PJ.Models.NoiDungThiDau", b =>
                {
                    b.Property<int>("MaNoiDung")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("MaNoiDung"));

                    b.Property<string>("MonThi")
                        .HasMaxLength(50)
                        .HasColumnType("nvarchar(50)");

                    b.Property<string>("TenNoiDung")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("nvarchar(100)");

                    b.HasKey("MaNoiDung");

                    b.ToTable("NoiDungThiDau");
                });

            modelBuilder.Entity("Lab3_PJ.Models.VanDongVien", b =>
                {
                    b.Property<string>("MaVDV")
                        .HasMaxLength(10)
                        .HasColumnType("nvarchar(10)");

                    b.Property<bool>("GioiTinh")
                        .HasColumnType("bit");

                    b.Property<string>("QuocGia")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("nvarchar(50)");

                    b.Property<string>("TenVDV")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("nvarchar(100)");

                    b.HasKey("MaVDV");

                    b.ToTable("VanDongVien");
                });

            modelBuilder.Entity("Lab3_PJ.Models.HuyChuong", b =>
                {
                    b.HasOne("Lab3_PJ.Models.NoiDungThiDau", "NoiDungThiDau")
                        .WithMany("HuyChuongs")
                        .HasForeignKey("MaNoiDung")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.HasOne("Lab3_PJ.Models.VanDongVien", "VanDongVien")
                        .WithMany("HuyChuongs")
                        .HasForeignKey("MaVDV")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("NoiDungThiDau");

                    b.Navigation("VanDongVien");
                });

            modelBuilder.Entity("Lab3_PJ.Models.NoiDungThiDau", b =>
                {
                    b.Navigation("HuyChuongs");
                });

            modelBuilder.Entity("Lab3_PJ.Models.VanDongVien", b =>
                {
                    b.Navigation("HuyChuongs");
                });
#pragma warning restore 612, 618
        }
    }
}
