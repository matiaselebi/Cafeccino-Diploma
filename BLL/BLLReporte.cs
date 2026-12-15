using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using BE;
using DAL;

namespace BLL
{
    // Reporte inteligente: arma cada reporte, calcula las predicciones a partir de las ventas
    // y escribe una conclusion con lo mas importante de los datos.
    public class BLLReporte
    {
        private readonly DALReporte dalReporte_389ME = new DALReporte();
        private readonly BLLBitacoraEventos bllBitacora_389ME = new BLLBitacoraEventos();

        // Dias que se usan para calcular el ritmo de venta y de consumo
        public const int DiasHistorial_389ME = 30;

        public const string VentasPorMes_389ME = "Ventas por mes";
        public const string InsumosCriticos_389ME = "Insumos con stock crítico";
        public const string ClientesInactivos_389ME = "Clientes inactivos en 6 meses";
        public const string ProductosPorVentas_389ME = "Productos ordenados por ventas";
        public const string MejoresClientes_389ME = "Clientes que más compraron";
        public const string PrecioPromedioOrden_389ME = "Precio promedio de insumos por orden de compra";
        public const string ProveedoresSolicitudes_389ME = "Proveedores con más solicitudes de cotización";
        public const string ProveedoresOrdenes_389ME = "Proveedores con más órdenes de compra";
        public const string OrdenesSinEntregar_389ME = "Órdenes de compra sin entregar";
        public const string MetodosPago_389ME = "Métodos de pago más utilizados";
        public const string PrediccionStockProductos_389ME = "Predicción: productos que pueden quedarse sin stock";
        public const string PrediccionStockInsumos_389ME = "Predicción: insumos que pueden llegar al stock crítico";
        public const string PrediccionRentables_389ME = "Predicción: productos más rentables";
        public const string PrediccionTemporadas_389ME = "Predicción: temporadas de alta demanda";

        public List<string> Tipos_389ME()
        {
            return new List<string>
            {
                VentasPorMes_389ME, ProductosPorVentas_389ME, MetodosPago_389ME, MejoresClientes_389ME, ClientesInactivos_389ME,
                InsumosCriticos_389ME, PrecioPromedioOrden_389ME, ProveedoresSolicitudes_389ME, ProveedoresOrdenes_389ME,
                OrdenesSinEntregar_389ME, PrediccionStockProductos_389ME, PrediccionStockInsumos_389ME,
                PrediccionRentables_389ME, PrediccionTemporadas_389ME
            };
        }

