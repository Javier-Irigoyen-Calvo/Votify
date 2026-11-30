using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Votify.Migrations
{
    /// <inheritdoc />
    public partial class CorrecionNombrePortada : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "nombreArchivoProtada",
                table: "SetProyectos");

            migrationBuilder.AlterColumn<string>(
                name: "urlPortada",
                table: "SetProyectos",
                type: "text",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "nombrePortada",
                table: "SetProyectos",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "nombrePortada",
                table: "SetProyectos");

            migrationBuilder.AlterColumn<string>(
                name: "urlPortada",
                table: "SetProyectos",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AddColumn<string>(
                name: "nombreArchivoProtada",
                table: "SetProyectos",
                type: "text",
                nullable: true);
        }
    }
}
