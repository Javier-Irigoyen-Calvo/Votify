using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Votify.Migrations
{
    /// <inheritdoc />
    public partial class DescYMaxPartEvento : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "notificaciones",
                table: "SetVotaciones");

            migrationBuilder.RenameColumn(
                name: "maxProyectos",
                table: "SetEventos",
                newName: "maxParticipantes");

            migrationBuilder.RenameColumn(
                name: "contraParticipante",
                table: "SetEventos",
                newName: "descripcion");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "maxParticipantes",
                table: "SetEventos",
                newName: "maxProyectos");

            migrationBuilder.RenameColumn(
                name: "descripcion",
                table: "SetEventos",
                newName: "contraParticipante");

            migrationBuilder.AddColumn<bool>(
                name: "notificaciones",
                table: "SetVotaciones",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }
    }
}
