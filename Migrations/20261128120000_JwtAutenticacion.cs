using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using proyectoAPICatalogoW.Data;

#nullable disable

namespace proyectoAPICatalogoW.Migrations
{
    [DbContext(typeof(AppDbContext))]
    [Migration("20261128120000_JwtAutenticacion")]
    public partial class JwtAutenticacion : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "Jugadores",
                type: "varchar(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Rol",
                table: "Jugadores",
                type: "varchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "Jugador")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.Sql("UPDATE Jugadores SET Email = CONCAT('jugador-', Id, '@sin-correo.local') WHERE Email = ''");

            migrationBuilder.CreateIndex(
                name: "IX_Jugadores_Email",
                table: "Jugadores",
                column: "Email",
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Jugadores_Email",
                table: "Jugadores");

            migrationBuilder.DropColumn(
                name: "Email",
                table: "Jugadores");

            migrationBuilder.DropColumn(
                name: "Rol",
                table: "Jugadores");
        }
    }
}
