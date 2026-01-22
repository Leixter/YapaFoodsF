using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YapaFoodsF.Migrations
{
    /// <inheritdoc />
    public partial class ActualizarCamposOferta : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Cantidad",
                table: "Ofertas",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "PrecioOriginal",
                table: "Ofertas",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "PrecioYapa",
                table: "Ofertas",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Cantidad",
                table: "Ofertas");

            migrationBuilder.DropColumn(
                name: "PrecioOriginal",
                table: "Ofertas");

            migrationBuilder.DropColumn(
                name: "PrecioYapa",
                table: "Ofertas");
        }
    }
}
