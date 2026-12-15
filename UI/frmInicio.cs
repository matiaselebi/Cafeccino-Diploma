using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BE;
using BLL;
using SERVICIOS;

namespace CAFECCINO_INGENIERIA_DE_SOFTWARE
{
    public partial class frmInicio : Form, IObserver
    {
        public frmInicio()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            // El fondo grande de la ventana MDI se redibuja sobre un control interno (MdiClient)
            // que no respeta el DoubleBuffered del Form, y eso es lo que se ve lento/tironeado al
            // arrastrar la ventana rapido. Se activa el double buffer en ese control puntual.
            foreach (Control control in this.Controls)
            {
                if (control is MdiClient mdiClient)
                {
                    typeof(Control).InvokeMember(
                        "DoubleBuffered",
                        System.Reflection.BindingFlags.SetProperty | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic,
                        null, mdiClient, new object[] { true });
                    break;
                }
            }
        }
        public Login login = new Login();
        public CerrarSesion cerrarSesion = new CerrarSesion();
        public frmBitacoraEventos eventos = new frmBitacoraEventos();
        private GestionUsuarios gestionUsuarios;
        public AdministradorIdiomas administradorIdiomas = new AdministradorIdiomas();
        public GestionDePerfiles gestionDePerfiles = new GestionDePerfiles();
        public GestionDeFamilias gestionDeFamilias = new GestionDeFamilias();
        public frmAuditoriaCambios bitacoraCambios = new frmAuditoriaCambios();
        public frmReporteInteligente reporteInteligente = new frmReporteInteligente();
        public frmCambiarContraseña cambiarContraseña = new frmCambiarContraseña();
        public frmVerificacionIntegridad verificacionIntegridad = new frmVerificacionIntegridad();
        public GestionProductos gestionProductos = new GestionProductos();
        public frmVenta frmVenta = new frmVenta();
        public frmFacturas frmFacturas = new frmFacturas();
        public frmGestionClientes gestionClientes = new frmGestionClientes();
        public frmCambiarIdioma cambiarIdioma = new frmCambiarIdioma();
        public frmInsumos insumos = new frmInsumos();
        public frmRecetas recetas = new frmRecetas();
        public frmProveedores proveedores = new frmProveedores();
        public frmSolicitudCotizacion solicitudesCotizacion = new frmSolicitudCotizacion();
        public frmCotizaciones cotizaciones = new frmCotizaciones();
        public frmOrdenesCompra ordenesCompra = new frmOrdenesCompra();
        public frmRecepcionInsumos recepcionInsumos = new frmRecepcionInsumos();
        private frmInicio menuPrincipal;
        Traductor traductor = new Traductor();

        public void ActualizarIdioma(string idioma)
        {
            traductor.TraducirFormulario(this, int.Parse(idioma));
        }
        public frmInicio MenuPrincipal
        {
            get
            {
                if (menuPrincipal == null || menuPrincipal.IsDisposed)
                    menuPrincipal = this;
                return menuPrincipal;
            }
        }

