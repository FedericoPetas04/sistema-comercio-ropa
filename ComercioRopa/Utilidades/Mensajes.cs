using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace ComercioRopa.Utilidades
{
    /// <summary>Carteles estándar y errores de SQL traducidos.</summary>
    public static class Mensajes
    {
        private const string Titulo = "Comercio";

        public static void Info(string texto)
        {
            MessageBox.Show(texto, Titulo, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void Advertencia(string texto)
        {
            MessageBox.Show(texto, Titulo, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static bool Confirmar(string pregunta)
        {
            return MessageBox.Show(pregunta, Titulo, MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                   == DialogResult.Yes;
        }

        /// <summary>Muestra un error entendible.</summary>
        public static void MostrarError(Exception ex)
        {
            MessageBox.Show(TraducirError(ex), Titulo, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static string TraducirError(Exception ex)
        {
            SqlException sql = ex as SqlException;
            if (sql == null)
                return "Error inesperado: " + ex.Message;

            // Errores propios de los SP (THROW 5xxxx)
            if (sql.Number >= 50000)
                return sql.Message;

            switch (sql.Number)
            {
                case 2627:
                case 2601:
                    return "Ya existe un registro con ese dato (descripción, CUIT/DNI o código de barras).";
                case 547:
                    return "La operación viola una regla de la base de datos (relación o valor no permitido).";
                case 4060:
                    return "No se encontró la base de datos 'comercio'. Ejecutá el script de creación en SSMS.";
                case 18456:
                    return "SQL Server rechazó el inicio de sesión. Revisá la cadena de conexión en el archivo .config.";
                case -1:
                case 2:
                case 53:
                case -2:
                    return "No se pudo conectar a SQL Server (.\\SQLEXPRESS). Verificá que el servicio esté iniciado.";
                default:
                    return "Error de base de datos (" + sql.Number + "): " + sql.Message;
            }
        }
    }
}
