using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using BE;

namespace CAFECCINO_INGENIERIA_DE_SOFTWARE
{
    // Arma el texto de las facturas de venta, de las ordenes de compra y del reporte inteligente y lo guarda en PDF.
    // Para el PDF se usa la impresora "Microsoft Print to PDF" que trae Windows, asi no hace falta instalar nada.
    public static class Comprobante
    {
        private static readonly string carpetaBase_389ME = CarpetaBase_389ME();
        public static readonly string CarpetaVentas_389ME = Path.Combine(carpetaBase_389ME, "Facturas Venta");
        public static readonly string CarpetaCompras_389ME = Path.Combine(carpetaBase_389ME, "Facturas Compra");
        public static readonly string CarpetaReportes_389ME = Path.Combine(carpetaBase_389ME, "Reporte inteligente");

        // En la PC de desarrollo el programa corre desde UI\bin\Debug y los PDF van a la carpeta de la solucion (tres mas arriba).
        // Instalado van a la carpeta donde se instalo el programa (el instalador es por usuario, asi que se puede escribir).
        // Si en esa carpeta no se puede escribir (por ejemplo, instalado en Archivos de programa), van a Documentos\Cafeccino.
        private static string CarpetaBase_389ME()
        {
            string carpetaSolucion_389ME = Path.GetFullPath(Path.Combine(Application.StartupPath, @"..\..\.."));
            if (File.Exists(Path.Combine(carpetaSolucion_389ME, "CAFECCINO.sln")))
                return carpetaSolucion_389ME;

            try
            {
                string prueba_389ME = Path.Combine(Application.StartupPath, "prueba_escritura.tmp");
                File.WriteAllText(prueba_389ME, "");
                File.Delete(prueba_389ME);
                return Application.StartupPath;
            }
            catch (Exception)
            {
                return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Cafeccino");
            }
        }

        public static string TextoFactura_389ME(Factura factura_389ME)
        {
            StringBuilder texto_389ME = new StringBuilder();
            texto_389ME.AppendLine("CAFECCINO");
            texto_389ME.AppendLine("Factura N° " + factura_389ME.CodFactura_389ME);
            texto_389ME.AppendLine(new string('-', 60));
            texto_389ME.AppendLine("Fecha: " + factura_389ME.Fecha_389ME.ToString("dd/MM/yyyy HH:mm"));
            texto_389ME.AppendLine("DNI cliente: " + factura_389ME.DNICliente_389ME);
            texto_389ME.AppendLine("Metodo de pago: " + factura_389ME.MetodoPago_389ME);
            if (factura_389ME.MetodoPago_389ME == "Tarjeta")
            {
                texto_389ME.AppendLine("Banco: " + factura_389ME.Banco_389ME);
                texto_389ME.AppendLine("Tipo de tarjeta: " + factura_389ME.TipoTarjeta_389ME);
                texto_389ME.AppendLine("Marca de tarjeta: " + factura_389ME.MarcaTarjeta_389ME);
                texto_389ME.AppendLine("Recargo por pago con tarjeta: " + (BLL.BLLFactura.RecargoTarjeta_389ME * 100).ToString("N0") + "%");
            }
            texto_389ME.AppendLine();
            texto_389ME.AppendLine(string.Format("{0,-24}{1,8}{2,14}{3,14}", "Producto", "Cant.", "Precio", "Subtotal"));
            foreach (DetalleFactura detalle_389ME in factura_389ME.Detalles_389ME)
                texto_389ME.AppendLine(string.Format("{0,-24}{1,8}{2,14:N2}{3,14:N2}", detalle_389ME.NombreProducto_389ME,
                    detalle_389ME.Cantidad_389ME, detalle_389ME.PrecioUnitario_389ME, detalle_389ME.Subtotal_389ME));
            texto_389ME.AppendLine(new string('-', 60));
            texto_389ME.AppendLine("Monto total: $" + factura_389ME.MontoTotal_389ME.ToString("N2"));
            return texto_389ME.ToString();
        }

