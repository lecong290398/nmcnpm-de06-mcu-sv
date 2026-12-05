using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace McuSv.Infrastructure.DuLieu.Migrations
{
    /// <inheritdoc />
    public partial class Inc4_DiemDanh : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DiemDanh",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LopHocId = table.Column<int>(type: "int", nullable: false),
                    HocSinhId = table.Column<int>(type: "int", nullable: false),
                    Ngay = table.Column<DateOnly>(type: "date", nullable: false),
                    CoMat = table.Column<bool>(type: "bit", nullable: false),
                    GhiChu = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    NguoiDiemDanhId = table.Column<int>(type: "int", nullable: false),
                    ThoiGianCapNhat = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DiemDanh", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DiemDanh_HocSinh_HocSinhId",
                        column: x => x.HocSinhId,
                        principalTable: "HocSinh",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DiemDanh_LopHoc_LopHocId",
                        column: x => x.LopHocId,
                        principalTable: "LopHoc",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DiemDanh_NguoiDung_NguoiDiemDanhId",
                        column: x => x.NguoiDiemDanhId,
                        principalTable: "NguoiDung",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DiemDanh_HocSinhId_Ngay",
                table: "DiemDanh",
                columns: new[] { "HocSinhId", "Ngay" });

            migrationBuilder.CreateIndex(
                name: "IX_DiemDanh_LopHocId_Ngay_HocSinhId",
                table: "DiemDanh",
                columns: new[] { "LopHocId", "Ngay", "HocSinhId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DiemDanh_NguoiDiemDanhId",
                table: "DiemDanh",
                column: "NguoiDiemDanhId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DiemDanh");
        }
    }
}
