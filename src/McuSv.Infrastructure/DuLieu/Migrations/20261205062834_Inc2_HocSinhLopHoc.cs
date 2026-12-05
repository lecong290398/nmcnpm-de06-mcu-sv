using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace McuSv.Infrastructure.DuLieu.Migrations
{
    /// <inheritdoc />
    public partial class Inc2_HocSinhLopHoc : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "HocSinh",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaHocSinh = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    HoTen = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NgaySinh = table.Column<DateOnly>(type: "date", nullable: true),
                    GioiTinh = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: false),
                    SoDienThoai = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    TenPhuHuynh = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SdtPhuHuynh = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    TruongHoc = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Khoi = table.Column<int>(type: "int", nullable: false),
                    TrangThai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    DaXoa = table.Column<bool>(type: "bit", nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HocSinh", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LopHoc",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaLop = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    TenLop = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Khoi = table.Column<int>(type: "int", nullable: false),
                    GiaoVienId = table.Column<int>(type: "int", nullable: false),
                    SiSoToiDa = table.Column<int>(type: "int", nullable: false),
                    TrangThai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LopHoc", x => x.Id);
                    table.CheckConstraint("CK_LopHoc_SiSo", "[SiSoToiDa] BETWEEN 1 AND 100");
                    table.ForeignKey(
                        name: "FK_LopHoc_NguoiDung_GiaoVienId",
                        column: x => x.GiaoVienId,
                        principalTable: "NguoiDung",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LichHoc",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LopHocId = table.Column<int>(type: "int", nullable: false),
                    Thu = table.Column<int>(type: "int", nullable: false),
                    GioBatDau = table.Column<TimeOnly>(type: "time", nullable: false),
                    GioKetThuc = table.Column<TimeOnly>(type: "time", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LichHoc", x => x.Id);
                    table.CheckConstraint("CK_LichHoc_Gio", "[GioBatDau] < [GioKetThuc]");
                    table.ForeignKey(
                        name: "FK_LichHoc_LopHoc_LopHocId",
                        column: x => x.LopHocId,
                        principalTable: "LopHoc",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_NguoiDung_HocSinhId",
                table: "NguoiDung",
                column: "HocSinhId");

            migrationBuilder.CreateIndex(
                name: "IX_HocSinh_MaHocSinh",
                table: "HocSinh",
                column: "MaHocSinh",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_HocSinh_SdtPhuHuynh",
                table: "HocSinh",
                column: "SdtPhuHuynh");

            migrationBuilder.CreateIndex(
                name: "IX_LichHoc_LopHocId_Thu",
                table: "LichHoc",
                columns: new[] { "LopHocId", "Thu" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LopHoc_GiaoVienId",
                table: "LopHoc",
                column: "GiaoVienId");

            migrationBuilder.CreateIndex(
                name: "IX_LopHoc_MaLop",
                table: "LopHoc",
                column: "MaLop",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_NguoiDung_HocSinh_HocSinhId",
                table: "NguoiDung",
                column: "HocSinhId",
                principalTable: "HocSinh",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_NguoiDung_HocSinh_HocSinhId",
                table: "NguoiDung");

            migrationBuilder.DropTable(
                name: "HocSinh");

            migrationBuilder.DropTable(
                name: "LichHoc");

            migrationBuilder.DropTable(
                name: "LopHoc");

            migrationBuilder.DropIndex(
                name: "IX_NguoiDung_HocSinhId",
                table: "NguoiDung");
        }
    }
}
