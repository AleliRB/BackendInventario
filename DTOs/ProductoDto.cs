namespace Factory.Back.DTOs
{
    public class ProductoDto
    {
        public int IdProd { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Ubicacion { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public int StockTotal { get; set; }
        public int StockActual { get; set; }
        public string? Categoria { get; set; }
        public string? Proveedor { get; set; }
    }
}
