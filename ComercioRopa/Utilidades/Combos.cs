using System;
using System.Data;
using System.Windows.Forms;

namespace ComercioRopa.Utilidades
{
    /// <summary>Ayudas para ComboBox.</summary>
    public static class Combos
    {
        /// <summary>Combo de filtro con "(Todas)" = 0 al principio.</summary>
        public static void LlenarConTodas(ComboBox combo, DataTable datos, string columnaId)
        {
            DataTable copia = datos.Copy();
            DataRow todas = copia.NewRow();
            todas[columnaId] = 0;
            todas["descripcion"] = "(Todas)";
            if (copia.Columns.Contains("activo"))
                todas["activo"] = true;
            copia.Rows.InsertAt(todas, 0);

            combo.DisplayMember = "descripcion";
            combo.ValueMember = columnaId;
            combo.DataSource = copia;
        }

        /// <summary>Id elegido. null = "(Todas)".</summary>
        public static int? IdElegido(ComboBox combo)
        {
            if (combo.SelectedValue == null)
                return null;

            int id = Convert.ToInt32(combo.SelectedValue);
            return id == 0 ? (int?)null : id;
        }
    }
}
