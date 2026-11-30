using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Votify.Migrations
{
    /// <inheritdoc />
    public partial class BorrarComentarios : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SetComentarios");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SetComentarios",
                columns: table => new
                {
                    comentarioId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    proyectoId = table.Column<int>(type: "integer", nullable: false),
                    usuarioId = table.Column<int>(type: "integer", nullable: false),
                    texto = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SetComentarios", x => x.comentarioId);
                    table.ForeignKey(
                        name: "FK_SetComentarios_SetProyectos_proyectoId",
                        column: x => x.proyectoId,
                        principalTable: "SetProyectos",
                        principalColumn: "proyectoId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SetComentarios_SetUsuarios_usuarioId",
                        column: x => x.usuarioId,
                        principalTable: "SetUsuarios",
                        principalColumn: "usuarioId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SetComentarios_proyectoId",
                table: "SetComentarios",
                column: "proyectoId");

            migrationBuilder.CreateIndex(
                name: "IX_SetComentarios_usuarioId",
                table: "SetComentarios",
                column: "usuarioId");
        }
    }
}
