using ApiProductosCategorias.Data;
using ApiProductosCategorias.Entities;
using Microsoft.EntityFrameworkCore;

namespace ApiProductosCategorias.Repositories
{
    public class ElementoRepository : IElementoRepository
    {
        private readonly AppDbContext _context;

        public ElementoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Elemento>> ObtenerTodos()
        {
            return await _context.Elementos.Include(x => x.Categoria).ToListAsync();
        }

        public async Task<Elemento?> ObtenerPorId(int id)
        {
            return await _context.Elementos.Include(x => x.Categoria)
                                           .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Elemento> Crear(Elemento elemento)
        {
            _context.Elementos.Add(elemento);
            await _context.SaveChangesAsync();
            return elemento;
        }

        public async Task<Elemento> Actualizar(Elemento elemento)
        {
            _context.Elementos.Update(elemento);
            await _context.SaveChangesAsync();
            return elemento;
        }

        public async Task<bool> Eliminar(int id)
        {
            var elemento = await _context.Elementos.FindAsync(id);

            if (elemento == null)
                return false;

            _context.Elementos.Remove(elemento);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}