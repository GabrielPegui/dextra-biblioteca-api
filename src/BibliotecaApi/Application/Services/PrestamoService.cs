using BibliotecaApi.Application.DTOs;
using BibliotecaApi.Application.Interfaces;
using BibliotecaApi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaApi.Application.Services;

public sealed class PrestamoService(BibliotecaDbContext contexto) : IPrestamoService
{
    public async Task<IReadOnlyList<PrestamoNoDevueltoDto>> ObtenerNoDevueltosAsync(
        CancellationToken cancellationToken)
    {
        return await contexto.Prestamos
            .AsNoTracking()
            .Where(prestamo => prestamo.FechaDevolucion == null)
            .Select(prestamo => new PrestamoNoDevueltoDto
            {
                AutorId = prestamo.Libro.AutorId,
                Nombre = prestamo.Libro.Autor.Nombre,
                LibroId = prestamo.LibroId,
                Titulo = prestamo.Libro.Titulo
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<(bool Existe, bool FechaValida)> ActualizarDevolucionAsync(
        int id,
        DateTime fechaDevolucion,
        CancellationToken cancellationToken)
    {
        var prestamo = await contexto.Prestamos
            .SingleOrDefaultAsync(item => item.PrestamoId == id, cancellationToken);

        if (prestamo is null)
        {
            return (false, false);
        }

        if (fechaDevolucion < prestamo.FechaPrestamo)
        {
            return (true, false);
        }

        prestamo.FechaDevolucion = fechaDevolucion;
        await contexto.SaveChangesAsync(cancellationToken);

        return (true, true);
    }

    public async Task<bool> EliminarAsync(int id, CancellationToken cancellationToken)
    {
        var prestamo = await contexto.Prestamos
            .SingleOrDefaultAsync(item => item.PrestamoId == id, cancellationToken);

        if (prestamo is null)
        {
            return false;
        }

        contexto.Prestamos.Remove(prestamo);
        await contexto.SaveChangesAsync(cancellationToken);
        return true;
    }
}
