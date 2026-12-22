using System.Data;

namespace ComercioRopa.Utilidades
{
    /// <summary>Quién está logueado (se carga en el login).</summary>
    public static class Sesion
    {
        public static int IdUsuario { get; private set; }
        public static string Usuario { get; private set; }
        public static string Nombre { get; private set; }
        public static string Rol { get; private set; }

        public static bool EstaIniciada { get { return IdUsuario > 0; } }
        public static bool EsAdmin { get { return Rol == "ADMIN"; } }

        public static void Iniciar(DataRow fila)
        {
            IdUsuario = (int)fila["id_usuario"];
            Usuario   = (string)fila["usuario"];
            Nombre    = (string)fila["nombre"];
            Rol       = (string)fila["rol"];
        }

        public static void Cerrar()
        {
            IdUsuario = 0;
            Usuario = null;
            Nombre = null;
            Rol = null;
        }
    }
}
