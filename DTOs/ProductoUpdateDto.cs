namespace Factory.Back.DTOs
{
    public class ProductoUpdateDto
    {
        public string? Nombre { get; set; }
        public string? Ubicacion { get; set; }
        public string? Descripcion { get; set; }
        public int? StockTotal { get; set; }
        public int? StockActual { get; set; }
        public int? IdCategoria { get; set; }
        public int? IdProveedor { get; set; }
    }
}
