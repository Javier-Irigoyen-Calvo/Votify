using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Votify.Migrations
{
    /// <inheritdoc />
    public partial class CorrecionNombreTablaDimensionesValor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DimensionValorVoto_DimensionValor_DimensionesValordimension~",
                table: "DimensionValorVoto");

            migrationBuilder.DropPrimaryKey(
                name: "PK_DimensionValor",
                table: "DimensionValor");

            migrationBuilder.RenameTable(
                name: "DimensionValor",
                newName: "SetDimensionesValor");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SetDimensionesValor",
                table: "SetDimensionesValor",
                column: "dimensionId");

            migrationBuilder.AddForeignKey(
                name: "FK_DimensionValorVoto_SetDimensionesValor_DimensionesValordime~",
                table: "DimensionValorVoto",
                column: "DimensionesValordimensionId",
                principalTable: "SetDimensionesValor",
                principalColumn: "dimensionId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DimensionValorVoto_SetDimensionesValor_DimensionesValordime~",
                table: "DimensionValorVoto");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SetDimensionesValor",
                table: "SetDimensionesValor");

            migrationBuilder.RenameTable(
                name: "SetDimensionesValor",
                newName: "DimensionValor");

            migrationBuilder.AddPrimaryKey(
                name: "PK_DimensionValor",
                table: "DimensionValor",
                column: "dimensionId");

            migrationBuilder.AddForeignKey(
                name: "FK_DimensionValorVoto_DimensionValor_DimensionesValordimension~",
                table: "DimensionValorVoto",
                column: "DimensionesValordimensionId",
                principalTable: "DimensionValor",
                principalColumn: "dimensionId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
