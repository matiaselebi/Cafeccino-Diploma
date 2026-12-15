using System;
using System.Windows.Forms;
using BE;
using BLL;
using SERVICIOS;

namespace CAFECCINO_INGENIERIA_DE_SOFTWARE
{
    // Reporte inteligente: al elegir el tipo se muestra la vista previa en la grilla con su conclusion,
    // y "Generar reporte" lo guarda en PDF en la carpeta "Reporte inteligente" y lo abre.
    public partial class frmReporteInteligente : Form, IObserver
    {
        private readonly BLLReporte bllReporte_389ME = new BLLReporte();
        private readonly Traductor traductor_389ME = new Traductor();
        private ResultadoReporte reporte_389ME;

        public frmReporteInteligente()
        {
            InitializeComponent();
            AyudaGrilla.Preparar_389ME(dgvReporte_389ME);
            cmbTipo_389ME.DataSource = bllReporte_389ME.Tipos_389ME();
            cmbTipo_389ME.SelectedIndex = -1;
        }

        public void ActualizarIdioma(string idioma_389ME)
        {
            traductor_389ME.TraducirFormulario(this, int.Parse(idioma_389ME));
        }

        private void cmbTipo_SelectedIndexChanged_389ME(object sender_389ME, EventArgs e_389ME)
        {
            if (cmbTipo_389ME.SelectedIndex < 0) return;
            MostrarReporte_389ME();
        }

        private void MostrarReporte_389ME()
        {
            try
            {
                reporte_389ME = bllReporte_389ME.Generar_389ME(cmbTipo_389ME.SelectedItem.ToString());
                dgvReporte_389ME.DataSource = reporte_389ME.Datos_389ME;
                foreach (DataGridViewColumn columna_389ME in dgvReporte_389ME.Columns)
                {
                    columna_389ME.HeaderText = columna_389ME.Name;
                    if (columna_389ME.ValueType == typeof(decimal) || columna_389ME.ValueType == typeof(double))
                        columna_389ME.DefaultCellStyle.Format = "N2";
                }
                txtConclusion_389ME.Text = reporte_389ME.Descripcion_389ME + Environment.NewLine + Environment.NewLine +
                                           "Conclusión: " + reporte_389ME.Conclusion_389ME;
            }
            catch (Exception ex_389ME)
            {
                reporte_389ME = null;
                dgvReporte_389ME.DataSource = null;
                txtConclusion_389ME.Clear();
                MessageBox.Show("No se pudo armar el reporte: " + ex_389ME.Message);
            }
        }

        private void btnGenerar_Click_389ME(object sender_389ME, EventArgs e_389ME)
        {
            if (cmbTipo_389ME.SelectedIndex < 0)
            {
                MessageBox.Show("Seleccione el tipo de reporte.");
                return;
            }

            // Se vuelve a calcular para que el PDF tenga los datos de este momento
            MostrarReporte_389ME();
            if (reporte_389ME == null) return;

            try
            {
                string ruta_389ME = Comprobante.GuardarReportePdf_389ME(reporte_389ME, Singleton.Instancia.Usuario?.NombreUsuario ?? "-");
                bllReporte_389ME.RegistrarGeneracion_389ME(reporte_389ME.Titulo_389ME, ruta_389ME);
                MessageBox.Show("El reporte se guardó en: " + ruta_389ME);
                System.Diagnostics.Process.Start(ruta_389ME);
            }
            catch (Exception ex_389ME)
            {
                MessageBox.Show("No se pudo generar el PDF: " + ex_389ME.Message);
            }
        }

        private void frmReporteInteligente_FormClosing_389ME(object sender_389ME, FormClosingEventArgs e_389ME)
        {
            if (e_389ME.CloseReason == CloseReason.UserClosing)
            {
                e_389ME.Cancel = true;
                Hide();
            }
        }

        private void frmReporteInteligente_VisibleChanged_389ME(object sender_389ME, EventArgs e_389ME)
        {
            if (!this.Visible) return;
            // Al volver a abrir la pantalla se recalcula el reporte elegido con los datos actuales
            if (cmbTipo_389ME.SelectedIndex >= 0)
                MostrarReporte_389ME();
            traductor_389ME.TraducirFormulario(this, GestorIdiomas.Instancia.IdiomaActual);
        }
    }
}
