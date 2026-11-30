using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Votify.Migrations
{
    /// <inheritdoc />
    public partial class TablaRankingManual : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SetRankingsManuales",
                columns: table => new
                {
                    rankingManualId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    votacionId = table.Column<int>(type: "integer", nullable: false),
                    proyectoId = table.Column<int>(type: "integer", nullable: false),
                    posicion = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SetRankingsManuales", x => x.rankingManualId);
                    table.ForeignKey(
                        name: "FK_SetRankingsManuales_SetProyectos_proyectoId",
                        column: x => x.proyectoId,
                        principalTable: "SetProyectos",
                        principalColumn: "proyectoId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SetRankingsManuales_SetVotaciones_votacionId",
                        column: x => x.votacionId,
                        principalTable: "SetVotaciones",
                        principalColumn: "votacionId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SetRankingsManuales_proyectoId",
                table: "SetRankingsManuales",
                column: "proyectoId");

            migrationBuilder.CreateIndex(
                name: "IX_SetRankingsManuales_votacionId",
                table: "SetRankingsManuales",
                column: "votacionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SetRankingsManuales");
        }
    }
}
