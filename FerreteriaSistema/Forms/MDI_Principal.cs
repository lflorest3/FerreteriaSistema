using System;
using System.Drawing;
using System.Windows.Forms;
using CapaPresentacion.Forms.CRUD;
using CapaPresentacion.Forms.Reportes;

namespace CapaPresentacion.Forms
{
    /// <summary>
    /// Formulario principal MDI con menú de navegación
    /// </summary>
    public partial class MDI_Principal : Form
    {
        public MDI_Principal()
        {
            InitializeComponent();
            this.Text = "Sistema de Gestión Ferretería - Principal";
            this.WindowState = FormWindowState.Maximized;
            this.IsMdiContainer = true;
        }

        private void InitializeComponent()
        {
            // MenuStrip principal
            MenuStrip menuPrincipal = new MenuStrip();
            menuPrincipal.Name = "menuPrincipal";
            menuPrincipal.Font = new Font("Segoe UI", 10);

            // Menú Administración
            ToolStripMenuItem mnuAdministracion = new ToolStripMenuItem("Administración");
            
            ToolStripMenuItem mnuRoles = new ToolStripMenuItem("Roles");
            mnuRoles.Click += (s, e) => AbrirFormulario<FrmRoles>();
            
            ToolStripMenuItem mnuSucursales = new ToolStripMenuItem("Sucursales");
            mnuSucursales.Click += (s, e) => AbrirFormulario<FrmSucursales>();
            
            ToolStripMenuItem mnuDistribuidores = new ToolStripMenuItem("Distribuidores");
            mnuDistribuidores.Click += (s, e) => AbrirFormulario<FrmDistribuidores>();
            
            ToolStripMenuItem mnuClientes = new ToolStripMenuItem("Clientes");
            mnuClientes.Click += (s, e) => AbrirFormulario<FrmClientes>();
            
            ToolStripMenuItem mnuEmpleados = new ToolStripMenuItem("Empleados");
            mnuEmpleados.Click += (s, e) => AbrirFormulario<FrmEmpleados>();
            
            ToolStripMenuItem mnuUsuarios = new ToolStripMenuItem("Usuarios");
            mnuUsuarios.Click += (s, e) => AbrirFormulario<FrmUsuarios>();

            mnuAdministracion.DropDownItems.Add(mnuRoles);
            mnuAdministracion.DropDownItems.Add(mnuSucursales);
            mnuAdministracion.DropDownItems.Add(mnuDistribuidores);
            mnuAdministracion.DropDownItems.Add(mnuClientes);
            mnuAdministracion.DropDownItems.Add(mnuEmpleados);
            mnuAdministracion.DropDownItems.Add(mnuUsuarios);

            // Menú Inventario
            ToolStripMenuItem mnuInventario = new ToolStripMenuItem("Inventario");
            
            ToolStripMenuItem mnuMateriales = new ToolStripMenuItem("Materiales");
            mnuMateriales.Click += (s, e) => AbrirFormulario<FrmMateriales>();
            
            ToolStripMenuItem mnuInventarios = new ToolStripMenuItem("Inventarios");
            mnuInventarios.Click += (s, e) => AbrirFormulario<FrmInventarios>();

            mnuInventario.DropDownItems.Add(mnuMateriales);
            mnuInventario.DropDownItems.Add(mnuInventarios);

            // Menú Ventas
            ToolStripMenuItem mnuVentas = new ToolStripMenuItem("Ventas");
            
            ToolStripMenuItem mnuVentasRegistro = new ToolStripMenuItem("Registro de Ventas");
            mnuVentasRegistro.Click += (s, e) => AbrirFormulario<FrmVentas>();
            
            ToolStripMenuItem mnuDetalleVentas = new ToolStripMenuItem("Detalle de Ventas");
            mnuDetalleVentas.Click += (s, e) => AbrirFormulario<FrmDetalleVentas>();

            mnuVentas.DropDownItems.Add(mnuVentasRegistro);
            mnuVentas.DropDownItems.Add(mnuDetalleVentas);

            // Menú Envíos
            ToolStripMenuItem mnuEnvios = new ToolStripMenuItem("Envíos");
            
            ToolStripMenuItem mnuEnviosRegistro = new ToolStripMenuItem("Registro de Envíos");
            mnuEnviosRegistro.Click += (s, e) => AbrirFormulario<FrmEnvios>();

            mnuEnvios.DropDownItems.Add(mnuEnviosRegistro);

            // Menú Pagos
            ToolStripMenuItem mnuPagos = new ToolStripMenuItem("Pagos");
            
            ToolStripMenuItem mnuPagosClientes = new ToolStripMenuItem("Pagos de Clientes");
            mnuPagosClientes.Click += (s, e) => AbrirFormulario<FrmPagosClientes>();
            
            ToolStripMenuItem mnuPagosDistribuidores = new ToolStripMenuItem("Pagos de Distribuidores");
            mnuPagosDistribuidores.Click += (s, e) => AbrirFormulario<FrmPagosDistribuidores>();
            
            ToolStripMenuItem mnuPagosEmpleados = new ToolStripMenuItem("Pagos de Empleados");
            mnuPagosEmpleados.Click += (s, e) => AbrirFormulario<FrmPagosEmpleados>();

            mnuPagos.DropDownItems.Add(mnuPagosClientes);
            mnuPagos.DropDownItems.Add(mnuPagosDistribuidores);
            mnuPagos.DropDownItems.Add(mnuPagosEmpleados);

            // Menú Reportes
            ToolStripMenuItem mnuReportes = new ToolStripMenuItem("Reportes");
            
            ToolStripMenuItem mnuReportesOperativos = new ToolStripMenuItem("Reportes Operativos");
            ToolStripMenuItem mnuReportesGerenciales = new ToolStripMenuItem("Reportes Gerenciales");
            
            ToolStripMenuItem mnuControlVentas = new ToolStripMenuItem("Control de Ventas");
            mnuControlVentas.Click += (s, e) => AbrirFormulario<FrmReporteControlVentas>();
            ToolStripMenuItem mnuControlEnvios = new ToolStripMenuItem("Control de Envíos");
            mnuControlEnvios.Click += (s, e) => AbrirFormulario<FrmReporteControlEnvios>();
            ToolStripMenuItem mnuControlInventario = new ToolStripMenuItem("Control de Inventario");
            mnuControlInventario.Click += (s, e) => AbrirFormulario<FrmReporteControlInventario>();
            
            ToolStripMenuItem mnuDashboardVentas = new ToolStripMenuItem("Dashboard Ventas");
            mnuDashboardVentas.Click += (s, e) => AbrirFormulario<FrmDashboardVentas>();
            ToolStripMenuItem mnuDashboardEnvios = new ToolStripMenuItem("Dashboard Envíos");
            mnuDashboardEnvios.Click += (s, e) => AbrirFormulario<FrmDashboardEnvios>();
            ToolStripMenuItem mnuDashboardInventario = new ToolStripMenuItem("Dashboard Inventario");
            mnuDashboardInventario.Click += (s, e) => AbrirFormulario<FrmDashboardInventario>();

            mnuReportesOperativos.DropDownItems.Add(mnuControlVentas);
            mnuReportesOperativos.DropDownItems.Add(mnuControlEnvios);
            mnuReportesOperativos.DropDownItems.Add(mnuControlInventario);
            
            mnuReportesGerenciales.DropDownItems.Add(mnuDashboardVentas);
            mnuReportesGerenciales.DropDownItems.Add(mnuDashboardEnvios);
            mnuReportesGerenciales.DropDownItems.Add(mnuDashboardInventario);

            mnuReportes.DropDownItems.Add(mnuReportesOperativos);
            mnuReportes.DropDownItems.Add(mnuReportesGerenciales);

            // Menú Salir
            ToolStripMenuItem mnuSalir = new ToolStripMenuItem("Salir");
            mnuSalir.Click += (s, e) => 
            {
                SesionUsuario.CerrarSesion();
                Application.Exit();
            };

            // Agregar menús al MenuStrip
            menuPrincipal.Items.Add(mnuAdministracion);
            menuPrincipal.Items.Add(mnuInventario);
            menuPrincipal.Items.Add(mnuVentas);
            menuPrincipal.Items.Add(mnuEnvios);
            menuPrincipal.Items.Add(mnuPagos);
            menuPrincipal.Items.Add(mnuReportes);
            menuPrincipal.Items.Add(mnuSalir);

            // Agregar MenuStrip al formulario
            this.MainMenuStrip = menuPrincipal;
            this.Controls.Add(menuPrincipal);

            // StatusStrip
            StatusStrip statusStrip = new StatusStrip();
            ToolStripStatusLabel lblUsuario = new ToolStripStatusLabel();
            lblUsuario.Text = "Usuario: " + (SesionUsuario.UsuarioActual?.Nombre_Empleado ?? "No conectado");
            statusStrip.Items.Add(lblUsuario);
            this.Controls.Add(statusStrip);
        }

        /// <summary>
        /// Abre un formulario genérico dentro del MDI
        /// </summary>
        private void AbrirFormulario<T>() where T : Form, new()
        {
            // Verificar si el formulario ya está abierto
            foreach (Form form in this.MdiChildren)
            {
                if (form.GetType() == typeof(T))
                {
                    form.Activate();
                    return;
                }
            }

            // Crear y mostrar nuevo formulario
            T formulario = new T();
            formulario.MdiParent = this;
            formulario.Show();
        }
    }
}

