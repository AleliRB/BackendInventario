using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Factory.Back.Entidades
{
    public class Productos
    {
        [Key] // Esto indica que Id es la clave primaria
        public int IdProd { get; set; }
        [StringLength(100)]
        public required String Nombre { get; set; } = string.Empty;
        [StringLength(200)]
        public required String Ubicacion {  get; set; } = string.Empty;
        [StringLength(500)]
        public required String Descripcion {  get; set; } = string.Empty;
        public required int StockTotal { get; set; }
        public required int StockActual { get; set; }
        // FK hacia Categoria
        public int IdCategoria { get; set; }
        [ForeignKey("IdCategoria")]
        public Categoria? Categoria { get; set; }

        // FK hacia Proveedor
        public int IdProveedor { get; set; }
        [ForeignKey("IdProveedor")]
        public Proveedor? Proveedor { get; set; }

        // Relación: Un producto puede estar en muchas salidas (a través de DetallesSalida)
        public ICollection<DetalleSalida>? DetallesSalida { get; set; }

 
    }
}