        private void frmInicio_Load(object sender, EventArgs e)
        {
            cerrarSesionToolStripMenuItem.Visible = false;
            administradorToolStripMenuItem.Visible = false;
            cambiarContraseñaToolStripMenuItem.Visible = false;


            gestionUsuarios = new GestionUsuarios();
            gestionUsuarios.MdiParent = this;
            GestorIdiomas.Instancia.Suscribir(gestionUsuarios);


            eventos.MdiParent = this;
            GestorIdiomas.Instancia.Suscribir(eventos);


            administradorIdiomas.MdiParent = this;
            GestorIdiomas.Instancia.Suscribir(administradorIdiomas);


            gestionDePerfiles.MdiParent = this;
            GestorIdiomas.Instancia.Suscribir(gestionDePerfiles);


            gestionDeFamilias.MdiParent = this;
            GestorIdiomas.Instancia.Suscribir(gestionDeFamilias);

            GestorIdiomas.Instancia.Suscribir(bitacoraCambios);
            GestorIdiomas.Instancia.Suscribir(reporteInteligente);
            GestorIdiomas.Instancia.Suscribir(cambiarContraseña);
            GestorIdiomas.Instancia.Suscribir(verificacionIntegridad);
            GestorIdiomas.Instancia.Suscribir(cerrarSesion);
            GestorIdiomas.Instancia.Suscribir(gestionProductos);
            GestorIdiomas.Instancia.Suscribir(frmVenta);
            GestorIdiomas.Instancia.Suscribir(frmFacturas);
            GestorIdiomas.Instancia.Suscribir(gestionClientes);
            GestorIdiomas.Instancia.Suscribir(cambiarIdioma);
            GestorIdiomas.Instancia.Suscribir(insumos);
            GestorIdiomas.Instancia.Suscribir(recetas);
            GestorIdiomas.Instancia.Suscribir(proveedores);
            GestorIdiomas.Instancia.Suscribir(solicitudesCotizacion);
            GestorIdiomas.Instancia.Suscribir(cotizaciones);
            GestorIdiomas.Instancia.Suscribir(ordenesCompra);
            GestorIdiomas.Instancia.Suscribir(recepcionInsumos);

            // Las pantallas quedan abiertas detras de las demas: al volver a productos o insumos
            // se recarga la grilla para ver el stock que cambiaron las ventas y las recepciones
            MdiChildActivate += (sender_389ME, e_389ME) =>
            {
                if (ActiveMdiChild == gestionProductos) gestionProductos.ActualizarGrilla_389ME();
                if (ActiveMdiChild == insumos) insumos.ActualizarGrilla_389ME();
            };
            maestrosToolStripMenuItem.Visible = false;
            ventasToolStripMenuItem.Visible = false;
            comprasToolStripMenuItem.Visible = false;

            //Este metodo es para el frmInicio

            GestorIdiomas.Instancia.Suscribir(this);

            ValidarIntegridadInicial();
        }
        private void ValidarIntegridadInicial()
        {

            {
                // Antes de verificar: si la base viene de la version 1.0 y le falta algo de la 2.0, se agrega
                new BLLBackup().ActualizarBase_389ME();
                new BLLBitacoraEventos().RegistrarDesbloqueos_389ME();
                BLLUsuario bllUsuario = new BLLUsuario();
                bool integro = bllUsuario.ValidarIntegridad();

                // Las demas tablas tienen su propio control de digitos verificadores
                List<string> alteradas_389ME = new BLLDigitoVerificador().Verificar_389ME();
                if (!integro)
                    alteradas_389ME.Insert(0, "Usuario: se modificaron, agregaron o borraron filas por fuera del sistema.");

                if (alteradas_389ME.Count > 0)
                {
                    MessageBox.Show(
                        "Se detectaron tablas alteradas fuera del sistema:\n\n" + string.Join("\n", alteradas_389ME) + "\n\n" +
                        "Inicie sesión como administrador y utilice 'Administrador > Verificación de Integridad' " +
                        "para restaurar el último backup o recalcular los dígitos verificadores.",
                        "Alerta de integridad",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
        }
        private void iniciarSesionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            login.MdiParent = this;
            login.Show();
        }

        private void cerrarSesionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            cerrarSesion.MdiParent = this;
            cerrarSesion.Show();

        }


        private void bitacoraDeEventosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            eventos.MdiParent = this;
            // Si ya estaba abierta se oculta y se vuelve a mostrar: asi pasa al frente y recarga sus datos
            eventos.Hide();
            eventos.Show();
        }

