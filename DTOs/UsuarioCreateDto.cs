namespace Factory.Back.DTOs
{
    public class UsuarioCreateDto
    {
        public string Nombre { get; set; } = string.Empty;
        public string Contraseña { get; set; } = string.Empty;
        public string TipoUsuario { get; set; } = string.Empty;
        public int IdEmp { get; set; }
    }
}
