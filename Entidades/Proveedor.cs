using System.ComponentModel.DataAnnotations;

namespace Factory.Back.Entidades
{
    public class Proveedor
    {
        [Key]
        public int Id { get; set; }
        [StringLength(200)]
        public required String RazonSocial { get; set; } = string.Empty;
        [StringLength(200)]
        public required String Direccion { get; set; } = string.Empty;
        [StringLength(20)]
        public required string Telefono { get; set; } = string.Empty;
        [EmailAddress]
        [StringLength(100)]
        public required String Email { get; set; } = string.Empty;
        [StringLength(20)]
        public string Estado { get; set; } = "Activo"; // Activo, Bloqueado
        // Solo una colección de navegación (NO es una FK)
        public ICollection<Productos>? Productos { get; set; }
    }
}
