namespace ComercioRopa.Entidades
{
    /// <summary>Producto = prenda + talle + color (tabla productos).</summary>
    public class Producto
    {
        public int IdProducto { get; set; }
        public string CodigoBarra { get; set; }   // opcional, no se repite
        public string Descripcion { get; set; }
        public int IdCategoria { get; set; }
        public int IdTalle { get; set; }
        public int IdColor { get; set; }
        public decimal PrecioCosto { get; set; }  // plata → decimal
        public decimal PrecioVenta { get; set; }  // con IVA incluido
        public int Stock { get; set; }
        public int StockMinimo { get; set; }      // por debajo = stock bajo
        public bool Activo { get; set; } = true;  // false = dado de baja
    }
}
