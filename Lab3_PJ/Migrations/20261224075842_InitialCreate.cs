using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Lab3_PJ.Migrations
{
    public partial class InitialCreate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "NoiDungThiDau",
                columns: table => new
                {
                    MaNoiDung = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenNoiDung = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    MonThi = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NoiDungThiDau", x => x.MaNoiDung);
                });

            migrationBuilder.CreateTable(
                name: "VanDongVien",
                columns: table => new
                {
                    MaVDV = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    TenVDV = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    GioiTinh = table.Column<bool>(type: "bit", nullable: false),
                    QuocGia = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VanDongVien", x => x.MaVDV);
                });

            migrationBuilder.CreateTable(
                name: "HuyChuong",
                columns: table => new
                {
                    MaHuyChuong = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaVDV = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    MaNoiDung = table.Column<int>(type: "int", nullable: false),
                    LoaiHuyChuong = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HuyChuong", x => x.MaHuyChuong);
                    table.ForeignKey(
                        name: "FK_HuyChuong_NoiDungThiDau_MaNoiDung",
                        column: x => x.MaNoiDung,
                        principalTable: "NoiDungThiDau",
                        principalColumn: "MaNoiDung",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_HuyChuong_VanDongVien_MaVDV",
                        column: x => x.MaVDV,
                        principalTable: "VanDongVien",
                        principalColumn: "MaVDV",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_HuyChuong_MaNoiDung",
                table: "HuyChuong",
                column: "MaNoiDung");

            migrationBuilder.CreateIndex(
                name: "IX_HuyChuong_MaVDV",
                table: "HuyChuong",
                column: "MaVDV");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HuyChuong");

            migrationBuilder.DropTable(
                name: "NoiDungThiDau");

            migrationBuilder.DropTable(
                name: "VanDongVien");
        }
    }
}
