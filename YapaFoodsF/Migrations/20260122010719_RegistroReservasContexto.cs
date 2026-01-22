using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YapaFoodsF.Migrations
{
    public partial class RegistroReservasContexto : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Dejamos esto vacío para que no intente crear la tabla 'Reservas' que ya existe
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // También vacío para evitar errores al deshacer cambios
        }
    }
}