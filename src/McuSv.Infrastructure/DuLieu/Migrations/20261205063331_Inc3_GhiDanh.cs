using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace McuSv.Infrastructure.DuLieu.Migrations
{
    /// <inheritdoc />
    public partial class Inc3_GhiDanh : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GhiDanh",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HocSinhId = table.Column<int>(type: "int", nullable: false),
                    LopHocId = table.Column<int>(type: "int", nullable: false),
                    NgayGhiDanh = table.Column<DateOnly>(type: "date", nullable: false),
                    NgayKetThuc = table.Column<DateOnly>(type: "date", nullable: true),
                    TrangThai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GhiDanh", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GhiDanh_HocSinh_HocSinhId",
                        column: x => x.HocSinhId,
                        principalTable: "HocSinh",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GhiDanh_LopHoc_LopHocId",
                        column: x => x.LopHocId,
                        principalTable: "LopHoc",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_GhiDanh_LopHocId_TrangThai",
                table: "GhiDanh",
                columns: new[] { "LopHocId", "TrangThai" });

            migrationBuilder.CreateIndex(
                name: "UX_GhiDanh_DangHoc",
                table: "GhiDanh",
                columns: new[] { "HocSinhId", "LopHocId" },
                unique: true,
                filter: "[TrangThai] = 'DangHoc'");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GhiDanh");
        }
    }
}
