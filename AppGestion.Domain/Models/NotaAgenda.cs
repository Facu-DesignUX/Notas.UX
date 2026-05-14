namespace AppGestion.Domain.Models;

public class NotaAgenda
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Titulo { get; set; } = string.Empty;
    public string Detalle { get; set; } = string.Empty;
    public DateTime FechaCreacion { get; set; } = DateTime.Now;
}