        private void gestionDeUsuariosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (gestionUsuarios == null || gestionUsuarios.IsDisposed)
            {
                gestionUsuarios = new GestionUsuarios();
                gestionUsuarios.MdiParent = this;
            }
            // Si ya estaba abierta se oculta y se vuelve a mostrar: asi pasa al frente y recarga sus datos
            gestionUsuarios.Hide();
            gestionUsuarios.Show();
        }



        private void cambiarIdiomaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            cambiarIdioma.MdiParent = this;
            cambiarIdioma.Show();
        }

        private void insumosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            insumos.MdiParent = this;
            // Si ya estaba abierta se oculta y se vuelve a mostrar: asi pasa al frente y recarga sus datos
            insumos.Hide();
            insumos.Show();
        }

        private void recetasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            recetas.MdiParent = this;
            // Si ya estaba abierta se oculta y se vuelve a mostrar: asi pasa al frente y recarga sus datos
            recetas.Hide();
            recetas.Show();
        }

        private void proveedoresToolStripMenuItem_Click(object sender, EventArgs e)
        {
            proveedores.MdiParent = this;
            // Si ya estaba abierta se oculta y se vuelve a mostrar: asi pasa al frente y recarga sus datos
            proveedores.Hide();
            proveedores.Show();
        }

        private void solicitudesCotizacionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            solicitudesCotizacion.MdiParent = this;
            // Si ya estaba abierta se oculta y se vuelve a mostrar: asi pasa al frente y recarga sus datos
            solicitudesCotizacion.Hide();
            solicitudesCotizacion.Show();
        }

        private void cotizacionesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            cotizaciones.MdiParent = this;
            // Si ya estaba abierta se oculta y se vuelve a mostrar: asi pasa al frente y recarga sus datos
            cotizaciones.Hide();
            cotizaciones.Show();
        }

        private void ordenesCompraToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ordenesCompra.MdiParent = this;
            // Si ya estaba abierta se oculta y se vuelve a mostrar: asi pasa al frente y recarga sus datos
            ordenesCompra.Hide();
            ordenesCompra.Show();
        }

        private void recepcionInsumosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            recepcionInsumos.MdiParent = this;
            // Si ya estaba abierta se oculta y se vuelve a mostrar: asi pasa al frente y recarga sus datos
            recepcionInsumos.Hide();
            recepcionInsumos.Show();
        }

        private void gestionDeClientesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            gestionClientes.MdiParent = this;
            // Si ya estaba abierta se oculta y se vuelve a mostrar: asi pasa al frente y recarga sus datos
            gestionClientes.Hide();
            gestionClientes.Show();
        }

        private void gestionDeIdiomasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            administradorIdiomas.MdiParent = this;
            administradorIdiomas.Show();
        }

        private void gestionDePerfilesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            gestionDePerfiles.MdiParent = this;
            gestionDeFamilias.MdiParent = this;
            gestionDePerfiles.Show();
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }
        public void AplicarPermisosUsuario(List<Perfil> componentesUsuario)
        {

            ApagarMenuCompleto(menuStrip1.Items);


            HabilitarControlesRecursivo(componentesUsuario);
        }


        private void ApagarMenuCompleto(ToolStripItemCollection items)
        {
            foreach (ToolStripItem item in items)
            {


                if (item.Name == "ayudaToolStripMenuItem")
                {
                    item.Visible = true;
                    continue;
                }

                if (item.Name == "usuarioToolStripMenuItem")
                {
                    item.Visible = true;


                    if (item is ToolStripMenuItem menuDesplegableUsuario)
                    {

                        foreach (ToolStripItem subItem in menuDesplegableUsuario.DropDownItems)
                        {
                            subItem.Visible = true;
                        }
                    }

                    continue;
                }


                item.Visible = false;

                if (item is ToolStripMenuItem menuDesplegable)
                {
                    ApagarMenuCompleto(menuDesplegable.DropDownItems);
                }
            }
        }

        private void HabilitarControlesRecursivo(List<Perfil> componentes)
        {
            foreach (var comp in componentes)
            {
                if (comp is Permiso)
                {

                    ToolStripItem controlEncontrado = BuscarControlMenu(menuStrip1.Items, comp.Nombre);

                    if (controlEncontrado != null)
                    {
                        controlEncontrado.Visible = true;


                        PrenderPadresOcultos(controlEncontrado);
                    }
                }
                else if (comp is Familia)
                {
                    HabilitarControlesRecursivo(((Familia)comp).Hijos.ToList());
                }
            }
        }


        private ToolStripItem BuscarControlMenu(ToolStripItemCollection items, string nombreBuscar)
        {
            foreach (ToolStripItem item in items)
            {
                if (item.Name == nombreBuscar) return item;

                if (item is ToolStripMenuItem menuDesplegable)
                {
                    ToolStripItem encontrado = BuscarControlMenu(menuDesplegable.DropDownItems, nombreBuscar);
                    if (encontrado != null) return encontrado;
                }
            }
            return null;
        }


        private void PrenderPadresOcultos(ToolStripItem item)
        {
            if (item.OwnerItem != null)
            {
                item.OwnerItem.Visible = true;
                PrenderPadresOcultos(item.OwnerItem);
            }
        }

        // Ayuda en linea: al abrir el menu Ayuda, cada submenu (Usuario, Administrador, ...) muestra las mismas pantallas
        // que el usuario puede abrir en ese momento en el menu principal (segun sus permisos y si inicio sesion).
        // El administrador ve la ayuda de todas las pantallas. Al elegir una pantalla se abre directamente el PDF con su ayuda.
        private void ayudaToolStripMenuItem_DropDownOpening(object sender, EventArgs e)
        {
            Dictionary<ToolStripMenuItem, ToolStripMenuItem> grupos_389ME = new Dictionary<ToolStripMenuItem, ToolStripMenuItem>
            {
                { usuarioToolStripMenuItem1, usuarioToolStripMenuItem },
                { administradorToolStripMenuItem1, administradorToolStripMenuItem },
                { maestrosToolStripMenuItem1, maestrosToolStripMenuItem },
                { ventasToolStripMenuItem1, ventasToolStripMenuItem },
                { comprasToolStripMenuItem1, comprasToolStripMenuItem }
            };

            foreach (KeyValuePair<ToolStripMenuItem, ToolStripMenuItem> grupo_389ME in grupos_389ME)
            {
                ToolStripMenuItem ayuda_389ME = grupo_389ME.Key, menu_389ME = grupo_389ME.Value;
                ayuda_389ME.DropDownItems.Clear();
                ayuda_389ME.Text = menu_389ME.Text;   // mismo texto (y traduccion) que el menu principal

                bool administrador_389ME = Singleton.Instancia.EsAdministrador();
                if (administrador_389ME || menu_389ME.Available)
                {
                    foreach (ToolStripItem item_389ME in menu_389ME.DropDownItems)
                    {
                        if ((!administrador_389ME && !item_389ME.Available) || !AyudaEnLinea.Pdfs_389ME.ContainsKey(item_389ME.Name)) continue;
                        AgregarAyuda_389ME(ayuda_389ME, item_389ME.Text, AyudaEnLinea.Pdfs_389ME[item_389ME.Name]);
                        if (item_389ME.Name == "gestionDePerfilesToolStripMenuItem")
                            AgregarAyuda_389ME(ayuda_389ME, "Gestion de familias", AyudaEnLinea.PdfFamilias_389ME);
                    }
                }
                // Un submenu sin pantallas permitidas no se muestra
                ayuda_389ME.Available = ayuda_389ME.DropDownItems.Count > 0;
            }
        }

        private void AgregarAyuda_389ME(ToolStripMenuItem padre_389ME, string texto_389ME, string pdf_389ME)
        {
            ToolStripMenuItem item_389ME = new ToolStripMenuItem(texto_389ME);
            item_389ME.Click += (sender_389ME, e_389ME) => AyudaEnLinea.Abrir_389ME(pdf_389ME);
            padre_389ME.DropDownItems.Add(item_389ME);
        }

        private void reporteInteligenteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            reporteInteligente.MdiParent = this;
            // Si ya estaba abierta se oculta y se vuelve a mostrar: asi pasa al frente y recarga sus datos
            reporteInteligente.Hide();
            reporteInteligente.Show();
        }

        private void bitacoraDeCambiosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            bitacoraCambios.MdiParent = this;
            // Si ya estaba abierta se oculta y se vuelve a mostrar: asi pasa al frente y recarga sus datos
            bitacoraCambios.Hide();
            bitacoraCambios.Show();
        }



        private void verificaciónDeIntegridadToolStripMenuItem_Click(object sender, EventArgs e)
        {
            verificacionIntegridad.MdiParent = this;
            verificacionIntegridad.Show();
        }

        private void cambiarContraseñaToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            cambiarContraseña.MdiParent = this;
            cambiarContraseña.Show();
        }

        private void gestionDeProductosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            gestionProductos.MdiParent = this;
            // Si ya estaba abierta se oculta y se vuelve a mostrar: asi pasa al frente y recarga sus datos
            gestionProductos.Hide();
            gestionProductos.Show();
        }

        private void nuevaVentaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmVenta.MdiParent = this;
            frmVenta.Show();
        }

        private void verFacturasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmFacturas.MdiParent = this;
            // Si ya estaba abierta se oculta y se vuelve a mostrar: asi pasa al frente y recarga sus datos
            frmFacturas.Hide();
            frmFacturas.Show();
        }
    }
}
