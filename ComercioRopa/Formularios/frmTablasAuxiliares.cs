using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using ComercioRopa.Datos;
using ComercioRopa.Entidades;
using ComercioRopa.Utilidades;

namespace ComercioRopa.Formularios
{
    /// <summary>Un ABM para las 4 tablas auxiliares (solo ADMIN).</summary>
    public partial class frmTablasAuxiliares : Form
    {
        // Modos: mirar, nuevo, modificar
        private enum Modo { Consulta, Alta, Edicion }
        private Modo modo = Modo.Consulta;

        private readonly TablaAuxiliar tabla;   // qué tabla se edita
        private readonly string columnaId;      // "id_categoria", "id_talle", ...
        private readonly bool esTalles;         // solo Talles usa "orden"
        private bool cargando;                  // true = llenando (ignora eventos)

        public frmTablasAuxiliares(TablaAuxiliar tabla)
        {
            InitializeComponent();

            this.tabla = tabla;
            columnaId = AuxiliarDatos.ColumnaId(tabla);
            esTalles = tabla == TablaAuxiliar.Talles;

            // Título y largo máximo (igual al VARCHAR)
            switch (tabla)
            {
                case TablaAuxiliar.Categorias:
                    Text = "Categorías";
                    txtDescripcion.MaxLength = 50;
                    break;
                case TablaAuxiliar.Talles:
                    Text = "Talles";
                    txtDescripcion.MaxLength = 10;
                    break;
                case TablaAuxiliar.Colores:
                    Text = "Colores";
                    txtDescripcion.MaxLength = 30;
                    break;
                case TablaAuxiliar.MetodosPago:
                    Text = "Métodos de pago";
                    txtDescripcion.MaxLength = 40;
                    break;
            }

            // "Orden" solo en talles (XS=1, S=2...)
            lblOrden.Visible = esTalles;
            nudOrden.Visible = esTalles;
        }

        // ================= Carga =================

        private void frmTablasAuxiliares_Load(object sender, EventArgs e)
        {
            CargarLista(null);
            SetModo(Modo.Consulta);
        }

        // Llena la grilla y selecciona ese registro
        private void CargarLista(int? idSeleccionar)
        {
            cargando = true;
            try
            {
                dgvLista.DataSource = AuxiliarDatos.Listar(tabla, !chkVerInactivos.Checked);
                FormatearGrilla();
                Grilla.Seleccionar(dgvLista, columnaId, idSeleccionar);
            }
            catch (Exception ex)
            {
                Mensajes.MostrarError(ex);
            }
            finally
            {
                cargando = false;
            }

            MostrarFilaActual();
            ActualizarControles();
        }

        // Títulos y anchos (id oculto)
        private void FormatearGrilla()
        {
            Grilla.Ocultar(dgvLista, columnaId);
            Grilla.Columna(dgvLista, "descripcion", "Descripción", 70);
            Grilla.Columna(dgvLista, "orden", "Orden", 15, "N0");
            Grilla.Columna(dgvLista, "activo", "Activo", 15);
        }

        private void chkVerInactivos_CheckedChanged(object sender, EventArgs e)
        {
            CargarLista(Grilla.IdSeleccionado(dgvLista, columnaId));
        }

        // Muestra el registro de la fila. Ojo: CurrentCellChanged, no SelectionChanged
        private void dgvLista_CurrentCellChanged(object sender, EventArgs e)
        {
            if (cargando || modo != Modo.Consulta)
                return;

            MostrarFilaActual();
            ActualizarControles();
        }

        // ================= Campos =================

        // Fila elegida → campos
        private void MostrarFilaActual()
        {
            epValidacion.Clear();

            if (dgvLista.CurrentRow == null)
            {
                LimpiarCampos();
                return;
            }

            txtDescripcion.Text = Grilla.Valor(dgvLista, "descripcion").ToString();
            if (esTalles)
                nudOrden.Value = Convert.ToDecimal(Grilla.Valor(dgvLista, "orden"));
            chkActivo.Checked = Convert.ToBoolean(Grilla.Valor(dgvLista, "activo"));
        }

        private void LimpiarCampos()
        {
            txtDescripcion.Clear();
            nudOrden.Value = 0;
            chkActivo.Checked = true;
        }

