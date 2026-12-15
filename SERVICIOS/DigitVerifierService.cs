using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BE;

namespace SERVICIOS
{
    public static class DigitVerifierService
    {
        private static int ToNumeric(object value)
        {
            if (value == null) return 0;
            if (value is int entero) return entero;
            // El telefono es long: hasta int.MaxValue da lo mismo que antes, asi no cambian los DVH guardados
            if (value is long largo) return (int)(largo % int.MaxValue);
            if (value is bool booleano) return booleano ? 1 : 0;
            if (value is string texto) return texto.Sum(caracter => (int)caracter);
            // Importes, cantidades y fechas se pasan a texto y cada caracter pesa segun su posicion,
            // asi cualquier cambio de un digito cambia el DVH
            if (value is DBNull) return 0;
            if (value is decimal importe) return TextoPonderado(importe.ToString(System.Globalization.CultureInfo.InvariantCulture));
            if (value is double cantidad) return TextoPonderado(cantidad.ToString("R", System.Globalization.CultureInfo.InvariantCulture));
            if (value is DateTime fecha) return TextoPonderado(fecha.ToString("yyyyMMddHHmmss"));
            if (value is TimeSpan hora) return TextoPonderado(hora.ToString("hhmmss"));
            return Convert.ToInt32(value);
        }

        private static int TextoPonderado(string texto)
        {
            int suma = 0;
            for (int posicion = 0; posicion < texto.Length; posicion++)
                suma += texto[posicion] * (posicion + 1);
            return suma;
        }

        // Valores guardados en la tabla DigitoVerificador (antes eran metodos de la entidad)
        public static List<int> ObtenerListaDVH(DigitoVerificador digito)
        {
            return digito.DVH.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToList();
        }

        public static int ObtenerDVV(DigitoVerificador digito)
        {
            return int.TryParse(digito.DVV, out int valor) ? valor : 0;
        }

        public static int CalcularDVH(Usuario usuario)
        {
            var valores = new object[]
            {
                usuario.DNI,
                usuario.NombreUsuario,
                usuario.Contraseña,
                usuario.Nombre,
                usuario.Apellido,
                usuario.Mail,
                usuario.NumTelefono,
                usuario.Rol
            };

            return CalcularDVH(valores);
        }

        // DVH de cualquier fila: cada valor se pasa a numero y se pondera por su posicion.
        // La suma es long para que un telefono grande no la desborde, y el resultado siempre queda entre 0 y 999.
        public static int CalcularDVH(object[] valores)
        {
            long suma = 0;
            for (int posicion = 0; posicion < valores.Length; posicion++)
                suma += (long)ToNumeric(valores[posicion]) * (posicion + 1);

            return EntreCeroYMil(suma);
        }

        public static int CalcularDVV(List<int> listaDVH)
        {
            long suma = 0;
            for (int posicion = 0; posicion < listaDVH.Count; posicion++)
                suma += (long)listaDVH[posicion] * (posicion + 1);

            return EntreCeroYMil(suma);
        }

        private static int EntreCeroYMil(long suma)
        {
            return (int)(((suma % 1000) + 1000) % 1000);
        }

        public static DigitoVerificador Recalcular(List<Usuario> usuarios)
        {
            List<int> listaDVH = new List<int>();

            foreach (Usuario usuario in usuarios)
            {
                int dvh = CalcularDVH(usuario);

                
                usuario.DVH = dvh;

                listaDVH.Add(dvh);
            }

            int dvv = CalcularDVV(listaDVH);

            return new DigitoVerificador
            {
                Tabla = "Usuario",
                DVV = dvv.ToString()
            };
        }

        public static bool Validar(List<Usuario> usuarios, DigitoVerificador dvGuardado)
        {
            if (dvGuardado == null)
                return false;

            return ObtenerFilasAlteradas(usuarios, dvGuardado).Count == 0;
        }
        public static List<int> ObtenerFilasAlteradas(List<Usuario> usuarios, DigitoVerificador dvGuardado)
        {
            List<int> filasAlteradas = new List<int>();

            if (dvGuardado == null)
                return filasAlteradas;


            List<int> dvhActual = new List<int>();

            foreach (Usuario usuario in usuarios)
            {
                int dvhCalculado = CalcularDVH(usuario);

                dvhActual.Add(dvhCalculado);

                
                if (dvhCalculado != usuario.DVH)
                {
                    filasAlteradas.Add(usuario.DNI);
                }
            }

            int dvvActual = CalcularDVV(dvhActual);

            int dvvGuardado = ObtenerDVV(dvGuardado);

            if (dvvActual != dvvGuardado)
            {
                filasAlteradas.Add(-2);
            }

            return filasAlteradas;
        }
    }
}