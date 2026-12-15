using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BE;
using BLL;
using SERVICIOS;

namespace CAFECCINO_INGENIERIA_DE_SOFTWARE
{
    // Bitacora de cambios de productos: muestra las versiones guardadas en Producto_C
    // y permite volver a activar una version anterior.
    public partial class frmAuditoriaCambios : Form, IObserver
    {
        private const string Todos_389ME = "(Todos)";
        private readonly BLLProducto_C bllProductoC_389ME = new BLLProducto_C();
        private readonly Traductor traductor = new Traductor();

        public frmAuditoriaCambios()
        {
            InitializeComponent();
            AyudaGrilla.Preparar_389ME(dgvVersiones_389ME);
            AyudaGrilla.OcultarDVH_389ME(dgvVersiones_389ME);
        }

        public void ActualizarIdioma(string idioma)
        {
            traductor.TraducirFormulario(this, int.Parse(idioma));
        }

        // Carga todas las versiones y arma los filtros con los productos que tienen versiones
        private void CargarTodo_389ME()
        {
            List<Producto_C> versiones_389ME = bllProductoC_389ME.Listar_389ME();

            cmbCodigo_389ME.Items.Clear();
            cmbCodigo_389ME.Items.Add(Todos_389ME);
            foreach (int codigo_389ME in versiones_389ME.Select(version_389ME => version_389ME.CodProducto_389ME).Distinct().OrderBy(codigo_389ME => codigo_389ME))
                cmbCodigo_389ME.Items.Add(codigo_389ME);
            cmbCodigo_389ME.SelectedIndex = 0;

            cmbNombre_389ME.Items.Clear();
            cmbNombre_389ME.Items.Add(Todos_389ME);
            foreach (string nombre_389ME in versiones_389ME.Select(version_389ME => version_389ME.Nombre_389ME).Distinct().OrderBy(nombre_389ME => nombre_389ME))
                cmbNombre_389ME.Items.Add(nombre_389ME);
            cmbNombre_389ME.SelectedIndex = 0;

            // Las fechas arrancan sin elegir (sin tildar = sin filtro de fecha)
            dtpFechaInicio_389ME.Value = DateTime.Today; dtpFechaInicio_389ME.Checked = false;
            dtpFechaFin_389ME.Value = DateTime.Today; dtpFechaFin_389ME.Checked = false;

            Mostrar_389ME(versiones_389ME);
        }

        private void Mostrar_389ME(List<Producto_C> versiones_389ME)
        {
            dgvVersiones_389ME.DataSource = null;
            dgvVersiones_389ME.DataSource = versiones_389ME;

            // La version actual de cada producto se resalta
            foreach (DataGridViewRow fila_389ME in dgvVersiones_389ME.Rows)
                if (fila_389ME.DataBoundItem is Producto_C version_389ME && version_389ME.Act_389ME)
                    fila_389ME.DefaultCellStyle.BackColor = Color.LightGreen;
        }

        // Muestra las versiones segun lo elegido en los filtros (una fecha sin tildar no filtra)
        private void AplicarFiltros_389ME()
        {
            int codigo_389ME = cmbCodigo_389ME.SelectedIndex > 0 ? (int)cmbCodigo_389ME.SelectedItem : 0;
            string nombre_389ME = cmbNombre_389ME.SelectedIndex > 0 ? cmbNombre_389ME.SelectedItem.ToString() : "";
            DateTime? fechaInicio_389ME = dtpFechaInicio_389ME.Checked ? dtpFechaInicio_389ME.Value.Date : (DateTime?)null;
            DateTime? fechaFin_389ME = dtpFechaFin_389ME.Checked ? dtpFechaFin_389ME.Value.Date : (DateTime?)null;

            try
            {
                Mostrar_389ME(bllProductoC_389ME.Filtrar_389ME(codigo_389ME, nombre_389ME, fechaInicio_389ME, fechaFin_389ME));
            }
            catch (Exception ex_389ME)
            {
                MessageBox.Show(ex_389ME.Message);
            }
        }

        private void btnAplicar_Click_389ME(object sender_389ME, EventArgs e_389ME)
        {
            AplicarFiltros_389ME();
        }

        // Deja los filtros sin elegir y vuelve a mostrar todas las versiones
        private void btnLimpiar_Click_389ME(object sender_389ME, EventArgs e_389ME)
        {
            cmbCodigo_389ME.SelectedIndex = 0;
            cmbNombre_389ME.SelectedIndex = 0;
            dtpFechaInicio_389ME.Value = DateTime.Today; dtpFechaInicio_389ME.Checked = false;
            dtpFechaFin_389ME.Value = DateTime.Today; dtpFechaFin_389ME.Checked = false;
            Mostrar_389ME(bllProductoC_389ME.Listar_389ME());
        }

        private void btnActivar_Click_389ME(object sender_389ME, EventArgs e_389ME)
        {
            if (!(AyudaGrilla.Seleccionado_389ME(dgvVersiones_389ME) is Producto_C version_389ME))
            {
                MessageBox.Show("Seleccione una versión para activar.");
                return;
            }

            if (version_389ME.Act_389ME)
            {
                MessageBox.Show("La versión seleccionada ya es la actual.");
                return;
            }

            DialogResult confirmacion_389ME = MessageBox.Show(
                "¿Desea que el producto vuelva a tener los datos de la versión seleccionada?",
                "Confirmar activación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirmacion_389ME != DialogResult.Yes) return;

            try
            {
                bllProductoC_389ME.Activar_389ME(version_389ME);
                MessageBox.Show("Versión activada correctamente.");
                AplicarFiltros_389ME();
            }
            catch (Exception ex_389ME)
            {
                MessageBox.Show("Error al activar: " + ex_389ME.Message);
            }
        }

        private void btnSalir_Click_389ME(object sender_389ME, EventArgs e_389ME)
        {
            Hide();
        }

        private void frmAuditoriaCambios_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                Hide();
            }
        }

        private void frmAuditoriaCambios_VisibleChanged_389ME(object sender_389ME, EventArgs e_389ME)
        {
            if (this.Visible)
            {
                CargarTodo_389ME();
                traductor.TraducirFormulario(this, GestorIdiomas.Instancia.IdiomaActual);
            }
        }
    }
}
