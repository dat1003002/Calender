using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DRBRubberMaterial.Migrations
{
    /// <inheritdoc />
    public partial class updatehistory_v2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MayHangCanXuLy",
                table: "MaterialHistories");

            migrationBuilder.AlterColumn<decimal>(
                name: "TrongLuongThucTe",
                table: "MaterialHistories",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "TrongLuongHangNguyen",
                table: "MaterialHistories",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "TrongLuongCSTL",
                table: "MaterialHistories",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "TrongLuong",
                table: "MaterialHistories",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SoLuongTamCaoSuTron",
                table: "MaterialHistories",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SoLuongTamCaoSuTronLai",
                table: "MaterialHistories",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SoLuongTamTieuChuan",
                table: "MaterialHistories",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SoLuongTamCaoSuTron",
                table: "MaterialHistories");

            migrationBuilder.DropColumn(
                name: "SoLuongTamCaoSuTronLai",
                table: "MaterialHistories");

            migrationBuilder.DropColumn(
                name: "SoLuongTamTieuChuan",
                table: "MaterialHistories");

            migrationBuilder.AlterColumn<decimal>(
                name: "TrongLuongThucTe",
                table: "MaterialHistories",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "TrongLuongHangNguyen",
                table: "MaterialHistories",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "TrongLuongCSTL",
                table: "MaterialHistories",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "TrongLuong",
                table: "MaterialHistories",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AddColumn<string>(
                name: "MayHangCanXuLy",
                table: "MaterialHistories",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
