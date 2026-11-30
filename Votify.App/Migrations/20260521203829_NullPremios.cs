using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Votify.Migrations
{
    /// <inheritdoc />
    public partial class NullPremios : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SetPremios_SetUsuarios_ganadorusuarioId",
                table: "SetPremios");

            migrationBuilder.AlterColumn<int>(
                name: "ganadorusuarioId",
                table: "SetPremios",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AddForeignKey(
                name: "FK_SetPremios_SetUsuarios_ganadorusuarioId",
                table: "SetPremios",
                column: "ganadorusuarioId",
                principalTable: "SetUsuarios",
                principalColumn: "usuarioId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SetPremios_SetUsuarios_ganadorusuarioId",
                table: "SetPremios");

            migrationBuilder.AlterColumn<int>(
                name: "ganadorusuarioId",
                table: "SetPremios",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_SetPremios_SetUsuarios_ganadorusuarioId",
                table: "SetPremios",
                column: "ganadorusuarioId",
                principalTable: "SetUsuarios",
                principalColumn: "usuarioId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
