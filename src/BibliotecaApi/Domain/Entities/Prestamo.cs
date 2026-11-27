namespace BibliotecaApi.Domain.Entities;

public class Prestamo
{
    public int PrestamoId { get; set; }
    public int LibroId { get; set; }
    public DateTime FechaPrestamo { get; set; }
    public DateTime? FechaDevolucion { get; set; }

    public Libro Libro { get; set; } = null!;
}
