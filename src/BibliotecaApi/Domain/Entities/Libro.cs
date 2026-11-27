namespace BibliotecaApi.Domain.Entities;

public class Libro
{
    public int LibroId { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public int AutorId { get; set; }
    public int AnioPublicacion { get; set; }
    public string? Genero { get; set; }

    public Autor Autor { get; set; } = null!;
    public ICollection<Prestamo> Prestamos { get; set; } = new List<Prestamo>();
}
