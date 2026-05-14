namespace AppGestion.Application.Interfaces;

public interface IRepositorio<T>
{
    List<T> ObtenerTodos();
    T? ObtenerPorId(Guid id);
    void Agregar(T entidad);
    void Actualizar(T entidad);
    void Eliminar(Guid id);
}
