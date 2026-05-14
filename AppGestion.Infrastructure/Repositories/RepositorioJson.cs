using System.Text.Json;
using AppGestion.Application.Interfaces;

namespace AppGestion.Infrastructure.Repositories;

public class RepositorioJson<T> : IRepositorio<T> where T : class
{
    private readonly string _filePath;

    public RepositorioJson(string nombreArchivo)
    {
        // Guardamos los archivos en la misma carpeta de ejecución con el nombre proporcionado (ej. "tareas.json")
        _filePath = nombreArchivo;
        
        if (!File.Exists(_filePath))
        {
            File.WriteAllText(_filePath, "[]");
        }
    }

    public List<T> ObtenerTodos()
    {
        var json = File.ReadAllText(_filePath);
        if (string.IsNullOrWhiteSpace(json)) return new List<T>();
        
        return JsonSerializer.Deserialize<List<T>>(json) ?? new List<T>();
    }

    public T? ObtenerPorId(Guid id)
    {
        var todos = ObtenerTodos();
        // Usamos reflection básico para buscar por Id, asumiendo que T tiene una propiedad Id
        var propiedadId = typeof(T).GetProperty("Id");
        
        return todos.FirstOrDefault(x => 
        {
            var valorId = propiedadId?.GetValue(x);
            return valorId != null && (Guid)valorId == id;
        });
    }

    public void Agregar(T entidad)
    {
        var todos = ObtenerTodos();
        todos.Add(entidad);
        Guardar(todos);
    }

    public void Actualizar(T entidad)
    {
        var todos = ObtenerTodos();
        var propiedadId = typeof(T).GetProperty("Id");
        var idEntidad = (Guid)propiedadId!.GetValue(entidad)!;

        var index = todos.FindIndex(x => (Guid)propiedadId.GetValue(x)! == idEntidad);
        if (index != -1)
        {
            todos[index] = entidad;
            Guardar(todos);
        }
    }

    public void Eliminar(Guid id)
    {
        var todos = ObtenerTodos();
        var propiedadId = typeof(T).GetProperty("Id");
        
        todos.RemoveAll(x => (Guid)propiedadId!.GetValue(x)! == id);
        Guardar(todos);
    }

    private void Guardar(List<T> datos)
    {
        var opciones = new JsonSerializerOptions { WriteIndented = true };
        var json = JsonSerializer.Serialize(datos, opciones);
        File.WriteAllText(_filePath, json);
    }
}
