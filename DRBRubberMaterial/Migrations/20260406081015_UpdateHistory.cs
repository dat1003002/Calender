using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DRBRubberMaterial.Migrations
{
    /// <inheritdoc />
    public partial class UpdateHistory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProductionLogs");

            migrationBuilder.CreateTable(
                name: "MaterialHistories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RecipeNoHangCanXuLy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CompoundInfoHangCanXuLy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MayHangCanXuLy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RecipeNoHangDangSanXuat = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CompoundInfoHangDangSanXuat = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MayDangSanXuat = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TrongLuong = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TrongLuongHangNguyen = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TrongLuongCSTL = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TrongLuongThucTe = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TrangThai = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaterialHistories", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MaterialHistories");

            migrationBuilder.CreateTable(
                name: "ProductionLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ActualWeight = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    DefaultWeight = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    MachineName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MaterialNo = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductionLogs", x => x.Id);
                });
        }
    }
}
