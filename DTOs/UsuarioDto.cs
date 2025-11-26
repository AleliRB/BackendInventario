namespace Factory.Back.DTOs
{
    public class UsuarioDTO
    {
        public int IdUser { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string TipoUsuario { get; set; } = string.Empty;
        public string EstadoUser { get; set; } = string.Empty;
        public EmpleadoDto? Empleado { get; set; }
    }
}
