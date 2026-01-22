using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YapaFoodsF.Migrations
{
    /// <inheritdoc />
    public partial class AgregarImagenAFinal : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImagenUrl",
                table: "Ofertas",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImagenUrl",
                table: "Ofertas");
        }
    }
}
