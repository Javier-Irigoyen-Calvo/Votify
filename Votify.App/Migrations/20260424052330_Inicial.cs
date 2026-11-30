using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Votify.Migrations
{
    /// <inheritdoc />
    public partial class Inicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SetEventos",
                columns: table => new
                {
                    eventoId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nombre = table.Column<string>(type: "text", nullable: false),
                    PlantillaBaremoAsignada = table.Column<int>(type: "integer", nullable: true),
                    maxProyectos = table.Column<int>(type: "integer", nullable: false),
                    fechaHoraInicio = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    fechaHoraFin = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SetEventos", x => x.eventoId);
                });

            migrationBuilder.CreateTable(
                name: "SetUsuarios",
                columns: table => new
                {
                    usuarioId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nombre = table.Column<string>(type: "text", nullable: false),
                    email = table.Column<string>(type: "text", nullable: false),
                    contrasenya = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SetUsuarios", x => x.usuarioId);
                });

            migrationBuilder.CreateTable(
                name: "SetCategorias",
                columns: table => new
                {
                    categoriaId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nombre = table.Column<string>(type: "text", nullable: false),
                    descripcion = table.Column<string>(type: "text", nullable: false),
                    eventoId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SetCategorias", x => x.categoriaId);
                    table.ForeignKey(
                        name: "FK_SetCategorias_SetEventos_eventoId",
                        column: x => x.eventoId,
                        principalTable: "SetEventos",
                        principalColumn: "eventoId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SetEventosPredeterminados",
                columns: table => new
                {
                    eventoId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SetEventosPredeterminados", x => x.eventoId);
                    table.ForeignKey(
                        name: "FK_SetEventosPredeterminados_SetEventos_eventoId",
                        column: x => x.eventoId,
                        principalTable: "SetEventos",
                        principalColumn: "eventoId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SetInscripciones",
                columns: table => new
                {
                    inscripcionId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    usuarioId = table.Column<int>(type: "integer", nullable: false),
                    eventoId = table.Column<int>(type: "integer", nullable: false),
                    rol = table.Column<int>(type: "integer", nullable: false),
                    votosRestantes = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SetInscripciones", x => x.inscripcionId);
                    table.ForeignKey(
                        name: "FK_SetInscripciones_SetEventos_eventoId",
                        column: x => x.eventoId,
                        principalTable: "SetEventos",
                        principalColumn: "eventoId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SetInscripciones_SetUsuarios_usuarioId",
                        column: x => x.usuarioId,
                        principalTable: "SetUsuarios",
                        principalColumn: "usuarioId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SetProyectos",
                columns: table => new
                {
                    proyectoId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    titulo = table.Column<string>(type: "text", nullable: false),
                    descripcion = table.Column<string>(type: "text", nullable: false),
                    usuarioId = table.Column<int>(type: "integer", nullable: false),
                    eventoId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SetProyectos", x => x.proyectoId);
                    table.ForeignKey(
                        name: "FK_SetProyectos_SetEventos_eventoId",
                        column: x => x.eventoId,
                        principalTable: "SetEventos",
                        principalColumn: "eventoId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SetProyectos_SetUsuarios_usuarioId",
                        column: x => x.usuarioId,
                        principalTable: "SetUsuarios",
                        principalColumn: "usuarioId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SetCategoriasPredeterminadas",
                columns: table => new
                {
                    categoriaId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SetCategoriasPredeterminadas", x => x.categoriaId);
                    table.ForeignKey(
                        name: "FK_SetCategoriasPredeterminadas_SetCategorias_categoriaId",
                        column: x => x.categoriaId,
                        principalTable: "SetCategorias",
                        principalColumn: "categoriaId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SetPremios",
                columns: table => new
                {
                    premioId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nombre = table.Column<string>(type: "text", nullable: false),
                    descripcion = table.Column<string>(type: "text", nullable: false),
                    ganadorusuarioId = table.Column<int>(type: "integer", nullable: false),
                    categoriaId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SetPremios", x => x.premioId);
                    table.ForeignKey(
                        name: "FK_SetPremios_SetCategorias_categoriaId",
                        column: x => x.categoriaId,
                        principalTable: "SetCategorias",
                        principalColumn: "categoriaId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SetPremios_SetUsuarios_ganadorusuarioId",
                        column: x => x.ganadorusuarioId,
                        principalTable: "SetUsuarios",
                        principalColumn: "usuarioId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SetVotaciones",
                columns: table => new
                {
                    votacionId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nombre = table.Column<string>(type: "text", nullable: false),
                    categoriaId = table.Column<int>(type: "integer", nullable: false),
                    modoVotacion = table.Column<int>(type: "integer", nullable: false),
                    tipoJurado = table.Column<int>(type: "integer", nullable: false),
                    votosTotales = table.Column<int>(type: "integer", nullable: false),
                    votosAnonimos = table.Column<bool>(type: "boolean", nullable: false),
                    fechaHoraInicio = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    fechaHoraFin = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SetVotaciones", x => x.votacionId);
                    table.ForeignKey(
                        name: "FK_SetVotaciones_SetCategorias_categoriaId",
                        column: x => x.categoriaId,
                        principalTable: "SetCategorias",
                        principalColumn: "categoriaId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CategoriaProyecto",
                columns: table => new
                {
                    CategoriascategoriaId = table.Column<int>(type: "integer", nullable: false),
                    ProyectosproyectoId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CategoriaProyecto", x => new { x.CategoriascategoriaId, x.ProyectosproyectoId });
                    table.ForeignKey(
                        name: "FK_CategoriaProyecto_SetCategorias_CategoriascategoriaId",
                        column: x => x.CategoriascategoriaId,
                        principalTable: "SetCategorias",
                        principalColumn: "categoriaId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CategoriaProyecto_SetProyectos_ProyectosproyectoId",
                        column: x => x.ProyectosproyectoId,
                        principalTable: "SetProyectos",
                        principalColumn: "proyectoId",
                        onDelete: ReferentialAction.Cascade);
                });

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

            migrationBuilder.CreateTable(
                name: "SetProyectosPredeterminados",
                columns: table => new
                {
                    proyectoId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SetProyectosPredeterminados", x => x.proyectoId);
                    table.ForeignKey(
                        name: "FK_SetProyectosPredeterminados_SetProyectos_proyectoId",
                        column: x => x.proyectoId,
                        principalTable: "SetProyectos",
                        principalColumn: "proyectoId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SetVotos",
                columns: table => new
                {
                    votoId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    proyectoId = table.Column<int>(type: "integer", nullable: false),
                    puntuacion = table.Column<int>(type: "integer", nullable: false),
                    esAnonimo = table.Column<bool>(type: "boolean", nullable: false),
                    votanteusuarioId = table.Column<int>(type: "integer", nullable: false),
                    votacionId = table.Column<int>(type: "integer", nullable: false),
                    inscripcionId = table.Column<int>(type: "integer", nullable: false),
                    comentario = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SetVotos", x => x.votoId);
                    table.ForeignKey(
                        name: "FK_SetVotos_SetInscripciones_inscripcionId",
                        column: x => x.inscripcionId,
                        principalTable: "SetInscripciones",
                        principalColumn: "inscripcionId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SetVotos_SetProyectos_proyectoId",
                        column: x => x.proyectoId,
                        principalTable: "SetProyectos",
                        principalColumn: "proyectoId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SetVotos_SetUsuarios_votanteusuarioId",
                        column: x => x.votanteusuarioId,
                        principalTable: "SetUsuarios",
                        principalColumn: "usuarioId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SetVotos_SetVotaciones_votacionId",
                        column: x => x.votacionId,
                        principalTable: "SetVotaciones",
                        principalColumn: "votacionId",
                        onDelete: ReferentialAction.Cascade);
                });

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

            migrationBuilder.CreateIndex(
                name: "IX_CategoriaProyecto_ProyectosproyectoId",
                table: "CategoriaProyecto",
                column: "ProyectosproyectoId");

            migrationBuilder.CreateIndex(
                name: "IX_SetCategorias_eventoId",
                table: "SetCategorias",
                column: "eventoId");

            migrationBuilder.CreateIndex(
                name: "IX_SetComentarios_proyectoId",
                table: "SetComentarios",
                column: "proyectoId");

            migrationBuilder.CreateIndex(
                name: "IX_SetComentarios_usuarioId",
                table: "SetComentarios",
                column: "usuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_SetInscripciones_eventoId",
                table: "SetInscripciones",
                column: "eventoId");

            migrationBuilder.CreateIndex(
                name: "IX_SetInscripciones_usuarioId",
                table: "SetInscripciones",
                column: "usuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_SetPremios_categoriaId",
                table: "SetPremios",
                column: "categoriaId");

            migrationBuilder.CreateIndex(
                name: "IX_SetPremios_ganadorusuarioId",
                table: "SetPremios",
                column: "ganadorusuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_SetProyectos_eventoId",
                table: "SetProyectos",
                column: "eventoId");

            migrationBuilder.CreateIndex(
                name: "IX_SetProyectos_usuarioId",
                table: "SetProyectos",
                column: "usuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_SetUsuarios_email",
                table: "SetUsuarios",
                column: "email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SetVotaciones_categoriaId",
                table: "SetVotaciones",
                column: "categoriaId");

            migrationBuilder.CreateIndex(
                name: "IX_SetVotos_inscripcionId",
                table: "SetVotos",
                column: "inscripcionId");

            migrationBuilder.CreateIndex(
                name: "IX_SetVotos_proyectoId",
                table: "SetVotos",
                column: "proyectoId");

            migrationBuilder.CreateIndex(
                name: "IX_SetVotos_votacionId",
                table: "SetVotos",
                column: "votacionId");

            migrationBuilder.CreateIndex(
                name: "IX_SetVotos_votanteusuarioId",
                table: "SetVotos",
                column: "votanteusuarioId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CategoriaProyecto");

            migrationBuilder.DropTable(
                name: "SetCategoriasPredeterminadas");

            migrationBuilder.DropTable(
                name: "SetComentarios");

            migrationBuilder.DropTable(
                name: "SetEventosPredeterminados");

            migrationBuilder.DropTable(
                name: "SetPremios");

            migrationBuilder.DropTable(
                name: "SetProyectosPredeterminados");

            migrationBuilder.DropTable(
                name: "SetVotosExpertos");

            migrationBuilder.DropTable(
                name: "SetVotosPopulares");

            migrationBuilder.DropTable(
                name: "SetVotos");

            migrationBuilder.DropTable(
                name: "SetInscripciones");

            migrationBuilder.DropTable(
                name: "SetProyectos");

            migrationBuilder.DropTable(
                name: "SetVotaciones");

            migrationBuilder.DropTable(
                name: "SetUsuarios");

            migrationBuilder.DropTable(
                name: "SetCategorias");

            migrationBuilder.DropTable(
                name: "SetEventos");
        }
    }
}
