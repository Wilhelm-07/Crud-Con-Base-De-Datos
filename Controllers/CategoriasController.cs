using ApiProductosCategorias.Entities;
using ApiProductosCategorias.Services;
using Microsoft.AspNetCore.Mvc;

namespace ApiProductosCategorias.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriasController : ControllerBase
    {
        private readonly CategoriaService _categoriaService;

        public CategoriasController(CategoriaService categoriaService)
        {
            _categoriaService = categoriaService;
        }

        [HttpGet]
        public async Task<ActionResult<List<Categoria>>> Get()
        {
            var categorias = await _categoriaService.ObtenerTodas();
            return Ok(categorias);
        }

        [HttpPost]
        public async Task<ActionResult<Categoria>> Post([FromBody] Categoria categoria)
        {
            try
            {
                var nuevaCategoria = await _categoriaService.Crear(categoria);
                return Ok(nuevaCategoria);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}