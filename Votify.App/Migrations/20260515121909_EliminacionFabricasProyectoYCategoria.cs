using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Votify.Migrations
{
    /// <inheritdoc />
    public partial class EliminacionFabricasProyectoYCategoria : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SetCategoriasPredeterminadas");

            migrationBuilder.DropTable(
                name: "SetProyectosPredeterminados");

            migrationBuilder.DropColumn(
                name: "nombrePortada",
                table: "SetProyectos");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "nombrePortada",
                table: "SetProyectos",
                type: "text",
                nullable: false,
                defaultValue: "");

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
        }
    }
}