        public static string TextoOrdenCompra_389ME(OrdenCompra orden_389ME, List<OrdenCompraDetalle> detalles_389ME)
        {
            StringBuilder texto_389ME = new StringBuilder();
            texto_389ME.AppendLine("CAFECCINO");
            texto_389ME.AppendLine("Orden de compra N° " + orden_389ME.CodOrden_389ME);
            texto_389ME.AppendLine(new string('-', 60));
            texto_389ME.AppendLine("Fecha: " + orden_389ME.FechaCreacion_389ME.ToString("dd/MM/yyyy"));
            texto_389ME.AppendLine("Proveedor: " + orden_389ME.NombreProveedor_389ME + " - CUIT " + orden_389ME.CUIT_389ME);
            texto_389ME.AppendLine("Solicitud de cotizacion N° " + orden_389ME.CodSolicitud_389ME);
            texto_389ME.AppendLine("Estado: " + orden_389ME.Estado_389ME);
            texto_389ME.AppendLine();
            texto_389ME.AppendLine(string.Format("{0,-24}{1,10}{2,13}{3,13}", "Insumo", "Cantidad", "Precio", "Subtotal"));
            foreach (OrdenCompraDetalle detalle_389ME in detalles_389ME)
                texto_389ME.AppendLine(string.Format("{0,-24}{1,10:0.###}{2,13:N2}{3,13:N2}", detalle_389ME.NombreInsumo_389ME,
                    detalle_389ME.Cantidad_389ME, detalle_389ME.PrecioUnitario_389ME, detalle_389ME.Subtotal_389ME));
            texto_389ME.AppendLine(new string('-', 60));
            texto_389ME.AppendLine("Precio total: $" + orden_389ME.PrecioTotal_389ME.ToString("N2"));
            return texto_389ME.ToString();
        }

        // Si la carpeta no existe se crea, y nunca se pisa un PDF anterior: si el nombre ya existe se agrega (2), (3), ...
        private static string RutaLibre_389ME(string carpeta_389ME, string nombre_389ME)
        {
            Directory.CreateDirectory(carpeta_389ME);
            string ruta_389ME = Path.Combine(carpeta_389ME, nombre_389ME + ".pdf");
            for (int copia_389ME = 2; File.Exists(ruta_389ME); copia_389ME++)
                ruta_389ME = Path.Combine(carpeta_389ME, nombre_389ME + " (" + copia_389ME + ").pdf");
            return ruta_389ME;
        }

        // Texto del reporte inteligente: titulo, fecha, explicacion, tabla con columnas alineadas y conclusion
        public static string TextoReporte_389ME(ResultadoReporte reporte_389ME, string usuario_389ME)
        {
            DataTable datos_389ME = reporte_389ME.Datos_389ME;
            List<string[]> filas_389ME = datos_389ME.Rows.Cast<DataRow>()
                .Select(fila_389ME => datos_389ME.Columns.Cast<DataColumn>().Select(columna_389ME => Formatear_389ME(fila_389ME[columna_389ME])).ToArray())
                .ToList();
            // Cada columna mide lo que su titulo o su dato mas largo (los datos tienen un tope para que entre en la hoja)
            int[] anchos_389ME = datos_389ME.Columns.Cast<DataColumn>()
                .Select((columna_389ME, i_389ME) => Math.Max(columna_389ME.ColumnName.Length, Math.Min(26, filas_389ME.Select(fila_389ME => fila_389ME[i_389ME].Length).DefaultIfEmpty(0).Max())))
                .ToArray();
            int anchoTotal_389ME = Math.Max(60, anchos_389ME.Sum() + 2 * anchos_389ME.Length);

            StringBuilder texto_389ME = new StringBuilder();
            texto_389ME.AppendLine("CAFECCINO - Reporte inteligente");
            texto_389ME.AppendLine(reporte_389ME.Titulo_389ME.ToUpper());
            texto_389ME.AppendLine("Generado el " + DateTime.Now.ToString("dd/MM/yyyy HH:mm") + " por " + usuario_389ME);
            texto_389ME.AppendLine(new string('=', anchoTotal_389ME));
            foreach (string linea_389ME in Cortar_389ME(reporte_389ME.Descripcion_389ME, anchoTotal_389ME))
                texto_389ME.AppendLine(linea_389ME);
            texto_389ME.AppendLine();

            if (filas_389ME.Count > 0)
            {
                texto_389ME.AppendLine(Linea_389ME(datos_389ME.Columns.Cast<DataColumn>().Select(columna_389ME => columna_389ME.ColumnName).ToArray(), anchos_389ME));
                texto_389ME.AppendLine(new string('-', anchoTotal_389ME));
                foreach (string[] fila_389ME in filas_389ME)
                    texto_389ME.AppendLine(Linea_389ME(fila_389ME, anchos_389ME));
                texto_389ME.AppendLine(new string('-', anchoTotal_389ME));
                texto_389ME.AppendLine();
            }

            texto_389ME.AppendLine("CONCLUSION");
            foreach (string linea_389ME in Cortar_389ME(reporte_389ME.Conclusion_389ME, anchoTotal_389ME))
                texto_389ME.AppendLine(linea_389ME);
            return texto_389ME.ToString();
        }

        // Una fila de la tabla: cada dato ocupa el ancho de su columna (si es mas largo se recorta)
        private static string Linea_389ME(string[] datos_389ME, int[] anchos_389ME)
        {
            return string.Join("  ", datos_389ME.Select((dato_389ME, i_389ME) =>
                (dato_389ME.Length > anchos_389ME[i_389ME] ? dato_389ME.Substring(0, anchos_389ME[i_389ME]) : dato_389ME).PadRight(anchos_389ME[i_389ME])));
        }

