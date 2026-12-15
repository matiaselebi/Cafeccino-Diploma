using System.Data;
using System.Data.SqlClient;

namespace DAL
{
    // Consultas de los reportes inteligentes. Solo leen datos: los calculos de las predicciones se hacen en BLLReporte.
    public class DALReporte
    {
        private string cadenaConexion_389ME = Conexion.cadena;

        private DataTable Consultar_389ME(string query_389ME)
        {
            DataTable tabla_389ME = new DataTable();
            using (SqlConnection connection_389ME = new SqlConnection(cadenaConexion_389ME))
            using (SqlDataAdapter adaptador_389ME = new SqlDataAdapter(query_389ME, connection_389ME))
                adaptador_389ME.Fill(tabla_389ME);
            return tabla_389ME;
        }

        public DataTable VentasPorMes_389ME()
        {
            return Consultar_389ME(@"
                SELECT CONVERT(char(7), f.Fecha_389ME, 126) AS [Mes], COUNT(*) AS [Ventas],
                       SUM(u.Unidades) AS [Unidades vendidas], SUM(f.MontoTotal_389ME) AS [Monto total]
                FROM Factura f
                CROSS APPLY (SELECT SUM(d.Cantidad_389ME) AS Unidades FROM FacturaDetalle d WHERE d.CodFactura_389ME = f.CodFactura_389ME) u
                GROUP BY CONVERT(char(7), f.Fecha_389ME, 126)
                ORDER BY [Mes] DESC");
        }

        public DataTable InsumosStockCritico_389ME()
        {
            return Consultar_389ME(@"
                SELECT Nombre_389ME AS [Insumo], UnidadMedida_389ME AS [Unidad], Stock_389ME AS [Stock],
                       StockMinimo_389ME AS [Stock mínimo], StockMaximo_389ME AS [Stock máximo],
                       StockMaximo_389ME - Stock_389ME AS [Cantidad a reponer]
                FROM Insumo
                WHERE Stock_389ME <= StockMinimo_389ME
                ORDER BY Stock_389ME / NULLIF(StockMinimo_389ME, 0)");
        }

        public DataTable ClientesInactivos_389ME()
        {
            return Consultar_389ME(@"
                SELECT c.DNI_389ME AS [DNI], c.Nombre_389ME + ' ' + c.Apellido_389ME AS [Cliente], c.Mail_389ME AS [Mail],
                       MAX(f.Fecha_389ME) AS [Última compra], DATEDIFF(day, MAX(f.Fecha_389ME), GETDATE()) AS [Días sin comprar]
                FROM Cliente c
                LEFT JOIN Factura f ON f.DNICliente_389ME = c.DNI_389ME
                GROUP BY c.DNI_389ME, c.Nombre_389ME, c.Apellido_389ME, c.Mail_389ME
                HAVING MAX(f.Fecha_389ME) IS NULL OR MAX(f.Fecha_389ME) < DATEADD(month, -6, GETDATE())
                ORDER BY [Última compra]");
        }

        public DataTable ProductosPorVentas_389ME()
        {
            return Consultar_389ME(@"
                SELECT p.Nombre_389ME AS [Producto], ISNULL(SUM(d.Cantidad_389ME), 0) AS [Unidades vendidas],
                       ISNULL(SUM(d.Cantidad_389ME * d.PrecioUnitario_389ME), 0) AS [Monto vendido]
                FROM Producto p
                LEFT JOIN FacturaDetalle d ON d.CodProducto_389ME = p.CodProducto_389ME
                WHERE p.Activo_389ME = 1
                GROUP BY p.Nombre_389ME
                ORDER BY [Unidades vendidas] DESC, [Monto vendido] DESC");
        }

        public DataTable ClientesQueMasCompraron_389ME()
        {
            return Consultar_389ME(@"
                SELECT TOP 10 c.DNI_389ME AS [DNI], c.Nombre_389ME + ' ' + c.Apellido_389ME AS [Cliente],
                       COUNT(*) AS [Compras], SUM(f.MontoTotal_389ME) AS [Monto total], MAX(f.Fecha_389ME) AS [Última compra]
                FROM Cliente c
                INNER JOIN Factura f ON f.DNICliente_389ME = c.DNI_389ME
                GROUP BY c.DNI_389ME, c.Nombre_389ME, c.Apellido_389ME
                ORDER BY [Monto total] DESC");
        }

        public DataTable PrecioPromedioPorOrden_389ME()
        {
            return Consultar_389ME(@"
                SELECT o.CodOrden_389ME AS [Orden], p.Nombre_389ME AS [Proveedor], o.FechaCreacion_389ME AS [Fecha],
                       COUNT(*) AS [Insumos], AVG(d.PrecioUnitario_389ME) AS [Precio promedio], o.PrecioTotal_389ME AS [Precio total]
                FROM OrdenCompra o
                INNER JOIN Proveedor p ON p.CUIT_389ME = o.CUIT_389ME
                INNER JOIN OrdenCompraDetalle d ON d.CodOrden_389ME = o.CodOrden_389ME
                GROUP BY o.CodOrden_389ME, p.Nombre_389ME, o.FechaCreacion_389ME, o.PrecioTotal_389ME
                ORDER BY o.CodOrden_389ME DESC");
        }

        public DataTable ProveedoresPorSolicitudes_389ME()
        {
            return Consultar_389ME(@"
                SELECT p.Nombre_389ME AS [Proveedor], p.CUIT_389ME AS [CUIT],
                       COUNT(sp.CodSolicitud_389ME) AS [Solicitudes recibidas],
                       (SELECT COUNT(DISTINCT c.CodSolicitud_389ME) FROM Cotizacion c WHERE c.CUIT_389ME = p.CUIT_389ME) AS [Solicitudes cotizadas]
                FROM Proveedor p
                LEFT JOIN SolicitudProveedor sp ON sp.CUIT_389ME = p.CUIT_389ME
                GROUP BY p.Nombre_389ME, p.CUIT_389ME
                ORDER BY [Solicitudes recibidas] DESC, [Solicitudes cotizadas] DESC");
        }

        public DataTable ProveedoresPorOrdenes_389ME()
        {
            return Consultar_389ME(@"
                SELECT p.Nombre_389ME AS [Proveedor], p.CUIT_389ME AS [CUIT], COUNT(o.CodOrden_389ME) AS [Órdenes de compra],
                       ISNULL(SUM(o.PrecioTotal_389ME), 0) AS [Monto total]
                FROM Proveedor p
                LEFT JOIN OrdenCompra o ON o.CUIT_389ME = p.CUIT_389ME
                GROUP BY p.Nombre_389ME, p.CUIT_389ME
                ORDER BY [Órdenes de compra] DESC, [Monto total] DESC");
        }

        public DataTable OrdenesSinEntregar_389ME()
        {
            return Consultar_389ME(@"
                SELECT o.CodOrden_389ME AS [Orden], p.Nombre_389ME AS [Proveedor], o.FechaCreacion_389ME AS [Fecha],
                       o.Estado_389ME AS [Estado], DATEDIFF(day, o.FechaCreacion_389ME, GETDATE()) AS [Días de espera],
                       SUM(d.Cantidad_389ME - ISNULL(d.CantidadRecibida_389ME, 0)) AS [Cantidad sin entregar],
                       o.PrecioTotal_389ME AS [Precio total]
                FROM OrdenCompra o
                INNER JOIN Proveedor p ON p.CUIT_389ME = o.CUIT_389ME
                INNER JOIN OrdenCompraDetalle d ON d.CodOrden_389ME = o.CodOrden_389ME
                WHERE o.Estado_389ME <> 'Recibida'
                GROUP BY o.CodOrden_389ME, p.Nombre_389ME, o.FechaCreacion_389ME, o.Estado_389ME, o.PrecioTotal_389ME
                ORDER BY o.FechaCreacion_389ME");
        }

        public DataTable MetodosDePago_389ME()
        {
            return Consultar_389ME(@"
                SELECT MetodoPago_389ME AS [Método de pago], COUNT(*) AS [Ventas],
                       CAST(100.0 * COUNT(*) / SUM(COUNT(*)) OVER () AS decimal(5, 1)) AS [% de las ventas],
                       SUM(MontoTotal_389ME) AS [Monto total]
                FROM Factura
                GROUP BY MetodoPago_389ME
                ORDER BY [Ventas] DESC");
        }

        // Datos para las predicciones de productos: ventas de los ultimos 30 dias, de los 30 anteriores
        // y el costo de la receta (insumos x precio actual de cada insumo)
        public DataTable DatosProductos_389ME()
        {
            return Consultar_389ME(@"
                SELECT p.Nombre_389ME AS Nombre, p.Precio_389ME AS Precio, p.Stock_389ME AS Stock,
                       ISNULL((SELECT SUM(d.Cantidad_389ME) FROM FacturaDetalle d
                               INNER JOIN Factura f ON f.CodFactura_389ME = d.CodFactura_389ME
                               WHERE d.CodProducto_389ME = p.CodProducto_389ME AND f.Fecha_389ME >= DATEADD(day, -30, GETDATE())), 0) AS Ultimos30,
                       ISNULL((SELECT SUM(d.Cantidad_389ME) FROM FacturaDetalle d
                               INNER JOIN Factura f ON f.CodFactura_389ME = d.CodFactura_389ME
                               WHERE d.CodProducto_389ME = p.CodProducto_389ME AND f.Fecha_389ME >= DATEADD(day, -60, GETDATE())
                                 AND f.Fecha_389ME < DATEADD(day, -30, GETDATE())), 0) AS Anteriores30,
                       ISNULL((SELECT SUM(r.Cantidad_389ME * i.Precio_389ME) FROM Receta r
                               INNER JOIN Insumo i ON i.CodInsumo_389ME = r.CodInsumo_389ME
                               WHERE r.CodProducto_389ME = p.CodProducto_389ME), 0) AS CostoReceta
                FROM Producto p
                WHERE p.Activo_389ME = 1");
        }

        // Datos para la prediccion de insumos: consumo por las ventas de los ultimos 30 dias
        public DataTable DatosInsumos_389ME()
        {
            return Consultar_389ME(@"
                SELECT i.Nombre_389ME AS Nombre, i.UnidadMedida_389ME AS Unidad, i.Stock_389ME AS Stock, i.StockMinimo_389ME AS StockMinimo,
                       ISNULL((SELECT SUM(ci.CantidadConsumida_389ME) FROM ConsumoInsumo ci
                               INNER JOIN Factura f ON f.CodFactura_389ME = ci.CodFactura_389ME
                               WHERE ci.CodInsumo_389ME = i.CodInsumo_389ME AND f.Fecha_389ME >= DATEADD(day, -30, GETDATE())), 0) AS Consumo30
                FROM Insumo i");
        }

        // Unidades vendidas por mes del año (todos los años juntos) y en cuantos años distintos hubo ventas ese mes
        public DataTable VentasPorMesDelAnio_389ME()
        {
            return Consultar_389ME(@"
                SELECT MONTH(f.Fecha_389ME) AS Mes, COUNT(DISTINCT YEAR(f.Fecha_389ME)) AS Anios, SUM(d.Cantidad_389ME) AS Unidades
                FROM Factura f
                INNER JOIN FacturaDetalle d ON d.CodFactura_389ME = f.CodFactura_389ME
                GROUP BY MONTH(f.Fecha_389ME)");
        }
    }
}
