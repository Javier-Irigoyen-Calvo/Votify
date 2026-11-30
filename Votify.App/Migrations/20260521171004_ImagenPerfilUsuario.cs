using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Votify.Migrations
{
    /// <inheritdoc />
    public partial class ImagenPerfilUsuario : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "nombreUnicoImagenPerfil",
                table: "SetUsuarios",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "urlImagenPerfil",
                table: "SetUsuarios",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "nombreUnicoImagenPerfil",
                table: "SetUsuarios");

            migrationBuilder.DropColumn(
                name: "urlImagenPerfil",
                table: "SetUsuarios");
        }
    }
}
