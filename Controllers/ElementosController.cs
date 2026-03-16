using ApiProductosCategorias.Entities;
using ApiProductosCategorias.Services;
using Microsoft.AspNetCore.Mvc;

namespace ApiProductosCategorias.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ElementosController : ControllerBase
    {
        private readonly ElementoService _elementoService;
        private readonly CategoriaService _categoriaService;

        public ElementosController(ElementoService elementoService, CategoriaService categoriaService)
        {
            _elementoService = elementoService;
            _categoriaService = categoriaService;
        }

        [HttpGet]
        public async Task<ActionResult<List<Elemento>>> Get()
        {
            var elementos = await _elementoService.ObtenerTodos();
            return Ok(elementos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Elemento>> GetPorId(int id)
        {
            var elemento = await _elementoService.ObtenerPorId(id);

            if (elemento == null)
                return NotFound("Elemento no encontrado");

            return Ok(elemento);
        }

        [HttpPost]
        public async Task<ActionResult<Elemento>> Post([FromBody] Elemento elemento)
        {
            try
            {
                var categoria = await _categoriaService.ObtenerPorId(elemento.CategoriaId);

                if (categoria == null)
                    return BadRequest("La categoría no existe");

                var nuevoElemento = await _elementoService.Crear(elemento);
                return Ok(nuevoElemento);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Elemento>> Put(int id, [FromBody] Elemento elemento)
        {
            try
            {
                var elementoExistente = await _elementoService.ObtenerPorId(id);

                if (elementoExistente == null)
                    return NotFound("Elemento no encontrado");

                var categoria = await _categoriaService.ObtenerPorId(elemento.CategoriaId);

                if (categoria == null)
                    return BadRequest("La categoría no existe");

                elementoExistente.Nombre = elemento.Nombre;
                elementoExistente.Descripcion = elemento.Descripcion;
                elementoExistente.CategoriaId = elemento.CategoriaId;
                elementoExistente.Activo = elemento.Activo;

                var actualizado = await _elementoService.Actualizar(elementoExistente);

                return Ok(actualizado);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var eliminado = await _elementoService.Eliminar(id);

            if (!eliminado)
                return NotFound("Elemento no encontrado");

            return Ok("Elemento eliminado correctamente");
        }
    }
}