using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Factory.Back.Entidades
{
    public class Salidas
    {
        [Key]
        public int IdSalida { get; set; }
        [StringLength(200)]
        public required String DestinoSalida { get; set; } = string.Empty;
        public required DateTime FechaSalida { get; set;  }
        public DateTime? FechaDevolucion { get; set; }
        public string? ResponsableDevol { get; set; }

        public required int GeneradorSalida { get; set; }
        // FK hacia Empleado (quien genera la salida)
        public int IdEmp { get; set; }
        [ForeignKey("IdEmp")]
        public Empleado? Empleado { get; set; }

        // Relación: Una salida tiene muchos detalles
        public ICollection<DetalleSalida>? DetallesSalida { get; set; }
    }
}
