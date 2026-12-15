using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class Usuario
    {
        public int DNI { get; set; }
        public string NombreUsuario { get; set; }
        public string Contraseña { get; set; }

        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Mail { get; set; }
        public long NumTelefono { get; set; }
        public string Rol { get; set; }
        public int DVH { get; set; }
        public int IntentosFallidos { get; set; }
        public bool Bloqueado { get; set; }
        // Perfil asignado (el arbol de permisos del usuario conectado lo arma SERVICIOS)
        public int IdPerfil { get; set; }
        public string NombrePerfil { get; set; }
    }
}
