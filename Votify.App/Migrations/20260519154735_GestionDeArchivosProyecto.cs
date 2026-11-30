using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Votify.Migrations
{
    /// <inheritdoc />
    public partial class GestionDeArchivosProyecto : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SetArchivosProyecto",
                columns: table => new
                {
                    archivoProyectoId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nombreArchivo = table.Column<string>(type: "text", nullable: false),
                    nombreUnicoArchivo = table.Column<string>(type: "text", nullable: false),
                    urlArchivo = table.Column<string>(type: "text", nullable: false),
                    tamanoArchivo = table.Column<long>(type: "bigint", nullable: false),
                    fechaSubida = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    proyectoId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SetArchivosProyecto", x => x.archivoProyectoId);
                    table.ForeignKey(
                        name: "FK_SetArchivosProyecto_SetProyectos_proyectoId",
                        column: x => x.proyectoId,
                        principalTable: "SetProyectos",
                        principalColumn: "proyectoId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SetArchivosProyecto_proyectoId",
                table: "SetArchivosProyecto",
                column: "proyectoId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SetArchivosProyecto");
        }
    }
}
