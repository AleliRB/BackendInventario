namespace Factory.Back.DTOs
{
    public class SalidaCreateDto
    {
        public string DestinoSalida { get; set; } = string.Empty;
        public DateTime FechaSalida { get; set; }
        public int IdEmp { get; set; }
        public List<DetalleSalidaCreateDto> Detalles { get; set; } = new();
    }
}
