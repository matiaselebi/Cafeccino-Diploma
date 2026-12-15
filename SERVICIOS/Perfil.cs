using System.Collections.Generic;
using BE;

namespace SERVICIOS
{
    // Patron Composite - componente: permiso simple (hoja) o familia/perfil (compuesto).
    // Esta en SERVICIOS porque tiene comportamiento: la capa BE solo tiene propiedades.
    public abstract class Perfil
    {
        public int Id { get; set; }
        public string Nombre { get; set; }

        public TipoPermiso? Permiso { get; set; }

        public abstract IList<Perfil> Hijos { get; }
        public abstract void AgregarHijo(Perfil perfil);
        public abstract void EliminarHijo(int id);
        public abstract void VaciarHijos();
    }
}
