using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BibliotecaApi.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class InicialCrearBaseDatos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Autores",
                columns: table => new
                {
                    autor_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    nombre = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    nacionalidad = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Autores", x => x.autor_id);
                });

            migrationBuilder.CreateTable(
                name: "Libros",
                columns: table => new
                {
                    libro_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    titulo = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    autor_id = table.Column<int>(type: "int", nullable: false),
                    año_publicacion = table.Column<int>(type: "int", nullable: false),
                    genero = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Libros", x => x.libro_id);
                    table.ForeignKey(
                        name: "FK_Libros_Autores_autor_id",
                        column: x => x.autor_id,
                        principalTable: "Autores",
                        principalColumn: "autor_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Prestamos",
                columns: table => new
                {
                    prestamo_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    libro_id = table.Column<int>(type: "int", nullable: false),
                    fecha_prestamo = table.Column<DateTime>(type: "datetime2", nullable: false),
                    fecha_devolucion = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Prestamos", x => x.prestamo_id);
                    table.ForeignKey(
                        name: "FK_Prestamos_Libros_libro_id",
                        column: x => x.libro_id,
                        principalTable: "Libros",
                        principalColumn: "libro_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Autores",
                columns: new[] { "autor_id", "nacionalidad", "nombre" },
                values: new object[,]
                {
                    { 1, "Colombiana", "Gabriel García Márquez" },
                    { 2, "Británica", "Jane Austen" },
                    { 3, "Francesa", "Julio Verne" }
                });

            migrationBuilder.InsertData(
                table: "Libros",
                columns: new[] { "libro_id", "año_publicacion", "autor_id", "genero", "titulo" },
                values: new object[,]
                {
                    { 1, 1967, 1, "Novela", "Cien años de soledad" },
                    { 2, 1813, 2, "Romance", "Orgullo y prejuicio" },
                    { 3, 1864, 3, "Aventura", "Viaje al centro de la Tierra" }
                });

            migrationBuilder.InsertData(
                table: "Prestamos",
                columns: new[] { "prestamo_id", "fecha_devolucion", "fecha_prestamo", "libro_id" },
                values: new object[,]
                {
                    { 1, null, new DateTime(2026, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 1 },
                    { 2, new DateTime(2026, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 1, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 2 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Libros_autor_id",
                table: "Libros",
                column: "autor_id");

            migrationBuilder.CreateIndex(
                name: "IX_Prestamos_FechaDevolucion",
                table: "Prestamos",
                column: "fecha_devolucion");

            migrationBuilder.CreateIndex(
                name: "IX_Prestamos_LibroId",
                table: "Prestamos",
                column: "libro_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Prestamos");

            migrationBuilder.DropTable(
                name: "Libros");

            migrationBuilder.DropTable(
                name: "Autores");
        }
    }
}
