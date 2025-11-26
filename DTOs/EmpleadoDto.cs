namespace Factory.Back.DTOs
{
    public class EmpleadoDto
    {
        public int IdEmp { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
        public int Dni { get; set; }
        public int Telefono { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;
        public string? TipoEmpleado { get; set; }
    }
}
