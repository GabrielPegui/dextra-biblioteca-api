using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BibliotecaApi.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AgregarIndicesExtras : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Prestamos_FechaPrestamo_LibroId",
                table: "Prestamos",
                columns: new[] { "fecha_prestamo", "libro_id" });

            migrationBuilder.CreateIndex(
                name: "IX_Libros_Filtros",
                table: "Libros",
                columns: new[] { "genero", "año_publicacion", "autor_id" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Prestamos_FechaPrestamo_LibroId",
                table: "Prestamos");

            migrationBuilder.DropIndex(
                name: "IX_Libros_Filtros",
                table: "Libros");
        }
    }
}
