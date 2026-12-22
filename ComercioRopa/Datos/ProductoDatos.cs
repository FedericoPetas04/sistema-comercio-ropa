using System.Data;
using System.Data.SqlClient;
using ComercioRopa.Entidades;

namespace ComercioRopa.Datos
{
    /// <summary>ABM de productos.</summary>
    public static class ProductoDatos
    {
        /// <summary>Lista para la grilla. idCategoria null = todas.</summary>
        public static DataTable Listar(string filtro, int? idCategoria, bool soloActivos)
        {
            return Conexion.EjecutarTabla("spu_mostrarProductos",
                Conexion.P("@filtro", string.IsNullOrWhiteSpace(filtro) ? null : filtro.Trim()),
                Conexion.P("@id_categoria", idCategoria),
                Conexion.P("@solo_activos", soloActivos));
        }

        /// <summary>Un producto con categoría, talle y color. null si no existe.</summary>
        public static DataRow Obtener(int idProducto)
        {
            DataTable dt = Conexion.EjecutarTabla("spu_obtenerProducto", Conexion.P("@id_producto", idProducto));
            return dt.Rows.Count == 0 ? null : dt.Rows[0];
        }

        /// <summary>Alta. Devuelve el id nuevo.</summary>
        public static int Alta(Producto p)
        {
            SqlParameter pId = new SqlParameter("@id_producto", SqlDbType.Int) { Direction = ParameterDirection.Output };

            Conexion.EjecutarNoQuery("spu_altaProducto",
                Conexion.P("@codigo_barra", p.CodigoBarra),
                Conexion.P("@descripcion", p.Descripcion),
                Conexion.P("@id_categoria", p.IdCategoria),
                Conexion.P("@id_talle", p.IdTalle),
                Conexion.P("@id_color", p.IdColor),
                Conexion.P("@precio_costo", p.PrecioCosto),
                Conexion.P("@precio_venta", p.PrecioVenta),
                Conexion.P("@stock", p.Stock),
                Conexion.P("@stock_minimo", p.StockMinimo),
                pId);

            return (int)pId.Value;
        }

        /// <summary>Modifica (también reactiva).</summary>
        public static void Modificar(Producto p)
        {
            Conexion.EjecutarNoQuery("spu_updateProducto",
                Conexion.P("@id_producto", p.IdProducto),
                Conexion.P("@codigo_barra", p.CodigoBarra),
                Conexion.P("@descripcion", p.Descripcion),
                Conexion.P("@id_categoria", p.IdCategoria),
                Conexion.P("@id_talle", p.IdTalle),
                Conexion.P("@id_color", p.IdColor),
                Conexion.P("@precio_costo", p.PrecioCosto),
                Conexion.P("@precio_venta", p.PrecioVenta),
                Conexion.P("@stock", p.Stock),
                Conexion.P("@stock_minimo", p.StockMinimo),
                Conexion.P("@activo", p.Activo));
        }

        /// <summary>Baja lógica (puede tener ventas, no se borra).</summary>
        public static void Baja(int idProducto)
        {
            Conexion.EjecutarNoQuery("spu_bajaProducto", Conexion.P("@id_producto", idProducto));
        }
    }
}
