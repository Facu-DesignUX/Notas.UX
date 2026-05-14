using AppGestion.Domain.Enums;

namespace AppGestion.Domain.Models;

public class Tarea
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Titulo { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public DateTime? FechaObjetivo { get; set; }
    public Prioridad Prioridad { get; set; } = Prioridad.Media;
    public string Etiqueta { get; set; } = "General";
    public bool EstaCompletada { get; set; } = false;
    
    // Lista de subtareas (checklist)
    public List<SubTarea> Subtareas { get; set; } = new();
}
