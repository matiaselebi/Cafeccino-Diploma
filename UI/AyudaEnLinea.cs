using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

namespace CAFECCINO_INGENIERIA_DE_SOFTWARE
{
    // Ayuda en linea: PDF de ayuda de cada pantalla. Los PDF van incrustados en el programa (carpeta UI\Ayuda)
    // y se buscan por el nombre del item del menu que abre esa pantalla.
    public static class AyudaEnLinea
    {
        public static readonly Dictionary<string, string> Pdfs_389ME = new Dictionary<string, string>
        {
            { "iniciarSesionToolStripMenuItem", "01 Iniciar sesion" },
            { "cerrarSesionToolStripMenuItem", "02 Cerrar sesion" },
            { "cambiarContraseñaToolStripMenuItem", "03 Cambiar contrasena" },
            { "cambiarIdiomaToolStripMenuItem", "04 Cambiar idioma" },
            { "gestionDeUsuariosToolStripMenuItem", "01 Gestion de usuarios" },
            { "gestionDeClientesToolStripMenuItem", "02 Gestion de clientes" },
            { "gestionDePerfilesToolStripMenuItem", "03 Gestion de perfiles" },
            { "gestionDeIdiomasToolStripMenuItem", "05 Gestion de idiomas" },
            { "bitacoraDeEventosToolStripMenuItem", "06 Bitacora de eventos" },
            { "verificacionIntegridadToolStripMenuItem", "07 Verificacion de integridad" },
            { "reporteInteligenteToolStripMenuItem", "08 Reporte inteligente" },
            { "gestionDeProductosToolStripMenuItem", "09 Gestion de productos" },
            { "bitacoraDeCambiosToolStripMenuItem", "10 Bitacora de cambios" },
            { "nuevaVentaToolStripMenuItem", "05 Nueva venta" },
            { "verFacturasToolStripMenuItem", "06 Ver facturas" },
            { "insumosToolStripMenuItem", "07 Insumos" },
            { "recetasToolStripMenuItem", "08 Recetas" },
            { "proveedoresToolStripMenuItem", "09 Gestion de proveedores" },
            { "solicitudesCotizacionToolStripMenuItem", "10 Solicitud de cotizacion" },
            { "cotizacionesToolStripMenuItem", "11 Cotizaciones" },
            { "ordenesCompraToolStripMenuItem", "12 Ordenes de compra" },
            { "recepcionInsumosToolStripMenuItem", "13 Recepcion de insumos" },
        };

        // Gestion de familias no esta en el menu: se abre desde Gestion de perfiles, por eso su ayuda va debajo de esa
        public const string PdfFamilias_389ME = "04 Gestion de familias";

        // Saca el PDF de los recursos del programa a una carpeta temporal y lo abre con el visor de PDF de Windows
        public static void Abrir_389ME(string nombre_389ME)
        {
            try
            {
                string carpeta_389ME = Path.Combine(Path.GetTempPath(), "Cafeccino Ayuda");
                Directory.CreateDirectory(carpeta_389ME);
                string ruta_389ME = Path.Combine(carpeta_389ME, nombre_389ME + ".pdf");

                using (Stream recurso_389ME = Assembly.GetExecutingAssembly().GetManifestResourceStream("Ayuda." + nombre_389ME + ".pdf"))
                {
                    if (recurso_389ME == null)
                        throw new Exception("No se encontró la ayuda de esta pantalla.");
                    try
                    {
                        using (FileStream archivo_389ME = File.Create(ruta_389ME))
                            recurso_389ME.CopyTo(archivo_389ME);
                    }
                    catch (IOException)
                    {
                        // Si el PDF ya estaba abierto no se puede reemplazar: se vuelve a mostrar el mismo
                    }
                }
                Process.Start(ruta_389ME);
            }
            catch (Exception ex_389ME)
            {
                MessageBox.Show("No se pudo abrir la ayuda: " + ex_389ME.Message);
            }
        }
    }
}
