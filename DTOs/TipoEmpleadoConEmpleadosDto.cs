namespace Factory.Back.DTOs
{
    public class TipoEmpleadoConEmpleadosDto
    {
        public int IdTipEmp { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public List<EmpleadoSimpleDto>? Empleados { get; set; }
    }
}
