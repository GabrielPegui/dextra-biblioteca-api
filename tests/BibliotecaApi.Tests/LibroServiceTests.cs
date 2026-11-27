using System.ComponentModel.DataAnnotations;
using BibliotecaApi.Application.DTOs;
using BibliotecaApi.Application.Services;
using BibliotecaApi.Domain.Entities;
using BibliotecaApi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaApi.Tests;

public class LibroServiceTests
{
    [Fact]
    public async Task ObtenerLibrosAntesDe2000_DevuelveSoloLibrosAnteriores()
    {
        await using var contexto = CrearContexto();
        contexto.Libros.AddRange(
            new Libro { LibroId = 1, Titulo = "Libro antiguo", AutorId = 1, AnioPublicacion = 1999 },
            new Libro { LibroId = 2, Titulo = "Libro moderno", AutorId = 1, AnioPublicacion = 2000 });
        await contexto.SaveChangesAsync();

        var servicio = new LibroService(contexto);
        var resultado = await servicio.ObtenerLibrosAntesDe2000Async(CancellationToken.None);

        var libro = Assert.Single(resultado);
        Assert.Equal("Libro antiguo", libro.Titulo);
        Assert.Equal(1999, libro.AnioPublicacion);
    }

    [Fact]
    public async Task ObtenerLibrosPopulares_ConsideraSoloLosUltimosSeisMesesYOrdenaPorCantidad()
    {
        await using var contexto = CrearContexto();
        contexto.Libros.AddRange(
            new Libro { LibroId = 1, Titulo = "Libro más popular", AutorId = 1 },
            new Libro { LibroId = 2, Titulo = "Libro menos popular", AutorId = 1 },
            new Libro { LibroId = 3, Titulo = "Libro antiguo", AutorId = 1 });
        contexto.Prestamos.AddRange(
            new Prestamo { LibroId = 1, FechaPrestamo = DateTime.UtcNow.AddMonths(-1) },
            new Prestamo { LibroId = 1, FechaPrestamo = DateTime.UtcNow.AddMonths(-2) },
            new Prestamo { LibroId = 2, FechaPrestamo = DateTime.UtcNow.AddMonths(-1) },
            new Prestamo { LibroId = 3, FechaPrestamo = DateTime.UtcNow.AddMonths(-7) });
        await contexto.SaveChangesAsync();

        var resultado = await new LibroService(contexto)
            .ObtenerLibrosPopularesAsync(CancellationToken.None);

        Assert.Equal(2, resultado.Count);
        Assert.Equal("Libro más popular", resultado[0].Titulo);
        Assert.Equal(2, resultado[0].TotalPrestamos);
        Assert.Equal("Libro menos popular", resultado[1].Titulo);
        Assert.DoesNotContain(resultado, libro => libro.Titulo == "Libro antiguo");
    }

    [Fact]
    public async Task FiltrarAsync_AplicaGeneroAnioYAutor()
    {
        await using var contexto = CrearContexto();
        contexto.Libros.AddRange(
            new Libro { LibroId = 1, Titulo = "Aventura válida", AutorId = 1, AnioPublicacion = 1990, Genero = "Aventura" },
            new Libro { LibroId = 2, Titulo = "Aventura posterior", AutorId = 1, AnioPublicacion = 2020, Genero = "Aventura" },
            new Libro { LibroId = 3, Titulo = "Romance", AutorId = 1, AnioPublicacion = 1990, Genero = "Romance" });
        await contexto.SaveChangesAsync();

        var resultado = await new LibroService(contexto).FiltrarAsync(new FiltrarLibrosDto
        {
            Genero = "Aventura",
            AnioDesde = 1980,
            AnioHasta = 2000,
            AutorId = 1
        }, CancellationToken.None);

        var libro = Assert.Single(resultado);
        Assert.Equal("Aventura válida", libro.Titulo);
    }

