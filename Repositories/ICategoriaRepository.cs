using ApiProductosCategorias.Entities;

namespace ApiProductosCategorias.Repositories
{
    public interface ICategoriaRepository
    {
        Task<List<Categoria>> ObtenerTodas();
        Task<Categoria?> ObtenerPorId(int id);
        Task<Categoria> Crear(Categoria categoria);
    }
}