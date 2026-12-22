namespace ComercioRopa.Entidades
{
    /// <summary>Renglón del carrito. Se graba recién al finalizar la venta.</summary>
    public class ItemVenta
    {
        public int IdProducto { get; set; }
        public string Descripcion { get; set; }
        public string Talle { get; set; }
        public string Color { get; set; }
        public decimal PrecioUnitario { get; set; }
        public int Cantidad { get; set; }
        public int StockDisponible { get; set; }  // para avisar; la base controla igual

        // precio × cantidad
        public decimal Subtotal
        {
            get { return PrecioUnitario * Cantidad; }
        }
    }
}
