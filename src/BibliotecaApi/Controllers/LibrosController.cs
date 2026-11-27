using BibliotecaApi.Application.DTOs;
using BibliotecaApi.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BibliotecaApi.Controllers;

[ApiController]
[Route("libros")]
public class LibrosController(ILibroService servicio) : ControllerBase
{
    [HttpGet("antes-de-2000")]
    public async Task<ActionResult<IReadOnlyList<LibroAnteriorDto>>> ObtenerAntesDe2000(
        CancellationToken cancellationToken)
    {
        var libros = await servicio.ObtenerLibrosAntesDe2000Async(cancellationToken);
        return Ok(libros);
    }

    [HttpGet("populares")]
    public async Task<ActionResult<IReadOnlyList<LibroPopularDto>>> ObtenerPopulares(
        CancellationToken cancellationToken)
    {
        return Ok(await servicio.ObtenerLibrosPopularesAsync(cancellationToken));
    }

    [HttpGet("estadisticas/genero")]
    public async Task<ActionResult<IReadOnlyList<EstadisticaGeneroDto>>> EstadisticasPorGenero(
        CancellationToken cancellationToken)
    {
        return Ok(await servicio.ObtenerEstadisticasPorGeneroAsync(cancellationToken));
    }

    [HttpGet("estadisticas/autor")]
    public async Task<ActionResult<IReadOnlyList<EstadisticaAutorDto>>> EstadisticasPorAutor(
        CancellationToken cancellationToken)
    {
        return Ok(await servicio.ObtenerEstadisticasPorAutorAsync(cancellationToken));
    }

    [HttpGet("filtrar")]
    public async Task<ActionResult<IReadOnlyList<LibroDetalleDto>>> Filtrar(
        [FromQuery] FiltrarLibrosDto filtros,
        CancellationToken cancellationToken)
    {
        return Ok(await servicio.FiltrarAsync(filtros, cancellationToken));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<LibroDetalleDto>> ObtenerPorId(
        int id,
        CancellationToken cancellationToken)
    {
        var libro = await servicio.ObtenerPorIdAsync(id, cancellationToken);
        return libro is null ? NotFound(new { mensaje = "Libro no encontrado." }) : Ok(libro);
    }

    [HttpPost]
    [Authorize(Roles = "admin")]
    public async Task<ActionResult<LibroDetalleDto>> Crear(
        CrearLibroDto dto,
        CancellationToken cancellationToken)
    {
        var resultado = await servicio.CrearAsync(dto, cancellationToken);

        if (!resultado.AutorExiste)
        {
            return NotFound(new { mensaje = "El autor indicado no existe." });
        }

        return CreatedAtAction(nameof(ObtenerPorId), new { id = resultado.Libro!.LibroId }, resultado.Libro);
    }
}
