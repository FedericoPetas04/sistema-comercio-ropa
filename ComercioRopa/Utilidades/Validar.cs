using System.Net.Mail;

namespace ComercioRopa.Utilidades
{
    /// <summary>Validaciones antes de ir a la base.</summary>
    public static class Validar
    {
        /// <summary>Solo números y no vacío.</summary>
        public static bool SoloDigitos(string texto)
        {
            if (string.IsNullOrEmpty(texto))
                return false;

            foreach (char c in texto)
            {
                if (!char.IsDigit(c))
                    return false;
            }
            return true;
        }

        /// <summary>Opcional. CUIT 11 dígitos, DNI 7 u 8.</summary>
        public static bool CuitDni(string texto)
        {
            texto = (texto ?? "").Trim();
            if (texto == "")
                return true;   // vacío está permitido

            return SoloDigitos(texto) && (texto.Length == 11 || texto.Length == 7 || texto.Length == 8);
        }

        /// <summary>Opcional. Formato de email válido.</summary>
        public static bool Email(string texto)
        {
            texto = (texto ?? "").Trim();
            if (texto == "")
                return true;   // vacío está permitido

            try
            {
                MailAddress direccion = new MailAddress(texto);
                return direccion.Address == texto          // no "Nombre <mail@x.com>"
                    && direccion.Host.Contains(".");       // no "ventas@gmailcom"
            }
            catch
            {
                return false;
            }
        }
    }
}
