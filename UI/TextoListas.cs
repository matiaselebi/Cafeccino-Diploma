using System.Windows.Forms;
using BE;

namespace CAFECCINO_INGENIERIA_DE_SOFTWARE
{
    // Texto con el que se muestran las entidades en combos y listas.
    // Lo arma la UI: las entidades (BE) solo tienen propiedades.
    public static class TextoListas
    {
        public static void Preparar_389ME(params ListControl[] listas_389ME)
        {
            foreach (ListControl lista_389ME in listas_389ME)
            {
                lista_389ME.FormattingEnabled = true;
                lista_389ME.Format += (sender_389ME, e_389ME) => e_389ME.Value = Texto_389ME(e_389ME.ListItem) ?? e_389ME.Value;
            }
        }

        public static string Texto_389ME(object item_389ME)
        {
            switch (item_389ME)
            {
                case Insumo insumo_389ME: return insumo_389ME.Nombre_389ME + " (" + insumo_389ME.UnidadMedida_389ME + ")";
                case Producto producto_389ME: return producto_389ME.Nombre_389ME;
                case Proveedor proveedor_389ME: return proveedor_389ME.Nombre_389ME + " - CUIT " + proveedor_389ME.CUIT_389ME;
                case OrdenCompra orden_389ME: return "Orden N° " + orden_389ME.CodOrden_389ME + " - " + orden_389ME.NombreProveedor_389ME;
                case SolicitudCotizacion solicitud_389ME: return "Solicitud N° " + solicitud_389ME.CodSolicitud_389ME + " - " + solicitud_389ME.FechaEmision_389ME.ToString("dd/MM/yyyy");
                default: return null;
            }
        }
    }
}
