using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Votify.Migrations
{
    /// <inheritdoc />
    public partial class AddAtributosVotaciones : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "autovoto",
                table: "SetVotaciones",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "comentarios",
                table: "SetVotaciones",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "comentariosObligatorios",
                table: "SetVotaciones",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "notificaciones",
                table: "SetVotaciones",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "autovoto",
                table: "SetVotaciones");

            migrationBuilder.DropColumn(
                name: "comentarios",
                table: "SetVotaciones");

            migrationBuilder.DropColumn(
                name: "comentariosObligatorios",
                table: "SetVotaciones");

            migrationBuilder.DropColumn(
                name: "notificaciones",
                table: "SetVotaciones");
        }
    }
}
