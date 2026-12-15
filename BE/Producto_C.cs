using System;

namespace BE
{
    // Una version de un producto: lo que guarda la bitacora de cambios (tabla Producto_C)
    public class Producto_C
    {
        public int IdProductoC_389ME { get; set; }
        public int CodProducto_389ME { get; set; }
        public DateTime Fecha_389ME { get; set; }
        public TimeSpan Hora_389ME { get; set; }
        public string Nombre_389ME { get; set; }
        public string Titulo_389ME { get; set; }
        public double Precio_389ME { get; set; }
        public int Stock_389ME { get; set; }
        // Falso si en esa version el producto estaba eliminado (borrado logico)
        public bool Activo_389ME { get; set; }
        // Verdadero en la version actual del producto
        public bool Act_389ME { get; set; }
        public int DVH_389ME { get; set; }
    }
}