        // ================= Modo y botones =================

        private void SetModo(Modo nuevo)
        {
            modo = nuevo;
            ActualizarControles();
        }

        // Habilita controles según modo y fila
        private void ActualizarControles()
        {
            bool editando = modo != Modo.Consulta;
            bool hayFila = dgvLista.CurrentRow != null;
            bool filaActiva = hayFila && Convert.ToBoolean(Grilla.Valor(dgvLista, "activo"));

            grpDatos.Enabled = editando;
            chkActivo.Enabled = modo == Modo.Edicion;   // el alta nace activa
            dgvLista.Enabled = !editando;
            chkVerInactivos.Enabled = !editando;

            btnNuevo.Enabled = !editando;
            btnModificar.Enabled = !editando && hayFila;
            btnEliminar.Enabled = !editando && filaActiva;
            btnGuardar.Enabled = editando;
            btnCancelar.Enabled = editando;
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            SetModo(Modo.Alta);
            txtDescripcion.Focus();
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (dgvLista.CurrentRow == null)
                return;

            MostrarFilaActual();   // parte del registro elegido
            SetModo(Modo.Edicion);
            txtDescripcion.Focus();
            txtDescripcion.SelectAll();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            // 1) Descripción obligatoria
            epValidacion.Clear();
            string descripcion = txtDescripcion.Text.Trim();
            if (descripcion == "")
            {
                epValidacion.SetError(txtDescripcion, "La descripción es obligatoria.");
                Mensajes.Advertencia("La descripción es obligatoria.");
                txtDescripcion.Focus();
                return;
            }

            // 2) Alta o modificación
            short orden = (short)nudOrden.Value;
            try
            {
                int id;
                if (modo == Modo.Alta)
                {
                    id = AuxiliarDatos.Alta(tabla, descripcion, orden);
                }
                else
                {
                    id = Grilla.IdSeleccionado(dgvLista, columnaId).Value;
                    AuxiliarDatos.Modificar(tabla, id, descripcion, orden, chkActivo.Checked);
                }

                // 3) Volver a Consulta y seleccionar el guardado
                SetModo(Modo.Consulta);
                CargarLista(id);
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                // Descripción repetida (UNIQUE)
                epValidacion.SetError(txtDescripcion, "Ya existe.");
                Mensajes.Advertencia("Ya existe un registro con la descripción \"" + descripcion + "\".");
                txtDescripcion.Focus();
            }
            catch (Exception ex)
            {
                Mensajes.MostrarError(ex);
            }
        }

        // Descarta lo escrito
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            SetModo(Modo.Consulta);
            MostrarFilaActual();
        }

        // Baja lógica (sale de los combos)
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            int? id = Grilla.IdSeleccionado(dgvLista, columnaId);
            if (id == null)
                return;

            string descripcion = Grilla.Valor(dgvLista, "descripcion").ToString();
            if (!Mensajes.Confirmar("¿Dar de baja \"" + descripcion + "\"?\n" +
                                    "Lo que ya está cargado con este valor no se modifica; solo deja de aparecer en las listas."))
                return;

            try
            {
                AuxiliarDatos.Baja(tabla, id.Value);
                CargarLista(null);
            }
            catch (Exception ex)
            {
                Mensajes.MostrarError(ex);
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }

        // ================= Teclado y cierre =================

        // Esc = cancelar/cerrar · Ctrl+N = nuevo · Ctrl+G = guardar
        private void frmTablasAuxiliares_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                if (modo != Modo.Consulta)
                    btnCancelar.PerformClick();
                else
                    Close();
                e.Handled = true;
            }
            else if (e.Control && e.KeyCode == Keys.N)
            {
                btnNuevo.PerformClick();
                e.Handled = true;
            }
            else if (e.Control && e.KeyCode == Keys.G)
            {
                btnGuardar.PerformClick();
                e.Handled = true;
            }
        }

        // Edición sin guardar: pregunta antes de cerrar
        private void frmTablasAuxiliares_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (modo != Modo.Consulta && !Mensajes.Confirmar("Hay cambios sin guardar. ¿Cerrar igual?"))
                e.Cancel = true;
        }
    }
}
