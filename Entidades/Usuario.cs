using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Factory.Back.Entidades
{
    public class Usuario
    {
        [Key]
        public int IdUser { get; set; }
        [StringLength(50)]
        public required String Nombre { get; set; } = string.Empty;
        [StringLength(255)]
        public required String Contraseña { get; set; } = string.Empty;
        [StringLength(50)]

        public required String TipoUsuario { get; set; } = string.Empty; // Administrador, Almacenero, Secretariado
        [StringLength(20)]
        public required String EstadoUser {  get; set; } = "Activo"; // Activo, Bloqueado
        // FK hacia Empleado
        public int IdEmp { get; set; }
        [ForeignKey("IdEmp")]
        public Empleado? Empleado { get; set; }
    }
}