        // Parte un texto largo en renglones de como maximo "ancho" caracteres, sin cortar palabras
        private static List<string> Cortar_389ME(string texto_389ME, int ancho_389ME)
        {
            List<string> lineas_389ME = new List<string>();
            StringBuilder actual_389ME = new StringBuilder();
            foreach (string palabra_389ME in (texto_389ME ?? "").Split(' '))
            {
                if (actual_389ME.Length > 0 && actual_389ME.Length + 1 + palabra_389ME.Length > ancho_389ME)
                {
                    lineas_389ME.Add(actual_389ME.ToString());
                    actual_389ME.Clear();
                }
                if (actual_389ME.Length > 0) actual_389ME.Append(' ');
                actual_389ME.Append(palabra_389ME);
            }
            if (actual_389ME.Length > 0) lineas_389ME.Add(actual_389ME.ToString());
            return lineas_389ME;
        }

        public static string GuardarReportePdf_389ME(ResultadoReporte reporte_389ME, string usuario_389ME)
        {
            string texto_389ME = TextoReporte_389ME(reporte_389ME, usuario_389ME);
            // Si la tabla es ancha la hoja va apaisada y con letra mas chica
            int anchoMaximo_389ME = texto_389ME.Replace("\r", "").Split('\n').Max(linea_389ME => linea_389ME.Length);
            string nombre_389ME = reporte_389ME.Titulo_389ME.Replace(":", " -") + " - " + DateTime.Now.ToString("yyyy-MM-dd HH.mm");
            return GuardarPdf_389ME(CarpetaReportes_389ME, nombre_389ME, texto_389ME, anchoMaximo_389ME > 80, anchoMaximo_389ME > 115 ? 7 : 9);
        }

        // Imprime el texto en un PDF dentro de la carpeta y devuelve la ruta del archivo
        public static string GuardarPdf_389ME(string carpeta_389ME, string nombre_389ME, string texto_389ME,
                                              bool apaisada_389ME = false, float tamanioLetra_389ME = 10)
        {
            string ruta_389ME = RutaLibre_389ME(carpeta_389ME, nombre_389ME);
            string[] lineas_389ME = texto_389ME.Replace("\r", "").Split('\n');
            int siguienteLinea_389ME = 0;

            using (PrintDocument documento_389ME = new PrintDocument())
            using (Font fuente_389ME = new Font("Courier New", tamanioLetra_389ME))
            {
                documento_389ME.PrinterSettings.PrinterName = "Microsoft Print to PDF";
                if (!documento_389ME.PrinterSettings.IsValid)
                    throw new Exception("No está instalada la impresora \"Microsoft Print to PDF\" de Windows.");

                documento_389ME.PrinterSettings.PrintToFile = true;
                documento_389ME.PrinterSettings.PrintFileName = ruta_389ME;
                documento_389ME.DefaultPageSettings.Landscape = apaisada_389ME;
                documento_389ME.PrintController = new StandardPrintController();   // sin la ventana "Imprimiendo..."

                // Se escribe una linea abajo de la otra; si no entran en la hoja se sigue en otra
                documento_389ME.PrintPage += (sender_389ME, e_389ME) =>
                {
                    float y_389ME = e_389ME.MarginBounds.Top;
                    float alto_389ME = fuente_389ME.GetHeight(e_389ME.Graphics);
                    while (siguienteLinea_389ME < lineas_389ME.Length && y_389ME + alto_389ME < e_389ME.MarginBounds.Bottom)
                    {
                        e_389ME.Graphics.DrawString(lineas_389ME[siguienteLinea_389ME], fuente_389ME, Brushes.Black, e_389ME.MarginBounds.Left, y_389ME);
                        y_389ME += alto_389ME;
                        siguienteLinea_389ME++;
                    }
                    e_389ME.HasMorePages = siguienteLinea_389ME < lineas_389ME.Length;
                };

                documento_389ME.Print();
            }

            // La impresora de PDF escribe el archivo un instante despues de Print(): se espera hasta 10 segundos
            for (int espera_389ME = 0; espera_389ME < 50 && !File.Exists(ruta_389ME); espera_389ME++)
                System.Threading.Thread.Sleep(200);

            return ruta_389ME;
        }

        // Fechas sin hora, importes con dos decimales y numeros enteros sin decimales
        public static string Formatear_389ME(object valor_389ME)
        {
            if (valor_389ME == null || valor_389ME == DBNull.Value) return "-";
            if (valor_389ME is DateTime fecha_389ME) return fecha_389ME.ToString("dd/MM/yyyy");
            if (valor_389ME is decimal || valor_389ME is double)
            {
                double numero_389ME = Convert.ToDouble(valor_389ME);
                return numero_389ME == Math.Floor(numero_389ME) ? numero_389ME.ToString("N0") : numero_389ME.ToString("N2");
            }
            return valor_389ME.ToString();
        }
    }
}