        public ResultadoReporte Generar_389ME(string tipo_389ME)
        {
            switch (tipo_389ME)
            {
                case VentasPorMes_389ME:
                    return Armar_389ME(tipo_389ME, "Cantidad de ventas, unidades vendidas y monto facturado de cada mes.",
                        dalReporte_389ME.VentasPorMes_389ME(),
                        datos_389ME => $"El mes con mayor facturación fue {Mayor_389ME(datos_389ME, "Monto total")["Mes"]} con ${Num_389ME(Mayor_389ME(datos_389ME, "Monto total")["Monto total"]):N2}.");

                case ProductosPorVentas_389ME:
                    return Armar_389ME(tipo_389ME, "Productos activos ordenados por unidades vendidas en toda la historia.",
                        dalReporte_389ME.ProductosPorVentas_389ME(),
                        datos_389ME => $"El producto más vendido es {datos_389ME.Rows[0]["Producto"]} con {datos_389ME.Rows[0]["Unidades vendidas"]} unidades.");

                case MetodosPago_389ME:
                    return Armar_389ME(tipo_389ME, "Cantidad de ventas y monto cobrado con cada método de pago.",
                        dalReporte_389ME.MetodosDePago_389ME(),
                        datos_389ME => $"El método más usado es {datos_389ME.Rows[0]["Método de pago"]} ({datos_389ME.Rows[0]["% de las ventas"]}% de las ventas).");

                case MejoresClientes_389ME:
                    return Armar_389ME(tipo_389ME, "Los 10 clientes con mayor monto comprado.",
                        dalReporte_389ME.ClientesQueMasCompraron_389ME(),
                        datos_389ME => $"El mejor cliente es {datos_389ME.Rows[0]["Cliente"]} con {datos_389ME.Rows[0]["Compras"]} compra(s) por ${Num_389ME(datos_389ME.Rows[0]["Monto total"]):N2}. Conviene ofrecerle un beneficio para mantenerlo.");

                case ClientesInactivos_389ME:
                    return Armar_389ME(tipo_389ME, "Clientes que no compran hace más de 6 meses o que nunca compraron.",
                        dalReporte_389ME.ClientesInactivos_389ME(),
                        datos_389ME => $"Hay {datos_389ME.Rows.Count} cliente(s) inactivo(s). Se les puede enviar una promoción por mail para que vuelvan.");

                case InsumosCriticos_389ME:
                    return Armar_389ME(tipo_389ME, "Insumos cuyo stock ya está en el mínimo o por debajo.",
                        dalReporte_389ME.InsumosStockCritico_389ME(),
                        datos_389ME => $"Hay {datos_389ME.Rows.Count} insumo(s) para reponer. El más urgente es {datos_389ME.Rows[0]["Insumo"]}. Genere una solicitud de cotización en Compras.");

                case PrecioPromedioOrden_389ME:
                    return Armar_389ME(tipo_389ME, "Precio unitario promedio de los insumos de cada orden de compra.",
                        dalReporte_389ME.PrecioPromedioPorOrden_389ME(),
                        datos_389ME => $"El precio promedio de todas las órdenes es ${datos_389ME.AsEnumerable().Average(fila_389ME => Num_389ME(fila_389ME["Precio promedio"])):N2}.");

                case ProveedoresSolicitudes_389ME:
                    return Armar_389ME(tipo_389ME, "Solicitudes de cotización que recibió cada proveedor y cuántas respondió.",
                        dalReporte_389ME.ProveedoresPorSolicitudes_389ME(),
                        datos_389ME => $"{datos_389ME.Rows[0]["Proveedor"]} es el proveedor más consultado ({datos_389ME.Rows[0]["Solicitudes recibidas"]} solicitud(es)).");

                case ProveedoresOrdenes_389ME:
                    return Armar_389ME(tipo_389ME, "Órdenes de compra y monto comprado a cada proveedor.",
                        dalReporte_389ME.ProveedoresPorOrdenes_389ME(),
                        datos_389ME => $"{datos_389ME.Rows[0]["Proveedor"]} es el proveedor con más órdenes ({datos_389ME.Rows[0]["Órdenes de compra"]}).");

                case OrdenesSinEntregar_389ME:
                    return Armar_389ME(tipo_389ME, "Órdenes pendientes o recibidas en forma parcial, de la más antigua a la más nueva.",
                        dalReporte_389ME.OrdenesSinEntregar_389ME(),
                        datos_389ME => $"Hay {datos_389ME.Rows.Count} orden(es) sin entregar. La más atrasada es la N° {datos_389ME.Rows[0]["Orden"]} de {datos_389ME.Rows[0]["Proveedor"]} ({datos_389ME.Rows[0]["Días de espera"]} días). Conviene reclamarla.");

                case PrediccionStockProductos_389ME:
                    return PredecirStockProductos_389ME();
                case PrediccionStockInsumos_389ME:
                    return PredecirStockInsumos_389ME();
                case PrediccionRentables_389ME:
                    return PredecirRentables_389ME();
                case PrediccionTemporadas_389ME:
                    return PredecirTemporadas_389ME();
                default:
                    throw new Exception("Seleccione un tipo de reporte.");
            }
        }

        public void RegistrarGeneracion_389ME(string tipo_389ME, string ruta_389ME)
        {
            bllBitacora_389ME.RegistrarEvento_389ME("Generación de reporte inteligente", $"{tipo_389ME} - {ruta_389ME}", "Reportes", "Baja");
        }

        // ---------- predicciones ----------

        // Dias que alcanza el stock = stock / venta diaria promedio de los ultimos 30 dias
        private ResultadoReporte PredecirStockProductos_389ME()
        {
            DataTable datos_389ME = Tabla_389ME(("Producto", typeof(string)), ("Stock", typeof(int)), ("Venta diaria promedio", typeof(double)),
                                                ("Días que alcanza el stock", typeof(string)), ("Probabilidad de quedarse sin stock", typeof(string)));
            foreach (DataRow fila_389ME in dalReporte_389ME.DatosProductos_389ME().Rows)
            {
                double ventaDiaria_389ME = Num_389ME(fila_389ME["Ultimos30"]) / DiasHistorial_389ME;
                int stock_389ME = Convert.ToInt32(fila_389ME["Stock"]);
                double dias_389ME = ventaDiaria_389ME > 0 ? stock_389ME / ventaDiaria_389ME : double.MaxValue;
                datos_389ME.Rows.Add(fila_389ME["Nombre"], stock_389ME, Math.Round(ventaDiaria_389ME, 2),
                    stock_389ME == 0 ? "Sin stock" : (ventaDiaria_389ME > 0 ? Math.Floor(dias_389ME).ToString() : "Sin ventas recientes"),
                    stock_389ME == 0 ? "Sin stock" : Probabilidad_389ME(dias_389ME));
            }
            Ordenar_389ME(datos_389ME, "Probabilidad de quedarse sin stock");

            return Armar_389ME(PrediccionStockProductos_389ME,
                $"Se calcula cuántos días alcanza el stock de cada producto según lo que se vendió en los últimos {DiasHistorial_389ME} días. " +
                "Probabilidad alta: menos de 7 días; media: de 7 a 15 días; baja: más de 15 días.",
                datos_389ME, ConclusionRiesgo_389ME("Producto", "producto(s)", "Reponga o produzca más antes de que se agoten."));
        }

