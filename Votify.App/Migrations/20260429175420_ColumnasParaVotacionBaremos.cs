using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Votify.Migrations
{
    /// <inheritdoc />
    public partial class ColumnasParaVotacionBaremos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "plantillaBaremosAsignada",
                table: "SetVotaciones",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "DimensionValor",
                columns: table => new
                {
                    dimensionId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nombre = table.Column<string>(type: "text", nullable: false),
                    peso = table.Column<double>(type: "double precision", nullable: false),
                    valor = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DimensionValor", x => x.dimensionId);
                });

            migrationBuilder.CreateTable(
                name: "DimensionValorVoto",
                columns: table => new
                {
                    DimensionesValordimensionId = table.Column<int>(type: "integer", nullable: false),
                    VotosvotoId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DimensionValorVoto", x => new { x.DimensionesValordimensionId, x.VotosvotoId });
                    table.ForeignKey(
                        name: "FK_DimensionValorVoto_DimensionValor_DimensionesValordimension~",
                        column: x => x.DimensionesValordimensionId,
                        principalTable: "DimensionValor",
                        principalColumn: "dimensionId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DimensionValorVoto_SetVotos_VotosvotoId",
                        column: x => x.VotosvotoId,
                        principalTable: "SetVotos",
                        principalColumn: "votoId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DimensionValorVoto_VotosvotoId",
                table: "DimensionValorVoto",
                column: "VotosvotoId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DimensionValorVoto");

            migrationBuilder.DropTable(
                name: "DimensionValor");

            migrationBuilder.DropColumn(
                name: "plantillaBaremosAsignada",
                table: "SetVotaciones");
        }
    }
}
