using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DRBRubberMaterial.Migrations
{
    /// <inheritdoc />
    public partial class updatedatabase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Materials",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaterialNo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    RecipeNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CompoundInfo = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Percent1 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Content1 = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Percent2 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Content2 = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Percent3 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Content3 = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Percent4 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Content4 = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Percent5 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Content5 = table.Column<decimal>(type: "decimal(18,2)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Materials", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ProductionLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaterialNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MachineName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DefaultWeight = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ActualWeight = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductionLogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MaterialWeights",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaterialId = table.Column<int>(type: "int", nullable: false),
                    MaterialNo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    RecipeNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    WeightMachine1 = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    WeightMachine2 = table.Column<decimal>(type: "decimal(18,2)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaterialWeights", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MaterialWeights_Materials_MaterialId",
                        column: x => x.MaterialId,
                        principalTable: "Materials",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Materials_MaterialNo",
                table: "Materials",
                column: "MaterialNo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MaterialWeights_MaterialId",
                table: "MaterialWeights",
                column: "MaterialId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MaterialWeights");

            migrationBuilder.DropTable(
                name: "ProductionLogs");

            migrationBuilder.DropTable(
                name: "Materials");
        }
    }
}
