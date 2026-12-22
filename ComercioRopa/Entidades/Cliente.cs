namespace ComercioRopa.Entidades
{
    /// <summary>Cliente (tabla clientes). Solo datos.</summary>
    public class Cliente
    {
        public int IdCliente { get; set; }
        public string RazonSocial { get; set; }
        public string CuitDni { get; set; }       // opcional
        public int IdCondicion { get; set; }      // IVA → comprobante A o B
        public string Telefono { get; set; }
        public string Email { get; set; }
        public string Direccion { get; set; }
        public bool Activo { get; set; } = true;  // false = dado de baja
    }
}
