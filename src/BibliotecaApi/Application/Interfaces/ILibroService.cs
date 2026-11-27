using BibliotecaApi.Application.DTOs;

namespace BibliotecaApi.Application.Interfaces;

public interface ILibroService
{
    Task<IReadOnlyList<LibroAnteriorDto>> ObtenerLibrosAntesDe2000Async(CancellationToken cancellationToken);
    Task<IReadOnlyList<LibroPopularDto>> ObtenerLibrosPopularesAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<EstadisticaGeneroDto>> ObtenerEstadisticasPorGeneroAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<EstadisticaAutorDto>> ObtenerEstadisticasPorAutorAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<LibroDetalleDto>> FiltrarAsync(FiltrarLibrosDto filtros, CancellationToken cancellationToken);
    Task<LibroDetalleDto?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken);
    Task<(bool AutorExiste, LibroDetalleDto? Libro)> CrearAsync(CrearLibroDto dto, CancellationToken cancellationToken);
}
