using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Votify.Migrations
{
    /// <inheritdoc />
    public partial class contrasEventos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "contraAdmin",
                table: "SetEventos",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "contraJurado",
                table: "SetEventos",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "contraParticipante",
                table: "SetEventos",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "contraAdmin",
                table: "SetEventos");

            migrationBuilder.DropColumn(
                name: "contraJurado",
                table: "SetEventos");

            migrationBuilder.DropColumn(
                name: "contraParticipante",
                table: "SetEventos");
        }
    }
}
