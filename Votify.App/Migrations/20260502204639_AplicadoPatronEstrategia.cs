using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Votify.Migrations
{
    /// <inheritdoc />
    public partial class AplicadoPatronEstrategia : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SetVotosExpertos");

            migrationBuilder.DropTable(
                name: "SetVotosPopulares");

            migrationBuilder.DropColumn(
                name: "votosRestantes",
                table: "SetInscripciones");

            migrationBuilder.AddColumn<double>(
                name: "puntuacionFinal",
                table: "SetVotos",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "puntuacionFinal",
                table: "SetVotos");

            migrationBuilder.AddColumn<int>(
                name: "votosRestantes",
                table: "SetInscripciones",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "SetVotosExpertos",
                columns: table => new
                {
                    votoId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SetVotosExpertos", x => x.votoId);
                    table.ForeignKey(
                        name: "FK_SetVotosExpertos_SetVotos_votoId",
                        column: x => x.votoId,
                        principalTable: "SetVotos",
                        principalColumn: "votoId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SetVotosPopulares",
                columns: table => new
                {
                    votoId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SetVotosPopulares", x => x.votoId);
                    table.ForeignKey(
                        name: "FK_SetVotosPopulares_SetVotos_votoId",
                        column: x => x.votoId,
                        principalTable: "SetVotos",
                        principalColumn: "votoId",
                        onDelete: ReferentialAction.Cascade);
                });
        }
    }
}
