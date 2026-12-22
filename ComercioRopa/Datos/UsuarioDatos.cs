using System.Data;
using System.Data.SqlClient;
using ComercioRopa.Entidades;

namespace ComercioRopa.Datos
{
    /// <summary>Login, ABM de usuarios y claves (la base guarda solo el hash).</summary>
    public static class UsuarioDatos
    {
        /// <summary>Login: 1 fila si entra, 0 si no.</summary>
        public static DataTable Login(string usuario, string clave)
        {
            return Conexion.EjecutarTabla("spu_login",
                Conexion.P("@usuario", usuario),
                Conexion.P("@clave", clave));
        }

        /// <summary>Todos los usuarios, activos o no.</summary>
        public static DataTable Listar()
        {
            return Conexion.EjecutarTabla("spu_mostrarUsuarios");
        }

        /// <summary>Alta con su clave. Devuelve el id nuevo.</summary>
        public static int Alta(Usuario u, string clave)
        {
            SqlParameter pId = new SqlParameter("@id_usuario", SqlDbType.Int) { Direction = ParameterDirection.Output };

            Conexion.EjecutarNoQuery("spu_altaUsuario",
                Conexion.P("@usuario", u.NombreUsuario),
                Conexion.P("@nombre", u.Nombre),
                Conexion.P("@clave", clave),
                Conexion.P("@rol", u.Rol),
                pId);

            return (int)pId.Value;
        }

        /// <summary>Modifica nombre, rol y activo (el login no cambia).</summary>
        public static void Modificar(Usuario u)
        {
            Conexion.EjecutarNoQuery("spu_updateUsuario",
                Conexion.P("@id_usuario", u.IdUsuario),
                Conexion.P("@nombre", u.Nombre),
                Conexion.P("@rol", u.Rol),
                Conexion.P("@activo", u.Activo));
        }

        /// <summary>El ADMIN pone una clave nueva (sin pedir la anterior).</summary>
        public static void ResetearClave(int idUsuario, string claveNueva)
        {
            Conexion.EjecutarNoQuery("spu_resetearClave",
                Conexion.P("@id_usuario", idUsuario),
                Conexion.P("@clave_nueva", claveNueva));
        }

        /// <summary>Cambia la clave propia. Clave actual mal → error 50010.</summary>
        public static void CambiarClave(int idUsuario, string claveActual, string claveNueva)
        {
            Conexion.EjecutarNoQuery("spu_cambiarClave",
                Conexion.P("@id_usuario", idUsuario),
                Conexion.P("@clave_actual", claveActual),
                Conexion.P("@clave_nueva", claveNueva));
        }
    }
}
