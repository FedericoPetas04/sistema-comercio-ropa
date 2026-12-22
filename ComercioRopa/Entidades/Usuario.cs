namespace ComercioRopa.Entidades
{
    /// <summary>Usuario del sistema. Sin clave: la base guarda solo el hash.</summary>
    public class Usuario
    {
        public int IdUsuario { get; set; }
        public string NombreUsuario { get; set; }   // para entrar (login)
        public string Nombre { get; set; }          // para mostrar
        public string Rol { get; set; }             // ADMIN o VENDEDOR
        public bool Activo { get; set; } = true;    // false = dado de baja
    }
}
