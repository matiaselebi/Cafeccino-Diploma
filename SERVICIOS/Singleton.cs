using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

using BE;

namespace SERVICIOS
{
    public class Singleton
    {
        private static Singleton instance;
        private static Usuario usuario;
        private static Perfil perfil;

        private Singleton() { }

        public static Singleton Instancia
        {
            get
            {
                if (instance == null)
                {
                    instance = new Singleton();
                }

                return instance;
            }
        }

        public void IniciarSesion(Usuario userNuevo, Perfil perfilNuevo)
        {
            usuario = userNuevo;
            perfil = perfilNuevo;
        }

        public void CerrarSesion()
        {
            usuario = null;
            perfil = null;
        }

        public Usuario Usuario
        {
            get { return usuario; }
        }

        // Arbol de permisos (Composite) del perfil del usuario conectado
        public Perfil Perfil
        {
            get { return perfil; }
        }

        public bool EsAdministrador()
        {
            return usuario != null && string.Equals(usuario.Rol, "administrador", StringComparison.OrdinalIgnoreCase);
        }
    }
}
