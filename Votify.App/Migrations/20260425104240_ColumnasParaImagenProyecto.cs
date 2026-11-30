using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Votify.Migrations
{
    /// <inheritdoc />
    public partial class ColumnasParaImagenProyecto : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "nombreArchivoProtada",
                table: "SetProyectos",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "urlPortada",
                table: "SetProyectos",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "nombreArchivoProtada",
                table: "SetProyectos");

            migrationBuilder.DropColumn(
                name: "urlPortada",
                table: "SetProyectos");
        }
    }
}
