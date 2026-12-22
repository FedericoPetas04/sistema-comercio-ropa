using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using ComercioRopa.Entidades;

namespace ComercioRopa.Datos
{
    /// <summary>Registrar, consultar y anular ventas.</summary>
    public static class VentaDatos
    {
        /// <summary>Guarda la venta en UNA transacción. Si algo falla, se deshace todo.</summary>
        public static int Registrar(int idCliente, int idUsuario, int idMetodoPago, IEnumerable<ItemVenta> items)
        {
            using (SqlConnection cn = Conexion.Crear())
            {
                cn.Open();
                using (SqlTransaction tx = cn.BeginTransaction())
                {
                    try
                    {
                        // 1) Cabecera
                        int idVenta;
                        using (SqlCommand cmd = Comando("spu_altaVenta", cn, tx))
                        {
                            cmd.Parameters.AddWithValue("@id_cliente", idCliente);
                            cmd.Parameters.AddWithValue("@id_usuario", idUsuario);
                            cmd.Parameters.AddWithValue("@id_metodo_pago", idMetodoPago);
                            SqlParameter pId = cmd.Parameters.Add("@id_venta", SqlDbType.Int);
                            pId.Direction = ParameterDirection.Output;
                            cmd.ExecuteNonQuery();
                            idVenta = (int)pId.Value;
                        }

                        // 2) Renglones (descuenta stock)
                        foreach (ItemVenta item in items)
                        {
                            using (SqlCommand cmd = Comando("spu_altaDetalleVenta", cn, tx))
                            {
                                cmd.Parameters.AddWithValue("@id_venta", idVenta);
                                cmd.Parameters.AddWithValue("@id_producto", item.IdProducto);
                                cmd.Parameters.AddWithValue("@cantidad", item.Cantidad);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        // 3) Totales y CERRADA
                        using (SqlCommand cmd = Comando("spu_cerrarVenta", cn, tx))
                        {
                            cmd.Parameters.AddWithValue("@id_venta", idVenta);
                            cmd.ExecuteNonQuery();
                        }

                        tx.Commit();
                        return idVenta;
                    }
                    catch
                    {
                        tx.Rollback();   // deshace todo
                        throw;           // el form muestra el error
                    }
                }
            }
        }

        // Comando dentro de la transacción (misma cn y tx)
        private static SqlCommand Comando(string sp, SqlConnection cn, SqlTransaction tx)
        {
            SqlCommand cmd = new SqlCommand(sp, cn, tx);
            cmd.CommandType = CommandType.StoredProcedure;
            return cmd;
        }

        /// <summary>Ventas entre dos fechas. null = sin filtro.</summary>
        public static DataTable Listar(DateTime desde, DateTime hasta, int? idCliente, string estado)
        {
            return Conexion.EjecutarTabla("spu_mostrarVentas",
                Conexion.P("@desde", desde.Date),
                Conexion.P("@hasta", hasta.Date),
                Conexion.P("@id_cliente", idCliente),
                Conexion.P("@estado", estado));
        }

        /// <summary>Cabecera de una venta (1 fila).</summary>
        public static DataTable ObtenerCabecera(int idVenta)
        {
            return Conexion.EjecutarTabla("spu_obtenerVentaCabecera", Conexion.P("@id_venta", idVenta));
        }

        /// <summary>Renglones de una venta.</summary>
        public static DataTable ObtenerDetalle(int idVenta)
        {
            return Conexion.EjecutarTabla("spu_mostrarDetalleVenta", Conexion.P("@id_venta", idVenta));
        }

        /// <summary>Anula una venta cerrada y devuelve el stock.</summary>
        public static void Anular(int idVenta, string motivo)
        {
            Conexion.EjecutarNoQuery("spu_anularVenta",
                Conexion.P("@id_venta", idVenta),
                Conexion.P("@motivo", motivo));
        }
    }
}
