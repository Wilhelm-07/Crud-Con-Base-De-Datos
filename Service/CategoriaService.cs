using ApiProductosCategorias.Entities;
using ApiProductosCategorias.Repositories;

namespace ApiProductosCategorias.Services
{
    public class CategoriaService
    {
        private readonly ICategoriaRepository _categoriaRepository;

        public CategoriaService(ICategoriaRepository categoriaRepository)
        {
            _categoriaRepository = categoriaRepository;
        }

        public async Task<List<Categoria>> ObtenerTodas()
        {
            return await _categoriaRepository.ObtenerTodas();
        }

        public async Task<Categoria?> ObtenerPorId(int id)
        {
            return await _categoriaRepository.ObtenerPorId(id);
        }

        public async Task<Categoria> Crear(Categoria categoria)
        {
            if (string.IsNullOrWhiteSpace(categoria.Nombre))
                throw new Exception("El nombre de la categoría es obligatorio");

            return await _categoriaRepository.Crear(categoria);
        }
    }
}