        // Dias hasta llegar al minimo = (stock - stock minimo) / consumo diario promedio por las ventas
        private ResultadoReporte PredecirStockInsumos_389ME()
        {
            DataTable datos_389ME = Tabla_389ME(("Insumo", typeof(string)), ("Stock", typeof(double)), ("Stock mínimo", typeof(double)),
                                                ("Consumo diario promedio", typeof(double)), ("Días hasta el stock mínimo", typeof(string)),
                                                ("Probabilidad de stock crítico", typeof(string)));
            foreach (DataRow fila_389ME in dalReporte_389ME.DatosInsumos_389ME().Rows)
            {
                double stock_389ME = Num_389ME(fila_389ME["Stock"]);
                double minimo_389ME = Num_389ME(fila_389ME["StockMinimo"]);
                double consumoDiario_389ME = Num_389ME(fila_389ME["Consumo30"]) / DiasHistorial_389ME;
                bool yaCritico_389ME = stock_389ME <= minimo_389ME;
                double dias_389ME = yaCritico_389ME ? 0 : (consumoDiario_389ME > 0 ? (stock_389ME - minimo_389ME) / consumoDiario_389ME : double.MaxValue);
                datos_389ME.Rows.Add(fila_389ME["Nombre"] + " (" + fila_389ME["Unidad"] + ")", stock_389ME, minimo_389ME, Math.Round(consumoDiario_389ME, 3),
                    yaCritico_389ME ? "Ya está en el mínimo" : (consumoDiario_389ME > 0 ? Math.Floor(dias_389ME).ToString() : "Sin consumo reciente"),
                    yaCritico_389ME ? "Ya está en stock crítico" : Probabilidad_389ME(dias_389ME));
            }
            Ordenar_389ME(datos_389ME, "Probabilidad de stock crítico");

            return Armar_389ME(PrediccionStockInsumos_389ME,
                $"Con el consumo de insumos de las ventas de los últimos {DiasHistorial_389ME} días se calcula en cuántos días cada insumo llega a su stock mínimo. " +
                "Probabilidad alta: menos de 7 días; media: de 7 a 15 días; baja: más de 15 días.",
                datos_389ME, ConclusionRiesgo_389ME("Insumo", "insumo(s)", "Inclúyalos en la próxima solicitud de cotización."));
        }

