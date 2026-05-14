namespace AppGestion.Domain.Models;

public class SubTarea
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Titulo { get; set; } = string.Empty;
    public bool EstaCompletada { get; set; } = false;
}
