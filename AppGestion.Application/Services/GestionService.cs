using AppGestion.Application.Interfaces;
using AppGestion.Domain.Models;

namespace AppGestion.Application.Services;

public class GestionService
{
    private readonly IRepositorio<Tarea> _tareaRepo;
    private readonly IRepositorio<NotaAgenda> _agendaRepo;

    public GestionService(IRepositorio<Tarea> tareaRepo, IRepositorio<NotaAgenda> agendaRepo)
    {
        _tareaRepo = tareaRepo;
        _agendaRepo = agendaRepo;
    }

    // --- MÉTODOS PARA TAREAS ---
    public List<Tarea> ObtenerTareas() => _tareaRepo.ObtenerTodos();

    public void AgregarTarea(Tarea tarea) => _tareaRepo.Agregar(tarea);

    public void ActualizarTarea(Tarea tarea) => _tareaRepo.Actualizar(tarea);

    public void EliminarTarea(Guid id) => _tareaRepo.Eliminar(id);

    // --- MÉTODOS PARA NOTAS DE AGENDA ---
    public List<NotaAgenda> ObtenerNotasAgenda() => _agendaRepo.ObtenerTodos();

    public void AgregarNotaAgenda(NotaAgenda nota) => _agendaRepo.Agregar(nota);
    
    public void ActualizarNotaAgenda(NotaAgenda nota) => _agendaRepo.Actualizar(nota);

    public void EliminarNotaAgenda(Guid id) => _agendaRepo.Eliminar(id);

    // --- BÚSQUEDA GLOBAL (Fuzzy Search simple) ---
    public (List<Tarea> Tareas, List<NotaAgenda> Notas) BuscarGlobal(string texto)
    {
        if (string.IsNullOrWhiteSpace(texto))
            return (new List<Tarea>(), new List<NotaAgenda>());

        var textoBusqueda = texto.ToLower();

        var tareasEncontradas = _tareaRepo.ObtenerTodos()
            .Where(t => t.Titulo.ToLower().Contains(textoBusqueda) || 
                        t.Descripcion.ToLower().Contains(textoBusqueda) ||
                        t.Etiqueta.ToLower().Contains(textoBusqueda) ||
                        t.Subtareas.Any(st => st.Titulo.ToLower().Contains(textoBusqueda)))
            .ToList();

        var notasEncontradas = _agendaRepo.ObtenerTodos()
            .Where(n => n.Titulo.ToLower().Contains(textoBusqueda) || 
                        n.Detalle.ToLower().Contains(textoBusqueda))
            .ToList();

        return (tareasEncontradas, notasEncontradas);
    }
}
