using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BiblioMariana.Migrations
{
    /// <inheritdoc />
    public partial class Mari : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Usuarios",
                newName: "UsuarioId");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Prestamos",
                newName: "PrestamoId");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Libros",
                newName: "LibroId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "UsuarioId",
                table: "Usuarios",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "PrestamoId",
                table: "Prestamos",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "LibroId",
                table: "Libros",
                newName: "Id");
        }
    }
}
