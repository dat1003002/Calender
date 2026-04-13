using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DRBRubberMaterial.Migrations
{
    /// <inheritdoc />
    public partial class updateWeightPerSheet : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "WeightPerSheet",
                table: "MaterialWeights",
                type: "decimal(18,2)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "WeightPerSheet",
                table: "MaterialWeights");
        }
    }
}
