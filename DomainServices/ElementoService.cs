using ApiProductosCategorias.Entities;
using ApiProductosCategorias.Repositories;
using ApiProductosCategorias.DomainServices;

namespace ApiProductosCategorias.Services
{
    public class ElementoService
    {
        private readonly IElementoRepository _elementoRepository;
        private readonly ElementoDomainService _domainService;

        public ElementoService(
            IElementoRepository elementoRepository,
            ElementoDomainService domainService)
        {
            _elementoRepository = elementoRepository;
            _domainService = domainService;
        }

        public async Task<List<Elemento>> ObtenerTodos()
        {
            return await _elementoRepository.ObtenerTodos();
        }

        public async Task<Elemento?> ObtenerPorId(int id)
        {
            return await _elementoRepository.ObtenerPorId(id);
        }

        public async Task<Elemento> Crear(Elemento elemento)
        {
            _domainService.ValidarElemento(elemento);
            return await _elementoRepository.Crear(elemento);
        }

        public async Task<Elemento> Actualizar(Elemento elemento)
        {
            _domainService.ValidarElemento(elemento);
            return await _elementoRepository.Actualizar(elemento);
        }

        public async Task<bool> Eliminar(int id)
        {
            return await _elementoRepository.Eliminar(id);
        }
    }
}