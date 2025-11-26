namespace Factory.Back.DTOs
{
    public class SalidaDto
    {
        public int IdSalida { get; set; }
        public string DestinoSalida { get; set; } = string.Empty;
        public DateTime FechaSalida { get; set; }
        public DateTime? FechaDevolucion { get; set; }
        public string? Empleado { get; set; }
        public List<DetalleSalidaDto>? Detalles { get; set; }
    }
}
