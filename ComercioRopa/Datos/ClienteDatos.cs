using System.Data;
using System.Data.SqlClient;
using ComercioRopa.Entidades;

namespace ComercioRopa.Datos
{
    /// <summary>ABM de clientes.</summary>
    public static class ClienteDatos
    {
        /// <summary>Lista para la grilla (busca por nombre o CUIT).</summary>
        public static DataTable Listar(string filtro, bool soloActivos)
        {
            return Conexion.EjecutarTabla("spu_mostrarClientes",
                Conexion.P("@filtro", string.IsNullOrWhiteSpace(filtro) ? null : filtro.Trim()),
                Conexion.P("@solo_activos", soloActivos));
        }

        /// <summary>Un cliente con su IVA. null si no existe.</summary>
        public static DataRow Obtener(int idCliente)
        {
            DataTable dt = Conexion.EjecutarTabla("spu_obtenerCliente", Conexion.P("@id_cliente", idCliente));
            return dt.Rows.Count == 0 ? null : dt.Rows[0];
        }

        /// <summary>Alta. Devuelve el id nuevo.</summary>
        public static int Alta(Cliente c)
        {
            // Salida: el id nuevo
            SqlParameter pId = new SqlParameter("@id_cliente", SqlDbType.Int) { Direction = ParameterDirection.Output };

            Conexion.EjecutarNoQuery("spu_altaCliente",
                Conexion.P("@razon_social", c.RazonSocial),
                Conexion.P("@cuit_dni", c.CuitDni),
                Conexion.P("@id_condicion", c.IdCondicion),
                Conexion.P("@telefono", c.Telefono),
                Conexion.P("@email", c.Email),
                Conexion.P("@direccion", c.Direccion),
                pId);

            return (int)pId.Value;
        }

        /// <summary>Modifica (también reactiva).</summary>
        public static void Modificar(Cliente c)
        {
            Conexion.EjecutarNoQuery("spu_updateCliente",
                Conexion.P("@id_cliente", c.IdCliente),
                Conexion.P("@razon_social", c.RazonSocial),
                Conexion.P("@cuit_dni", c.CuitDni),
                Conexion.P("@id_condicion", c.IdCondicion),
                Conexion.P("@telefono", c.Telefono),
                Conexion.P("@email", c.Email),
                Conexion.P("@direccion", c.Direccion),
                Conexion.P("@activo", c.Activo));
        }

        /// <summary>Baja lógica. CONSUMIDOR FINAL no se puede dar de baja (50020).</summary>
        public static void Baja(int idCliente)
        {
            Conexion.EjecutarNoQuery("spu_bajaCliente", Conexion.P("@id_cliente", idCliente));
        }
    }
}
