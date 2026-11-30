using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Votify.Migrations
{
    /// <inheritdoc />
    public partial class CambiosPremiosYEstadoFinEvento : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SetPremios_SetCategorias_categoriaId",
                table: "SetPremios");

            migrationBuilder.RenameColumn(
                name: "categoriaId",
                table: "SetPremios",
                newName: "votacionId");

            migrationBuilder.RenameIndex(
                name: "IX_SetPremios_categoriaId",
                table: "SetPremios",
                newName: "IX_SetPremios_votacionId");

            migrationBuilder.AddColumn<bool>(
                name: "estadoFinalizado",
                table: "SetEventos",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddForeignKey(
                name: "FK_SetPremios_SetVotaciones_votacionId",
                table: "SetPremios",
                column: "votacionId",
                principalTable: "SetVotaciones",
                principalColumn: "votacionId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SetPremios_SetVotaciones_votacionId",
                table: "SetPremios");

            migrationBuilder.DropColumn(
                name: "estadoFinalizado",
                table: "SetEventos");

            migrationBuilder.RenameColumn(
                name: "votacionId",
                table: "SetPremios",
                newName: "categoriaId");

            migrationBuilder.RenameIndex(
                name: "IX_SetPremios_votacionId",
                table: "SetPremios",
                newName: "IX_SetPremios_categoriaId");

            migrationBuilder.AddForeignKey(
                name: "FK_SetPremios_SetCategorias_categoriaId",
                table: "SetPremios",
                column: "categoriaId",
                principalTable: "SetCategorias",
                principalColumn: "categoriaId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
