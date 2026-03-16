using ApiProductosCategorias.Entities;

namespace ApiProductosCategorias.Repositories
{
    public interface IElementoRepository
    {
        Task<List<Elemento>> ObtenerTodos();
        Task<Elemento?> ObtenerPorId(int id);
        Task<Elemento> Crear(Elemento elemento);
        Task<Elemento> Actualizar(Elemento elemento);
        Task<bool> Eliminar(int id);
    }
}