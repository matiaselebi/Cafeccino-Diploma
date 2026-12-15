using System;
using System.Collections.Generic;
using BE;
using DAL;

namespace BLL
{
    // Auditoria de cambios de productos: consulta las versiones guardadas en Producto_C y activa una anterior
    public class BLLProducto_C
    {
        private readonly DALProducto_C dalProductoC_389ME = new DALProducto_C();
        private readonly BLLProducto bllProducto_389ME = new BLLProducto();
        private readonly BLLBitacoraEventos bllBitacora_389ME = new BLLBitacoraEventos();
        private readonly BLLDigitoVerificador bllDigito_389ME = new BLLDigitoVerificador();

        public List<Producto_C> Listar_389ME()
        {
            return dalProductoC_389ME.Listar_389ME();
        }

        // Codigo 0, nombre vacio o fecha sin elegir (null) significan "todos"
        public List<Producto_C> Filtrar_389ME(int codProducto_389ME, string nombre_389ME, DateTime? fechaInicio_389ME, DateTime? fechaFin_389ME)
        {
            if (fechaInicio_389ME.HasValue && fechaInicio_389ME.Value.Date > DateTime.Today)
                throw new Exception("La fecha inicial no puede ser posterior a hoy.");
            if (fechaInicio_389ME.HasValue && fechaFin_389ME.HasValue && fechaInicio_389ME.Value.Date > fechaFin_389ME.Value.Date)
                throw new Exception("La fecha inicial no puede ser mayor que la fecha final.");

            return dalProductoC_389ME.Filtrar_389ME(codProducto_389ME, nombre_389ME, fechaInicio_389ME, fechaFin_389ME);
        }

        // El producto vuelve a tener los datos de la version elegida. No se crea una version nueva:
        // solo cambia cual es la actual (Act).
        public void Activar_389ME(Producto_C version_389ME)
        {
            if (version_389ME == null)
                throw new Exception("Seleccione una versión para activar.");
            if (version_389ME.Act_389ME)
                throw new Exception("La versión seleccionada ya es la actual.");

            bllProducto_389ME.ActivarVersion_389ME(new Producto
            {
                CodProducto_389ME = version_389ME.CodProducto_389ME,
                Nombre_389ME = version_389ME.Nombre_389ME,
                Titulo_389ME = version_389ME.Titulo_389ME,
                Precio_389ME = version_389ME.Precio_389ME,
                Stock_389ME = version_389ME.Stock_389ME,
                Activo_389ME = version_389ME.Activo_389ME
            });
            dalProductoC_389ME.MarcarActual_389ME(version_389ME.IdProductoC_389ME, version_389ME.CodProducto_389ME);
            bllDigito_389ME.Recalcular_389ME("Producto", "Producto_C");

            bllBitacora_389ME.RegistrarEvento_389ME("Activación de versión de producto",
                $"Código {version_389ME.CodProducto_389ME} ({version_389ME.Nombre_389ME}) - versión del {version_389ME.Fecha_389ME:dd/MM/yyyy} {version_389ME.Hora_389ME}",
                "Maestros", "Alta");
        }
    }
}
