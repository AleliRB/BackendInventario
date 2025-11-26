using System.ComponentModel.DataAnnotations;

namespace Factory.Back.Entidades
{
    public class TiposEmpleado
    {
        [Key]
        public int IdTipEmp { get; set; }
        [StringLength(100)]
        public required string Nombre { get; set; }

        // Relación: Un tipo de empleado puede tener muchos empleados
        public ICollection<Empleado>? Empleados { get; set; }
    }
}