    [Fact]
    public async Task ObtenerEstadisticasPorGenero_DevuelveConteos()
    {
        await using var contexto = CrearContexto();
        contexto.Libros.AddRange(
            new Libro { LibroId = 1, Titulo = "Aventura uno", AutorId = 1, Genero = "Aventura" },
            new Libro { LibroId = 2, Titulo = "Aventura dos", AutorId = 1, Genero = "Aventura" },
            new Libro { LibroId = 3, Titulo = "Romance", AutorId = 1, Genero = "Romance" });
        contexto.Prestamos.Add(new Prestamo { PrestamoId = 1, LibroId = 1, FechaPrestamo = DateTime.UtcNow });
        await contexto.SaveChangesAsync();

        var resultado = await new LibroService(contexto)
            .ObtenerEstadisticasPorGeneroAsync(CancellationToken.None);

        var aventura = Assert.Single(resultado, item => item.Genero == "Aventura");
        Assert.Equal(2, aventura.TotalLibros);
        Assert.Equal(1, aventura.TotalPrestamos);
    }

    [Fact]
    public async Task ObtenerEstadisticasPorAutor_DevuelveLibrosYPrestamosPorAutor()
    {
        await using var contexto = CrearContexto();
        contexto.Autores.Add(new Autor { AutorId = 1, Nombre = "Autor de prueba" });
        contexto.Libros.AddRange(
            new Libro { LibroId = 1, Titulo = "Libro uno", AutorId = 1, Genero = "Aventura" },
            new Libro { LibroId = 2, Titulo = "Libro dos", AutorId = 1, Genero = "Romance" });
        contexto.Prestamos.Add(new Prestamo { PrestamoId = 1, LibroId = 1, FechaPrestamo = DateTime.UtcNow });
        await contexto.SaveChangesAsync();

        var resultado = await new LibroService(contexto)
            .ObtenerEstadisticasPorAutorAsync(CancellationToken.None);

        var autor = Assert.Single(resultado);
        Assert.Equal("Autor de prueba", autor.Autor);
        Assert.Equal(2, autor.TotalLibros);
        Assert.Equal(1, autor.TotalPrestamos);
    }

    [Fact]
    public async Task CrearAsync_ConAutorExistente_CreaLibroYRecortaTexto()
    {
        await using var contexto = CrearContexto();
        contexto.Autores.Add(new Autor { AutorId = 1, Nombre = "Autor de prueba", Nacionalidad = "Dominicana" });
        await contexto.SaveChangesAsync();

        var servicio = new LibroService(contexto);
        var resultado = await servicio.CrearAsync(new CrearLibroDto
        {
            Titulo = "  Libro nuevo  ",
            AutorId = 1,
            AnioPublicacion = 2026,
            Genero = "  Prueba  "
        }, CancellationToken.None);

        Assert.True(resultado.AutorExiste);
        Assert.NotNull(resultado.Libro);
        Assert.Equal("Libro nuevo", resultado.Libro!.Titulo);
        Assert.Equal("Prueba", resultado.Libro.Genero);
    }

    [Fact]
    public async Task CrearAsync_ConAutorInexistente_NoCreaLibro()
    {
        await using var contexto = CrearContexto();
        var servicio = new LibroService(contexto);

        var resultado = await servicio.CrearAsync(new CrearLibroDto
        {
            Titulo = "Libro sin autor",
            AutorId = 999,
            AnioPublicacion = 2026
        }, CancellationToken.None);

        Assert.False(resultado.AutorExiste);
        Assert.Null(resultado.Libro);
        Assert.Empty(await contexto.Libros.ToListAsync());
    }

    [Fact]
    public void CrearLibroDto_Invalido_FallaValidacion()
    {
        var dto = new CrearLibroDto
        {
            Titulo = string.Empty,
            AutorId = 0,
            AnioPublicacion = 0
        };
        var resultados = new List<ValidationResult>();

        var esValido = Validator.TryValidateObject(
            dto,
            new ValidationContext(dto),
            resultados,
            validateAllProperties: true);

        Assert.False(esValido);
        Assert.NotEmpty(resultados);
    }

    private static BibliotecaDbContext CrearContexto()
    {
        var opciones = new DbContextOptionsBuilder<BibliotecaDbContext>()
            .UseInMemoryDatabase($"BibliotecaTests-{Guid.NewGuid()}")
            .Options;

        return new BibliotecaDbContext(opciones);
    }
}
