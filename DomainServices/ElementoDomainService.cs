using ApiProductosCategorias.Entities;

namespace ApiProductosCategorias.DomainServices
{
    public class ElementoDomainService
    {
        public void ValidarElemento(Elemento elemento)
        {
            if (string.IsNullOrWhiteSpace(elemento.Nombre))
                throw new Exception("El nombre del elemento es obligatorio");

            if (string.IsNullOrWhiteSpace(elemento.Descripcion))
                throw new Exception("La descripción es obligatoria");

            if (elemento.CategoriaId <= 0)
                throw new Exception("Debe asignar una categoría válida");
        }
    }
}