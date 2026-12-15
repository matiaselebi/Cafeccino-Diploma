using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using BE;

namespace DAL
{
    // Bitacora de cambios de productos. Las versiones las inserta el trigger TR_Producto_Cambios:
    // desde el programa solo se consultan y se cambia la marca Act. Nunca se borran.
    public class DALProducto_C
    {
        private string cadenaConexion_389ME = Conexion.cadena;

        public List<Producto_C> Listar_389ME()
        {
            return Filtrar_389ME(0, "", null, null);
        }

        // Codigo 0, nombre vacio o fecha sin elegir (null) significan "todos". Las dos fechas se incluyen.
        public List<Producto_C> Filtrar_389ME(int codProducto_389ME, string nombre_389ME, DateTime? fechaInicio_389ME, DateTime? fechaFin_389ME)
        {
            List<Producto_C> lista_389ME = new List<Producto_C>();
            string query_389ME = @"SELECT IdProductoC_389ME, CodProducto_389ME, Fecha_389ME, Hora_389ME, Nombre_389ME, Titulo_389ME,
                                          Precio_389ME, Stock_389ME, Activo_389ME, Act_389ME, DVH_389ME
                                   FROM Producto_C
                                   WHERE (@cod = 0 OR CodProducto_389ME = @cod) AND (@nombre = '' OR Nombre_389ME = @nombre)
                                     AND (@desde IS NULL OR Fecha_389ME >= @desde) AND (@hasta IS NULL OR Fecha_389ME <= @hasta)
                                   ORDER BY Fecha_389ME DESC, Hora_389ME DESC, IdProductoC_389ME DESC";

            using (SqlConnection connection_389ME = new SqlConnection(cadenaConexion_389ME))
            using (SqlCommand command_389ME = new SqlCommand(query_389ME, connection_389ME))
            {
                command_389ME.Parameters.AddWithValue("@cod", codProducto_389ME);
                command_389ME.Parameters.AddWithValue("@nombre", nombre_389ME ?? "");
                command_389ME.Parameters.Add("@desde", SqlDbType.Date).Value = (object)fechaInicio_389ME?.Date ?? DBNull.Value;
                command_389ME.Parameters.Add("@hasta", SqlDbType.Date).Value = (object)fechaFin_389ME?.Date ?? DBNull.Value;
                connection_389ME.Open();
                using (SqlDataReader datareader_389ME = command_389ME.ExecuteReader())
                {
                    while (datareader_389ME.Read())
                    {
                        lista_389ME.Add(new Producto_C
                        {
                            IdProductoC_389ME = Convert.ToInt32(datareader_389ME["IdProductoC_389ME"]),
                            CodProducto_389ME = Convert.ToInt32(datareader_389ME["CodProducto_389ME"]),
                            Fecha_389ME = Convert.ToDateTime(datareader_389ME["Fecha_389ME"]),
                            Hora_389ME = (TimeSpan)datareader_389ME["Hora_389ME"],
                            Nombre_389ME = datareader_389ME["Nombre_389ME"].ToString(),
                            Titulo_389ME = datareader_389ME["Titulo_389ME"].ToString(),
                            Precio_389ME = Convert.ToDouble(datareader_389ME["Precio_389ME"]),
                            Stock_389ME = Convert.ToInt32(datareader_389ME["Stock_389ME"]),
                            Activo_389ME = Convert.ToBoolean(datareader_389ME["Activo_389ME"]),
                            Act_389ME = Convert.ToBoolean(datareader_389ME["Act_389ME"]),
                            DVH_389ME = datareader_389ME["DVH_389ME"] == DBNull.Value ? 0 : Convert.ToInt32(datareader_389ME["DVH_389ME"])
                        });
                    }
                }
            }
            return lista_389ME;
        }

        // La version elegida pasa a ser la actual del producto y las demas dejan de serlo
        public void MarcarActual_389ME(int idProductoC_389ME, int codProducto_389ME)
        {
            string query_389ME = @"UPDATE Producto_C SET Act_389ME = CASE WHEN IdProductoC_389ME = @id THEN 1 ELSE 0 END
                                   WHERE CodProducto_389ME = @cod";

            using (SqlConnection connection_389ME = new SqlConnection(cadenaConexion_389ME))
            using (SqlCommand command_389ME = new SqlCommand(query_389ME, connection_389ME))
            {
                command_389ME.Parameters.AddWithValue("@id", idProductoC_389ME);
                command_389ME.Parameters.AddWithValue("@cod", codProducto_389ME);
                connection_389ME.Open();
                command_389ME.ExecuteNonQuery();
            }
        }
    }
}
