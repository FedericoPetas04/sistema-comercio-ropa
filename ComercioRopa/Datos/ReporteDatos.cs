using System;
using System.Data;

namespace ComercioRopa.Datos
{
    /// <summary>Datos de los reportes. Ojo: columnas = campos del .rdlc.</summary>
    public static class ReporteDatos
    {
        /// <summary>R1 · Clientes activos.</summary>
        public static DataTable Clientes()
        {
            return Conexion.EjecutarTabla("spu_mostrarClientes",
                Conexion.P("@filtro", null),
                Conexion.P("@solo_activos", true));
        }

        /// <summary>R2 · Lista de precios y stock. idCategoria null = todas.</summary>
        public static DataTable Productos(int? idCategoria)
        {
            return Conexion.EjecutarTabla("spu_mostrarProductos",
                Conexion.P("@filtro", null),
                Conexion.P("@id_categoria", idCategoria),
                Conexion.P("@solo_activos", true));
        }

        /// <summary>R3 · Stock bajo. idCategoria null = todas.</summary>
        public static DataTable StockBajo(int? idCategoria)
        {
            return Conexion.EjecutarTabla("spu_productosStockBajo",
                Conexion.P("@id_categoria", idCategoria));
        }

        /// <summary>R5 · Ventas cerradas entre dos fechas.</summary>
        public static DataTable VentasPorFecha(DateTime desde, DateTime hasta)
        {
            return Conexion.EjecutarTabla("spu_rptVentasPorFecha",
                Conexion.P("@desde", desde.Date),
                Conexion.P("@hasta", hasta.Date));
        }
    }
}
