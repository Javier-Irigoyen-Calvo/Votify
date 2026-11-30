using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Votify.Migrations
{
    /// <inheritdoc />
    public partial class Certificados : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SetCertificados",
                columns: table => new
                {
                    CertificadoId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Tipo = table.Column<int>(type: "integer", nullable: false),
                    NombreParticipante = table.Column<string>(type: "text", nullable: false),
                    NombreEvento = table.Column<string>(type: "text", nullable: false),
                    FechaEmision = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CodigoVerificacion = table.Column<string>(type: "text", nullable: false),
                    UsuarioId = table.Column<int>(type: "integer", nullable: false),
                    EventoId = table.Column<int>(type: "integer", nullable: false),
                    PremioId = table.Column<int>(type: "integer", nullable: true),
                    Posicion = table.Column<int>(type: "integer", nullable: true),
                    Titulo = table.Column<string>(type: "text", nullable: true),
                    Subtitulo = table.Column<string>(type: "text", nullable: true),
                    TextoPrincipal = table.Column<string>(type: "text", nullable: true),
                    ArchivoPdf = table.Column<byte[]>(type: "bytea", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SetCertificados", x => x.CertificadoId);
                    table.ForeignKey(
                        name: "FK_SetCertificados_SetEventos_EventoId",
                        column: x => x.EventoId,
                        principalTable: "SetEventos",
                        principalColumn: "eventoId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SetCertificados_SetPremios_PremioId",
                        column: x => x.PremioId,
                        principalTable: "SetPremios",
                        principalColumn: "premioId");
                    table.ForeignKey(
                        name: "FK_SetCertificados_SetUsuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "SetUsuarios",
                        principalColumn: "usuarioId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SetCertificados_EventoId",
                table: "SetCertificados",
                column: "EventoId");

            migrationBuilder.CreateIndex(
                name: "IX_SetCertificados_PremioId",
                table: "SetCertificados",
                column: "PremioId");

            migrationBuilder.CreateIndex(
                name: "IX_SetCertificados_UsuarioId",
                table: "SetCertificados",
                column: "UsuarioId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SetCertificados");
        }
    }
}
