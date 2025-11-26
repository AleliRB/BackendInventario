
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Factory.Back.Entidades
{
    public class Empleado
    {
        [Key]
        public int IdEmp { get; set; }
        [StringLength(100)]
        public required String Nombre { get; set; } = string.Empty;
        [StringLength(100)]
        public required String Apellido { get; set; } = string.Empty;
        public required int Dni {  get; set; }
        public required int Telefono { get; set; }
        [EmailAddress]
        [StringLength(100)]
        public required String Email {  get; set; } = string.Empty;
        [StringLength(200)]
        public required String Direccion { get; set; } = string.Empty;
        // FK hacia TipoEmpleado
        public int IdTipEmp { get; set; }
        [ForeignKey("IdTipEmp")]
        public TiposEmpleado? TipoEmpleado { get; set; }

        // Relación: Un empleado tiene un usuario
        public Usuario? Usuario { get; set; }

        // Relación: Un empleado puede realizar muchas salidas
        public ICollection<Salidas>? Salidas { get; set; }

    }
}
