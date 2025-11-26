namespace Factory.Back.DTOs
{
    public class LoginResponseDto
    {
        public int IdUser { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string TipoUsuario { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
        public EmpleadoDto? Empleado { get; set; }
    }
}
