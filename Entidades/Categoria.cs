using System.ComponentModel.DataAnnotations;

namespace Factory.Back.Entidades
{
    public class Categoria
    {
        [Key]
        public  int IdCat {  get; set; }
        [StringLength(100)]
        public required String Descripcion { get; set; } = string.Empty;
        // Relación: Una categoría puede tener muchos productos
        public ICollection<Productos>? Productos { get; set; }
    }
}
