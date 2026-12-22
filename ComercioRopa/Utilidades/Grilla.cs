using System;
using System.Windows.Forms;

namespace ComercioRopa.Utilidades
{
    /// <summary>Ayudas para DataGridView.</summary>
    public static class Grilla
    {
        /// <summary>Título, ancho y formato ("N2" plata) de una columna.</summary>
        public static void Columna(DataGridView dgv, string nombre, string titulo, float peso, string formato = null)
        {
            DataGridViewColumn columna = dgv.Columns[nombre];
            if (columna == null)
                return;   // no vino en la consulta

            columna.HeaderText = titulo;
            columna.FillWeight = peso;

            if (formato != null)
            {
                columna.DefaultCellStyle.Format = formato;
                columna.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }

        /// <summary>Oculta columnas (ids, etc.).</summary>
        public static void Ocultar(DataGridView dgv, params string[] nombres)
        {
            foreach (string nombre in nombres)
            {
                if (dgv.Columns.Contains(nombre))
                    dgv.Columns[nombre].Visible = false;
            }
        }

        /// <summary>Valor en la fila elegida (o null).</summary>
        public static object Valor(DataGridView dgv, string columna)
        {
            if (dgv.CurrentRow == null)
                return null;

            object valor = dgv.CurrentRow.Cells[columna].Value;
            return valor == DBNull.Value ? null : valor;
        }

        /// <summary>Id de la fila elegida (o null).</summary>
        public static int? IdSeleccionado(DataGridView dgv, string columnaId)
        {
            object valor = Valor(dgv, columnaId);
            return valor == null ? (int?)null : Convert.ToInt32(valor);
        }

        /// <summary>Elige la fila con ese id (si no está, la primera).</summary>
        public static void Seleccionar(DataGridView dgv, string columnaId, int? id)
        {
            // Tiene que ser una celda visible
            DataGridViewColumn primeraVisible = dgv.Columns.GetFirstColumn(DataGridViewElementStates.Visible);
            if (primeraVisible == null || dgv.Rows.Count == 0)
                return;

            DataGridViewRow elegida = dgv.Rows[0];
            if (id.HasValue)
            {
                foreach (DataGridViewRow fila in dgv.Rows)
                {
                    if (Convert.ToInt32(fila.Cells[columnaId].Value) == id.Value)
                    {
                        elegida = fila;
                        break;
                    }
                }
            }

            dgv.CurrentCell = elegida.Cells[primeraVisible.Index];   // también hace scroll
        }
    }
}
