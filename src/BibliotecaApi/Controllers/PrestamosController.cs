using BibliotecaApi.Application.DTOs;
using BibliotecaApi.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BibliotecaApi.Controllers;

[ApiController]
[Route("prestamos")]
public class PrestamosController(IPrestamoService servicio) : ControllerBase
{
    [HttpGet("no-devueltos")]
    public async Task<ActionResult<IReadOnlyList<PrestamoNoDevueltoDto>>> ObtenerNoDevueltos(
        CancellationToken cancellationToken)
    {
        var prestamos = await servicio.ObtenerNoDevueltosAsync(cancellationToken);
        return Ok(prestamos);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "admin,user")]
    public async Task<IActionResult> ActualizarDevolucion(
        int id,
        ActualizarDevolucionDto dto,
        CancellationToken cancellationToken)
    {
        var resultado = await servicio.ActualizarDevolucionAsync(id, dto.FechaDevolucion, cancellationToken);

        if (!resultado.Existe)
        {
            return NotFound(new { mensaje = "Préstamo no encontrado." });
        }

        if (!resultado.FechaValida)
        {
            return BadRequest(new { mensaje = "La fecha de devolución no puede ser anterior a la fecha del préstamo." });
        }

        return Ok(new { mensaje = "Préstamo actualizado correctamente." });
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> Eliminar(int id, CancellationToken cancellationToken)
    {
        var eliminado = await servicio.EliminarAsync(id, cancellationToken);
        return eliminado
            ? Ok(new { mensaje = "Préstamo eliminado correctamente." })
            : NotFound(new { mensaje = "Préstamo no encontrado." });
    }
}
