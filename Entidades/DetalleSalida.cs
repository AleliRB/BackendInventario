using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Factory.Back.Entidades
{
    public class DetalleSalida
    {
        [Key]
        public int IdSalida {  get; set; }
        [Key]
        public int CodProducto { get; set; }
        public required int StockSalida { get; set; }
       
        // FK hacia Salidas
        [ForeignKey("IdSalida")]
        public Salidas? Salida { get; set; }

        // FK hacia Bienes
        [ForeignKey("CodProducto")]
        public Productos? productos { get; set; }
    }
}
