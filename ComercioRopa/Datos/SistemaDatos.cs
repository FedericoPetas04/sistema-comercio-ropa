using System.Data;

namespace ComercioRopa.Datos
{
    /// <summary>Resumen del día y backup (frmMain).</summary>
    public static class SistemaDatos
    {
        /// <summary>Ventas de hoy, total de hoy y productos con stock bajo.</summary>
        public static DataRow ResumenDelDia()
        {
            return Conexion.EjecutarTabla("spu_resumenDelDia").Rows[0];
        }

        /// <summary>Backup completo. Devuelve la ruta del .bak.</summary>
        public static string Backup(string carpeta)
        {
            return (string)Conexion.EjecutarEscalar("spu_backupFull", Conexion.P("@carpeta", carpeta));
        }
    }
}
