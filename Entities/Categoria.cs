namespace ApiProductosCategorias.Entities
{
    public class Categoria
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public bool Activo { get; set; }

        public List<Elemento> Elementos { get; set; } = new List<Elemento>();
    }
}