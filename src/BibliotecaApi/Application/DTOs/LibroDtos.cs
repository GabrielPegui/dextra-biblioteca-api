using System.ComponentModel.DataAnnotations;

namespace BibliotecaApi.Application.DTOs;

public sealed class LibroAnteriorDto
{
    public int LibroId { get; init; }
    public string Titulo { get; init; } = string.Empty;
    public int AnioPublicacion { get; init; }
}

public sealed class LibroPopularDto
{
    public int LibroId { get; init; }
    public string Titulo { get; init; } = string.Empty;
    public int AutorId { get; init; }
    public int TotalPrestamos { get; init; }
}

public sealed class EstadisticaGeneroDto
{
    public string Genero { get; init; } = string.Empty;
    public int TotalLibros { get; init; }
    public int TotalPrestamos { get; init; }
}

public sealed class EstadisticaAutorDto
{
    public int AutorId { get; init; }
    public string Autor { get; init; } = string.Empty;
    public int TotalLibros { get; init; }
    public int TotalPrestamos { get; init; }
}

public sealed class FiltrarLibrosDto
{
    public string? Genero { get; init; }
    public int? AnioDesde { get; init; }
    public int? AnioHasta { get; init; }
    public int? AutorId { get; init; }
}

public sealed class LibroDetalleDto
{
    public int LibroId { get; init; }
    public string Titulo { get; init; } = string.Empty;
    public int AutorId { get; init; }
    public int AnioPublicacion { get; init; }
    public string? Genero { get; init; }
}

public sealed class CrearLibroDto
{
    [Required, StringLength(250, MinimumLength = 1)]
    public string Titulo { get; init; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int AutorId { get; init; }

    [Range(1, 9999)]
    public int AnioPublicacion { get; init; }

    [StringLength(100)]
    public string? Genero { get; init; }
}

public sealed class PrestamoNoDevueltoDto
{
    public int AutorId { get; init; }
    public string Nombre { get; init; } = string.Empty;
    public int LibroId { get; init; }
    public string Titulo { get; init; } = string.Empty;
}

public sealed class ActualizarDevolucionDto
{
    [Required]
    public DateTime FechaDevolucion { get; init; }
}
