using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
using ComercioRopa.Datos;
using ComercioRopa.Utilidades;

namespace ComercioRopa.Formularios
{
    /// <summary>Abre cada reporte en el visor. Ojo: "dsX" = DataSet del .rdlc.</summary>
    public static class Impresiones
    {
        /// <summary>R1 · Clientes activos.</summary>
        public static void ListadoClientes(IWin32Window ventana)
        {
            try
            {
                DataTable datos = ReporteDatos.Clientes();
                Mostrar(ventana, "rptClientes", "Listado de clientes",
                        new[] { new ReportDataSource("dsClientes", datos) });
            }
            catch (Exception ex)
            {
                Mensajes.MostrarError(ex);
            }
        }

        /// <summary>R2 · Lista de precios. idCategoria null = todas.</summary>
        public static void ListaPrecios(IWin32Window ventana, int? idCategoria, string nombreCategoria)
        {
            try
            {
                DataTable datos = ReporteDatos.Productos(idCategoria);
                Mostrar(ventana, "rptProductos", "Lista de precios",
                        new[] { new ReportDataSource("dsProductos", datos) },
                        new ReportParameter("Categoria", nombreCategoria));
            }
            catch (Exception ex)
            {
                Mensajes.MostrarError(ex);
            }
        }

        /// <summary>R3 · Stock bajo. idCategoria null = todas.</summary>
        public static void StockBajo(IWin32Window ventana, int? idCategoria, string nombreCategoria)
        {
            try
            {
                DataTable datos = ReporteDatos.StockBajo(idCategoria);
                Mostrar(ventana, "rptStockBajo", "Stock bajo",
                        new[] { new ReportDataSource("dsStockBajo", datos) },
                        new ReportParameter("Categoria", nombreCategoria));
            }
            catch (Exception ex)
            {
                Mensajes.MostrarError(ex);
            }
        }

        /// <summary>R4 · Comprobante (si está anulada, lo marca en rojo).</summary>
        public static void Comprobante(IWin32Window ventana, int idVenta)
        {
            try
            {
                DataTable cabecera = VentaDatos.ObtenerCabecera(idVenta);
                DataTable detalle = VentaDatos.ObtenerDetalle(idVenta);
                if (cabecera.Rows.Count == 0)
                {
                    Mensajes.Advertencia("No existe la venta Nº " + idVenta + ".");
                    return;
                }

                // Dos DataSets: cabecera y renglones
                Mostrar(ventana, "rptComprobanteVenta", "Comprobante Nº " + idVenta.ToString("00000000"),
                        new[] { new ReportDataSource("dsCabecera", cabecera),
                                new ReportDataSource("dsDetalle", detalle) },
                        new ReportParameter("DatosComercio", ConfigurationManager.AppSettings["DatosComercio"]));
            }
            catch (Exception ex)
            {
                Mensajes.MostrarError(ex);
            }
        }

        /// <summary>R5 · Ventas cerradas entre dos fechas.</summary>
        public static void VentasPorPeriodo(IWin32Window ventana, DateTime desde, DateTime hasta)
        {
            try
            {
                DataTable datos = ReporteDatos.VentasPorFecha(desde, hasta);
                Mostrar(ventana, "rptVentasPorFecha", "Ventas por período",
                        new[] { new ReportDataSource("dsVentas", datos) },
                        new ReportParameter("Desde", desde.ToString("dd/MM/yyyy")),
                        new ReportParameter("Hasta", hasta.ToString("dd/MM/yyyy")));
            }
            catch (Exception ex)
            {
                Mensajes.MostrarError(ex);
            }
        }

        // Suma Comercio y Usuario a los parámetros y abre el visor
        private static void Mostrar(IWin32Window ventana, string reporte, string titulo,
                                    ReportDataSource[] datos, params ReportParameter[] extras)
        {
            List<ReportParameter> parametros = new List<ReportParameter>();
            parametros.Add(new ReportParameter("Comercio", ConfigurationManager.AppSettings["NombreComercio"]));
            parametros.Add(new ReportParameter("Usuario", Sesion.Nombre));
            parametros.AddRange(extras);

            using (frmVisorReporte visor = new frmVisorReporte(reporte, titulo, datos, parametros.ToArray()))
            {
                visor.ShowDialog(ventana);
            }
        }
    }
}