        // Ganancia esperada del proximo mes = margen por unidad x unidades proyectadas.
        // Las unidades proyectadas siguen la tendencia: ventas de los ultimos 30 dias comparadas con los 30 anteriores.
        private ResultadoReporte PredecirRentables_389ME()
        {
            DataTable datos_389ME = Tabla_389ME(("Producto", typeof(string)), ("Precio", typeof(double)), ("Costo de la receta", typeof(double)),
                                                ("Margen por unidad", typeof(double)), ("Tendencia", typeof(string)),
                                                ("Unidades proyectadas (30 días)", typeof(int)), ("Ganancia proyectada", typeof(double)));
            foreach (DataRow fila_389ME in dalReporte_389ME.DatosProductos_389ME().Rows)
            {
                double precio_389ME = Num_389ME(fila_389ME["Precio"]);
                double costo_389ME = Num_389ME(fila_389ME["CostoReceta"]);
                double ultimos_389ME = Num_389ME(fila_389ME["Ultimos30"]);
                double anteriores_389ME = Num_389ME(fila_389ME["Anteriores30"]);

                // Si las ventas crecen se proyecta que sigan creciendo; el factor se limita entre la mitad y el doble
                double factor_389ME = anteriores_389ME > 0 ? Math.Max(0.5, Math.Min(2, ultimos_389ME / anteriores_389ME)) : 1;
                string tendencia_389ME = anteriores_389ME == 0 ? (ultimos_389ME > 0 ? "Nuevo" : "Sin ventas")
                    : factor_389ME > 1.1 ? "En alza" : factor_389ME < 0.9 ? "En baja" : "Estable";
                int proyectadas_389ME = (int)Math.Round(ultimos_389ME * factor_389ME);
                double margen_389ME = precio_389ME - costo_389ME;

                datos_389ME.Rows.Add(fila_389ME["Nombre"], precio_389ME, Math.Round(costo_389ME, 2), Math.Round(margen_389ME, 2),
                    tendencia_389ME, proyectadas_389ME, Math.Round(margen_389ME * proyectadas_389ME, 2));
            }
            datos_389ME = Ordenada_389ME(datos_389ME, "Ganancia proyectada DESC, Margen por unidad DESC");

            return Armar_389ME(PrediccionRentables_389ME,
                "Margen = precio de venta menos el costo de la receta (insumos a su precio actual). Las unidades del próximo mes se proyectan " +
                $"con las ventas de los últimos {DiasHistorial_389ME} días y su tendencia frente a los {DiasHistorial_389ME} días anteriores.",
                datos_389ME, tabla_389ME =>
                {
                    DataRow primero_389ME = tabla_389ME.Rows[0];
                    DataRow mayorMargen_389ME = Mayor_389ME(tabla_389ME, "Margen por unidad");
                    return $"El producto que probablemente será más rentable es {primero_389ME["Producto"]} (ganancia proyectada ${Num_389ME(primero_389ME["Ganancia proyectada"]):N2}). " +
                           $"El de mayor margen por unidad es {mayorMargen_389ME["Producto"]} (${Num_389ME(mayorMargen_389ME["Margen por unidad"]):N2}): conviene promocionarlo.";
                });
        }

        // Indice de cada mes = unidades promedio de ese mes / promedio de los meses con ventas.
        // Mas de 1,2 = demanda alta; menos de 0,8 = demanda baja.
        private ResultadoReporte PredecirTemporadas_389ME()
        {
            Dictionary<int, double> promedioPorMes_389ME = dalReporte_389ME.VentasPorMesDelAnio_389ME().AsEnumerable()
                .ToDictionary(fila_389ME => Convert.ToInt32(fila_389ME["Mes"]),
                              fila_389ME => Num_389ME(fila_389ME["Unidades"]) / Convert.ToInt32(fila_389ME["Anios"]));
            double promedioGeneral_389ME = promedioPorMes_389ME.Count > 0 ? promedioPorMes_389ME.Values.Average() : 0;

            DataTable datos_389ME = Tabla_389ME(("Mes", typeof(string)), ("Unidades promedio", typeof(double)),
                                                ("Índice de demanda", typeof(double)), ("Demanda esperada", typeof(string)));
            CultureInfo cultura_389ME = new CultureInfo("es-AR");
            for (int mes_389ME = 1; mes_389ME <= 12; mes_389ME++)
            {
                string nombre_389ME = cultura_389ME.TextInfo.ToTitleCase(cultura_389ME.DateTimeFormat.GetMonthName(mes_389ME));
                if (!promedioPorMes_389ME.TryGetValue(mes_389ME, out double unidades_389ME))
                {
                    datos_389ME.Rows.Add(nombre_389ME, 0, 0, "Sin datos");
                    continue;
                }
                double indice_389ME = promedioGeneral_389ME > 0 ? unidades_389ME / promedioGeneral_389ME : 0;
                datos_389ME.Rows.Add(nombre_389ME, Math.Round(unidades_389ME, 1), Math.Round(indice_389ME, 2),
                    indice_389ME >= 1.2 ? "Alta" : indice_389ME <= 0.8 ? "Baja" : "Normal");
            }

            return Armar_389ME(PrediccionTemporadas_389ME,
                "Para cada mes del año se compara el promedio de unidades vendidas con el promedio de todos los meses con ventas. " +
                "Índice 1,2 o más: demanda alta; 0,8 o menos: demanda baja. Cuantos más meses con ventas haya, más confiable es la predicción.",
                datos_389ME, tabla_389ME =>
                {
                    List<string> altos_389ME = tabla_389ME.AsEnumerable().Where(fila_389ME => fila_389ME["Demanda esperada"].ToString() == "Alta")
                        .Select(fila_389ME => fila_389ME["Mes"].ToString()).ToList();
                    if (promedioPorMes_389ME.Count < 3)
                        return "Todavía hay ventas en menos de 3 meses: la predicción va a mejorar a medida que se registren más ventas.";
                    return altos_389ME.Count == 0
                        ? "No se detectan meses con demanda alta: las ventas son parejas durante el año."
                        : "Se espera alta demanda en: " + string.Join(", ", altos_389ME) + ". Conviene aumentar el stock de insumos antes de esos meses.";
                });
        }

