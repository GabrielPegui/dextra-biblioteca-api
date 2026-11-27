using BibliotecaApi.Application.DTOs;

namespace BibliotecaApi.Application.Interfaces;

public interface IPrestamoService
{
    Task<IReadOnlyList<PrestamoNoDevueltoDto>> ObtenerNoDevueltosAsync(CancellationToken cancellationToken);
    Task<(bool Existe, bool FechaValida)> ActualizarDevolucionAsync(int id, DateTime fechaDevolucion, CancellationToken cancellationToken);
    Task<bool> EliminarAsync(int id, CancellationToken cancellationToken);
}
