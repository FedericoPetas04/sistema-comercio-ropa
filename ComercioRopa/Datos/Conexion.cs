using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace ComercioRopa.Datos
{
    /// <summary>Único lugar que se conecta a SQL Server.</summary>
    public static class Conexion
    {
        private static readonly string cadena =
            ConfigurationManager.ConnectionStrings["cnComercio"].ConnectionString;

        /// <summary>Conexión nueva. Usar con using.</summary>
        public static SqlConnection Crear()
        {
            return new SqlConnection(cadena);
        }

        /// <summary>Prueba la conexión (error si no conecta).</summary>
        public static void Probar()
        {
            using (SqlConnection cn = Crear())
            {
                cn.Open();
            }
        }

        /// <summary>Texto "base @ servidor" para la barra de estado.</summary>
        public static string Descripcion()
        {
            SqlConnectionStringBuilder datos = new SqlConnectionStringBuilder(cadena);
            return datos.InitialCatalog + " @ " + datos.DataSource;
        }

        /// <summary>Parámetro (null → DBNull).</summary>
        public static SqlParameter P(string nombre, object valor)
        {
            return new SqlParameter(nombre, valor ?? DBNull.Value);
        }

        /// <summary>SP que devuelve filas.</summary>
        public static DataTable EjecutarTabla(string sp, params SqlParameter[] parametros)
        {
            using (SqlConnection cn = Crear())
            using (SqlCommand cmd = new SqlCommand(sp, cn))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddRange(parametros);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        /// <summary>SP sin filas (alta, modificar, baja).</summary>
        public static int EjecutarNoQuery(string sp, params SqlParameter[] parametros)
        {
            using (SqlConnection cn = Crear())
            using (SqlCommand cmd = new SqlCommand(sp, cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddRange(parametros);
                cn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        /// <summary>SP que devuelve un solo valor.</summary>
        public static object EjecutarEscalar(string sp, params SqlParameter[] parametros)
        {
            using (SqlConnection cn = Crear())
            using (SqlCommand cmd = new SqlCommand(sp, cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddRange(parametros);
                cn.Open();
                object resultado = cmd.ExecuteScalar();
                return resultado == DBNull.Value ? null : resultado;
            }
        }
    }
}