        // ---------- ayudas ----------

        private ResultadoReporte Armar_389ME(string titulo_389ME, string descripcion_389ME, DataTable datos_389ME, Func<DataTable, string> conclusion_389ME)
        {
            return new ResultadoReporte
            {
                Titulo_389ME = titulo_389ME,
                Descripcion_389ME = descripcion_389ME,
                Datos_389ME = datos_389ME,
                Conclusion_389ME = datos_389ME.Rows.Count == 0 ? "No hay datos para este reporte." : conclusion_389ME(datos_389ME)
            };
        }

        private static DataTable Tabla_389ME(params (string Nombre, Type Tipo)[] columnas_389ME)
        {
            DataTable tabla_389ME = new DataTable();
            foreach (var columna_389ME in columnas_389ME)
                tabla_389ME.Columns.Add(columna_389ME.Nombre, columna_389ME.Tipo);
            return tabla_389ME;
        }

        private static DataTable Ordenada_389ME(DataTable tabla_389ME, string orden_389ME)
        {
            tabla_389ME.DefaultView.Sort = orden_389ME;
            return tabla_389ME.DefaultView.ToTable();
        }

        // Ordena de mayor a menor riesgo; adentro de cada nivel, por la columna de dias (la cuarta o quinta)
        private static void Ordenar_389ME(DataTable tabla_389ME, string columnaRiesgo_389ME)
        {
            string[] niveles_389ME = { "Sin stock", "Ya está en stock crítico", "Alta", "Media", "Baja", "Sin ventas recientes", "Sin consumo reciente" };
            string columnaDias_389ME = tabla_389ME.Columns[tabla_389ME.Columns.IndexOf(columnaRiesgo_389ME) - 1].ColumnName;
            List<DataRow> filas_389ME = tabla_389ME.AsEnumerable()
                .OrderBy(fila_389ME => Array.IndexOf(niveles_389ME, fila_389ME[columnaRiesgo_389ME].ToString()))
                .ThenBy(fila_389ME => int.TryParse(fila_389ME[columnaDias_389ME].ToString(), out int dias_389ME) ? dias_389ME : int.MaxValue)
                .ToList();
            DataTable copia_389ME = tabla_389ME.Clone();
            foreach (DataRow fila_389ME in filas_389ME)
                copia_389ME.ImportRow(fila_389ME);
            tabla_389ME.Clear();
            foreach (DataRow fila_389ME in copia_389ME.Rows)
                tabla_389ME.ImportRow(fila_389ME);
        }

        private static string Probabilidad_389ME(double dias_389ME)
        {
            if (dias_389ME == double.MaxValue) return "Baja";
            return dias_389ME < 7 ? "Alta" : dias_389ME <= 15 ? "Media" : "Baja";
        }

        private static Func<DataTable, string> ConclusionRiesgo_389ME(string columnaNombre_389ME, string descripcion_389ME, string recomendacion_389ME)
        {
            return tabla_389ME =>
            {
                string columnaRiesgo_389ME = tabla_389ME.Columns[tabla_389ME.Columns.Count - 1].ColumnName;
                List<string> enRiesgo_389ME = tabla_389ME.AsEnumerable()
                    .Where(fila_389ME => new[] { "Sin stock", "Ya está en stock crítico", "Alta" }.Contains(fila_389ME[columnaRiesgo_389ME].ToString()))
                    .Select(fila_389ME => fila_389ME[columnaNombre_389ME].ToString()).ToList();
                return enRiesgo_389ME.Count == 0
                    ? $"Ningún {descripcion_389ME.Replace("(s)", "")} tiene probabilidad alta de quedarse corto en los próximos 7 días."
                    : $"{enRiesgo_389ME.Count} {descripcion_389ME} con riesgo alto: {string.Join(", ", enRiesgo_389ME)}. {recomendacion_389ME}";
            };
        }

        private static DataRow Mayor_389ME(DataTable tabla_389ME, string columna_389ME)
        {
            return tabla_389ME.AsEnumerable().OrderByDescending(fila_389ME => Num_389ME(fila_389ME[columna_389ME])).First();
        }

        private static double Num_389ME(object valor_389ME)
        {
            return valor_389ME == null || valor_389ME == DBNull.Value ? 0 : Convert.ToDouble(valor_389ME);
        }
    }
}
