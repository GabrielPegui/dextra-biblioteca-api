using BibliotecaApi.Domain.Entities;
using BibliotecaApi.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaApi.Infrastructure.Data;

public class BibliotecaDbContext(DbContextOptions<BibliotecaDbContext> options) : DbContext(options)
{
    public DbSet<Autor> Autores => Set<Autor>();
    public DbSet<Libro> Libros => Set<Libro>();
    public DbSet<Prestamo> Prestamos => Set<Prestamo>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Autor>(entidad =>
        {
            entidad.ToTable("Autores");
            entidad.HasKey(autor => autor.AutorId);
            entidad.Property(autor => autor.AutorId).HasColumnName("autor_id");
            entidad.Property(autor => autor.Nombre).HasColumnName("nombre").HasMaxLength(150).IsRequired();
            entidad.Property(autor => autor.Nacionalidad).HasColumnName("nacionalidad").HasMaxLength(100).IsRequired();
        });

        modelBuilder.Entity<Libro>(entidad =>
        {
            entidad.ToTable("Libros");
            entidad.HasKey(libro => libro.LibroId);
            entidad.Property(libro => libro.LibroId).HasColumnName("libro_id");
            entidad.Property(libro => libro.Titulo).HasColumnName("titulo").HasMaxLength(250).IsRequired();
            entidad.Property(libro => libro.AutorId).HasColumnName("autor_id");
            entidad.Property(libro => libro.AnioPublicacion).HasColumnName("año_publicacion").IsRequired();
            entidad.Property(libro => libro.Genero).HasColumnName("genero").HasMaxLength(100);

            entidad.HasOne(libro => libro.Autor)
                .WithMany(autor => autor.Libros)
                .HasForeignKey(libro => libro.AutorId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Prestamo>(entidad =>
        {
            entidad.ToTable("Prestamos");
            entidad.HasKey(prestamo => prestamo.PrestamoId);
            entidad.Property(prestamo => prestamo.PrestamoId).HasColumnName("prestamo_id");
            entidad.Property(prestamo => prestamo.LibroId).HasColumnName("libro_id");
            entidad.Property(prestamo => prestamo.FechaPrestamo).HasColumnName("fecha_prestamo").IsRequired();
            entidad.Property(prestamo => prestamo.FechaDevolucion).HasColumnName("fecha_devolucion");

            entidad.HasOne(prestamo => prestamo.Libro)
                .WithMany(libro => libro.Prestamos)
                .HasForeignKey(prestamo => prestamo.LibroId)
                .OnDelete(DeleteBehavior.Cascade);

            entidad.HasIndex(prestamo => prestamo.FechaDevolucion).HasDatabaseName("IX_Prestamos_FechaDevolucion");
            entidad.HasIndex(prestamo => prestamo.LibroId).HasDatabaseName("IX_Prestamos_LibroId");
            entidad.HasIndex(prestamo => new { prestamo.FechaPrestamo, prestamo.LibroId })
                .HasDatabaseName("IX_Prestamos_FechaPrestamo_LibroId");
        });

        modelBuilder.Entity<Libro>()
            .HasIndex(libro => new { libro.Genero, libro.AnioPublicacion, libro.AutorId })
            .HasDatabaseName("IX_Libros_Filtros");

        modelBuilder.Entity<Usuario>(entidad =>
        {
            entidad.ToTable("Usuarios");
            entidad.HasKey(usuario => usuario.UsuarioId);
            entidad.Property(usuario => usuario.UsuarioId).HasColumnName("usuario_id");
            entidad.Property(usuario => usuario.NombreUsuario).HasColumnName("nombre_usuario").HasMaxLength(100).IsRequired();
            entidad.Property(usuario => usuario.ClaveHash).HasColumnName("clave_hash").HasMaxLength(500).IsRequired();
            entidad.Property(usuario => usuario.Rol).HasColumnName("rol").HasMaxLength(30).IsRequired();
            entidad.Property(usuario => usuario.Activo).HasColumnName("activo").IsRequired();
            entidad.HasIndex(usuario => usuario.NombreUsuario).IsUnique();
        });

        modelBuilder.Entity<Autor>().HasData(
            new Autor { AutorId = 1, Nombre = "Gabriel García Márquez", Nacionalidad = "Colombiana" },
            new Autor { AutorId = 2, Nombre = "Jane Austen", Nacionalidad = "Británica" },
            new Autor { AutorId = 3, Nombre = "Julio Verne", Nacionalidad = "Francesa" });

        modelBuilder.Entity<Libro>().HasData(
            new Libro { LibroId = 1, Titulo = "Cien años de soledad", AutorId = 1, AnioPublicacion = 1967, Genero = "Novela" },
            new Libro { LibroId = 2, Titulo = "Orgullo y prejuicio", AutorId = 2, AnioPublicacion = 1813, Genero = "Romance" },
            new Libro { LibroId = 3, Titulo = "Viaje al centro de la Tierra", AutorId = 3, AnioPublicacion = 1864, Genero = "Aventura" });

        modelBuilder.Entity<Prestamo>().HasData(
            new Prestamo { PrestamoId = 1, LibroId = 1, FechaPrestamo = new DateTime(2026, 1, 10), FechaDevolucion = null },
            new Prestamo { PrestamoId = 2, LibroId = 2, FechaPrestamo = new DateTime(2026, 1, 12), FechaDevolucion = new DateTime(2026, 1, 20) });

        modelBuilder.Entity<Usuario>().HasData(
            new Usuario { UsuarioId = 1, NombreUsuario = "admin", ClaveHash = PasswordHasher.Hash("admin123"), Rol = "admin", Activo = true },
            new Usuario { UsuarioId = 2, NombreUsuario = "usuario", ClaveHash = PasswordHasher.Hash("usuario123"), Rol = "user", Activo = true });
    }
}
