using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BLL;
using SERVICIOS;

namespace CAFECCINO_INGENIERIA_DE_SOFTWARE
{
    public class Traductor
    {
        private readonly BLLIdioma bllIdioma = new BLLIdioma();

        

        // Grillas que ya tienen enganchada la traduccion de sus columnas
        private static readonly HashSet<DataGridView> grillasEnganchadas_389ME = new HashSet<DataGridView>();

        public void TraducirFormulario(Form formulario, int idIdioma)
        {
            // El titulo del formulario se registra con el nombre del propio formulario
            string titulo_389ME = bllIdioma.ObtenerTexto(idIdioma, formulario.Name, formulario.Name);
            if (!string.IsNullOrEmpty(titulo_389ME))
                formulario.Text = titulo_389ME;

            TraducirControles(formulario.Controls, formulario.Name, idIdioma);

            
            foreach (Control control in formulario.Controls)
            {
                if (control is MenuStrip menuStrip)
                    TraducirMenuItems(menuStrip.Items, formulario.Name, idIdioma);
            }
        }

        private void TraducirControles(Control.ControlCollection controles,
                                       string nombreFormulario,
                                       int idIdioma)
        {
            foreach (Control control in controles)
            {
                string texto = bllIdioma.ObtenerTexto(idIdioma, nombreFormulario, control.Name);
                if (!string.IsNullOrEmpty(texto))
                    control.Text = texto;

                // Las columnas se arman al cargar los datos: se traducen ahora y cada vez que la grilla se vuelve a cargar
                if (control is DataGridView grilla_389ME)
                {
                    TraducirGrilla_389ME(grilla_389ME);
                    if (grillasEnganchadas_389ME.Add(grilla_389ME))
                        grilla_389ME.DataBindingComplete += (s, e) => TraducirGrilla_389ME(grilla_389ME);
                }

                if (control.HasChildren)
                    TraducirControles(control.Controls, nombreFormulario, idIdioma);
            }
        }

        // Los encabezados de todas las grillas comparten las traducciones del formulario "Grillas",
        // con el nombre de la columna (sin _389ME) como clave. Solo se traduce el encabezado, no los datos.
        private void TraducirGrilla_389ME(DataGridView grilla_389ME)
        {
            int idioma_389ME = GestorIdiomas.Instancia.IdiomaActual;
            foreach (DataGridViewColumn columna_389ME in grilla_389ME.Columns)
            {
                string clave_389ME = (string.IsNullOrEmpty(columna_389ME.DataPropertyName)
                    ? columna_389ME.Name : columna_389ME.DataPropertyName).Replace("_389ME", "");
                string texto_389ME = bllIdioma.ObtenerTexto(idioma_389ME, "Grillas", clave_389ME);
                if (!string.IsNullOrEmpty(texto_389ME))
                    columna_389ME.HeaderText = texto_389ME;
            }
        }

        // Mensajes que el formulario arma en el codigo: si no hay traduccion queda el texto en español
        public string Texto_389ME(string formulario_389ME, string clave_389ME, string porDefecto_389ME)
        {
            string texto_389ME = bllIdioma.ObtenerTexto(GestorIdiomas.Instancia.IdiomaActual, formulario_389ME, clave_389ME);
            return string.IsNullOrEmpty(texto_389ME) ? porDefecto_389ME : texto_389ME;
        }

        private void TraducirMenuItems(ToolStripItemCollection items,
                                       string nombreFormulario,
                                       int idIdioma)
        {
            foreach (ToolStripItem item in items)
            {
                string texto = bllIdioma.ObtenerTexto(idIdioma, nombreFormulario, item.Name);
                if (!string.IsNullOrEmpty(texto))
                    item.Text = texto;

                
                if (item is ToolStripMenuItem menuItem && menuItem.DropDownItems.Count > 0)
                    TraducirMenuItems(menuItem.DropDownItems, nombreFormulario, idIdioma);
            }
        }
    }
}
