using BibliotecaApi.Application.DTOs;
using BibliotecaApi.Application.Interfaces;
using BibliotecaApi.Domain.Entities;
using BibliotecaApi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaApi.Application.Services;

public sealed class LibroService(BibliotecaDbContext contexto) : ILibroService
{
    public async Task<IReadOnlyList<LibroAnteriorDto>> ObtenerLibrosAntesDe2000Async(
        CancellationToken cancellationToken)
    {
        return await contexto.Libros
            .AsNoTracking()
            .Where(libro => libro.AnioPublicacion < 2000)
            .OrderBy(libro => libro.AnioPublicacion)
            .Select(libro => new LibroAnteriorDto
            {
                LibroId = libro.LibroId,
                Titulo = libro.Titulo,
                AnioPublicacion = libro.AnioPublicacion
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<LibroPopularDto>> ObtenerLibrosPopularesAsync(
        CancellationToken cancellationToken)
    {
        var desde = DateTime.UtcNow.AddMonths(-6);

        return await contexto.Prestamos
            .AsNoTracking()
            .Where(prestamo => prestamo.FechaPrestamo >= desde)
            .GroupBy(prestamo => new
            {
                prestamo.LibroId,
                prestamo.Libro.Titulo,
                prestamo.Libro.AutorId
            })
            .OrderByDescending(grupo => grupo.Count())
            .ThenBy(grupo => grupo.Key.Titulo)
            .Select(grupo => new LibroPopularDto
            {
                LibroId = grupo.Key.LibroId,
                Titulo = grupo.Key.Titulo,
                AutorId = grupo.Key.AutorId,
                TotalPrestamos = grupo.Count()
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<EstadisticaGeneroDto>> ObtenerEstadisticasPorGeneroAsync(
        CancellationToken cancellationToken)
    {
        return await contexto.Libros
            .AsNoTracking()
            .GroupBy(libro => libro.Genero ?? "Sin género")
            .Select(grupo => new EstadisticaGeneroDto
            {
                Genero = grupo.Key,
                TotalLibros = grupo.Count(),
                TotalPrestamos = grupo.SelectMany(libro => libro.Prestamos).Count()
            })
            .OrderByDescending(item => item.TotalPrestamos)
            .ThenBy(item => item.Genero)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<EstadisticaAutorDto>> ObtenerEstadisticasPorAutorAsync(
        CancellationToken cancellationToken)
    {
        return await contexto.Autores
            .AsNoTracking()
            .Select(autor => new EstadisticaAutorDto
            {
                AutorId = autor.AutorId,
                Autor = autor.Nombre,
                TotalLibros = autor.Libros.Count,
                TotalPrestamos = autor.Libros.SelectMany(libro => libro.Prestamos).Count()
            })
            .OrderByDescending(item => item.TotalPrestamos)
            .ThenBy(item => item.Autor)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<LibroDetalleDto>> FiltrarAsync(
        FiltrarLibrosDto filtros,
        CancellationToken cancellationToken)
    {
        var consulta = contexto.Libros.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(filtros.Genero))
        {
            var genero = filtros.Genero.Trim();
            consulta = consulta.Where(libro => libro.Genero == genero);
        }

        if (filtros.AnioDesde.HasValue)
        {
            consulta = consulta.Where(libro => libro.AnioPublicacion >= filtros.AnioDesde.Value);
        }

        if (filtros.AnioHasta.HasValue)
        {
            consulta = consulta.Where(libro => libro.AnioPublicacion <= filtros.AnioHasta.Value);
        }

        if (filtros.AutorId.HasValue)
        {
            consulta = consulta.Where(libro => libro.AutorId == filtros.AutorId.Value);
        }

        return await consulta
            .OrderBy(libro => libro.Titulo)
            .Select(libro => new LibroDetalleDto
            {
                LibroId = libro.LibroId,
                Titulo = libro.Titulo,
                AutorId = libro.AutorId,
                AnioPublicacion = libro.AnioPublicacion,
                Genero = libro.Genero
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<LibroDetalleDto?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken)
    {
        return await contexto.Libros
            .AsNoTracking()
            .Where(libro => libro.LibroId == id)
            .Select(libro => new LibroDetalleDto
            {
                LibroId = libro.LibroId,
                Titulo = libro.Titulo,
                AutorId = libro.AutorId,
                AnioPublicacion = libro.AnioPublicacion,
                Genero = libro.Genero
            })
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<(bool AutorExiste, LibroDetalleDto? Libro)> CrearAsync(
        CrearLibroDto dto,
        CancellationToken cancellationToken)
    {
        var autorExiste = await contexto.Autores
            .AsNoTracking()
            .AnyAsync(autor => autor.AutorId == dto.AutorId, cancellationToken);

        if (!autorExiste)
        {
            return (false, null);
        }

        var libro = new Libro
        {
            Titulo = dto.Titulo.Trim(),
            AutorId = dto.AutorId,
            AnioPublicacion = dto.AnioPublicacion,
            Genero = string.IsNullOrWhiteSpace(dto.Genero) ? null : dto.Genero.Trim()
        };

        contexto.Libros.Add(libro);
        await contexto.SaveChangesAsync(cancellationToken);

        return (true, new LibroDetalleDto
        {
            LibroId = libro.LibroId,
            Titulo = libro.Titulo,
            AutorId = libro.AutorId,
            AnioPublicacion = libro.AnioPublicacion,
            Genero = libro.Genero
        });
    }
}
