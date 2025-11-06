using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using CapaPresentacion.Reportes;
using CapaNegocio;

namespace CapaPresentacion.Forms.Reportes
{
    /// <summary>
    /// Formulario para mostrar el Dashboard de Ventas
    /// </summary>
    public partial class FrmDashboardVentas : Form
    {
        private GeneradorReportes generadorReportes = new GeneradorReportes();
        private ExportadorReportes exportador = new ExportadorReportes();
        private CN_Sucursal cnSucursal = new CN_Sucursal();
        private DataSet dsReporteActual = null;

        private NumericUpDown nudPeriodo;
        private ComboBox cmbSucursal;
        private ComboBox cmbTipoCliente;
        private Button btnGenerar;
        private Button btnExportarPDF;
        private Button btnExportarExcel;
        private TabControl tabControl;
        private DataGridView dgvResumen;
        private DataGridView dgvVentasPorDia;
        private DataGridView dgvVentasPorSucursal;
        private DataGridView dgvTopClientes;

        public FrmDashboardVentas()
        {
            InitializeComponent();
            this.Text = "Dashboard - Ventas";
            this.StartPosition = FormStartPosition.CenterParent;
            CargarSucursales();
        }

        private void InitializeComponent()
        {
            Panel pnlPrincipal = new Panel();
            pnlPrincipal.Dock = DockStyle.Fill;
            pnlPrincipal.BackColor = Color.White;

            tabControl = new TabControl();
            tabControl.Dock = DockStyle.Fill;

            TabPage tabResumen = new TabPage("Resumen");
            dgvResumen = new DataGridView();
            dgvResumen.Dock = DockStyle.Fill;
            dgvResumen.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvResumen.ReadOnly = true;
            dgvResumen.AllowUserToAddRows = false;
            tabResumen.Controls.Add(dgvResumen);

            TabPage tabVentasPorDia = new TabPage("Ventas por Día");
            dgvVentasPorDia = new DataGridView();
            dgvVentasPorDia.Dock = DockStyle.Fill;
            dgvVentasPorDia.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvVentasPorDia.ReadOnly = true;
            dgvVentasPorDia.AllowUserToAddRows = false;
            tabVentasPorDia.Controls.Add(dgvVentasPorDia);

            TabPage tabVentasPorSucursal = new TabPage("Ventas por Sucursal");
            dgvVentasPorSucursal = new DataGridView();
            dgvVentasPorSucursal.Dock = DockStyle.Fill;
            dgvVentasPorSucursal.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvVentasPorSucursal.ReadOnly = true;
            dgvVentasPorSucursal.AllowUserToAddRows = false;
            tabVentasPorSucursal.Controls.Add(dgvVentasPorSucursal);

            TabPage tabTopClientes = new TabPage("Top Clientes");
            dgvTopClientes = new DataGridView();
            dgvTopClientes.Dock = DockStyle.Fill;
            dgvTopClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTopClientes.ReadOnly = true;
            dgvTopClientes.AllowUserToAddRows = false;
            tabTopClientes.Controls.Add(dgvTopClientes);

            tabControl.TabPages.Add(tabResumen);
            tabControl.TabPages.Add(tabVentasPorDia);
            tabControl.TabPages.Add(tabVentasPorSucursal);
            tabControl.TabPages.Add(tabTopClientes);

            Panel pnlControles = new Panel();
            pnlControles.Dock = DockStyle.Top;
            pnlControles.Height = 120;
            pnlControles.BackColor = Color.FromArgb(240, 240, 240);
            pnlControles.Padding = new Padding(20);

            Label lblPeriodo = new Label { Text = "Período (días):", Location = new Point(20, 20), AutoSize = true, Font = new Font("Segoe UI", 10) };
            nudPeriodo = new NumericUpDown { Location = new Point(20, 45), Size = new Size(100, 25), Font = new Font("Segoe UI", 10), Minimum = 1, Maximum = 365, Value = 30 };

            Label lblSucursal = new Label { Text = "Sucursal (Opcional):", Location = new Point(140, 20), AutoSize = true, Font = new Font("Segoe UI", 10) };
            cmbSucursal = new ComboBox { Location = new Point(140, 45), Size = new Size(250, 25), Font = new Font("Segoe UI", 10), DropDownStyle = ComboBoxStyle.DropDownList };

            Label lblTipoCliente = new Label { Text = "Tipo Cliente (Opcional):", Location = new Point(410, 20), AutoSize = true, Font = new Font("Segoe UI", 10) };
            cmbTipoCliente = new ComboBox { Location = new Point(410, 45), Size = new Size(200, 25), Font = new Font("Segoe UI", 10), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbTipoCliente.Items.Add("Todos");
            cmbTipoCliente.Items.AddRange(new string[] { "Individual", "Empresa", "Mayorista" });
            cmbTipoCliente.SelectedIndex = 0;

            btnGenerar = new Button { Text = "Generar Dashboard", Location = new Point(630, 20), Size = new Size(130, 35), 
                BackColor = Color.FromArgb(0, 102, 204), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10) };
            btnGenerar.FlatAppearance.BorderSize = 0;
            btnGenerar.Click += BtnGenerar_Click;

            btnExportarPDF = new Button { Text = "Exportar PDF", Location = new Point(630, 60), Size = new Size(130, 30), 
                BackColor = Color.FromArgb(220, 53, 69), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9), Enabled = false };
            btnExportarPDF.FlatAppearance.BorderSize = 0;
            btnExportarPDF.Click += BtnExportarPDF_Click;

            btnExportarExcel = new Button { Text = "Exportar Excel", Location = new Point(770, 60), Size = new Size(130, 30), 
                BackColor = Color.FromArgb(40, 167, 69), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9), Enabled = false };
            btnExportarExcel.FlatAppearance.BorderSize = 0;
            btnExportarExcel.Click += BtnExportarExcel_Click;

            pnlControles.Controls.AddRange(new Control[] { lblPeriodo, nudPeriodo, lblSucursal, cmbSucursal, 
                lblTipoCliente, cmbTipoCliente, btnGenerar, btnExportarPDF, btnExportarExcel });

            pnlPrincipal.Controls.Add(tabControl);
            pnlPrincipal.Controls.Add(pnlControles);
            this.Controls.Add(pnlPrincipal);
        }

        private void CargarSucursales()
        {
            try
            {
                DataTable dtSucursales = cnSucursal.Listar();
                cmbSucursal.DisplayMember = "Nombre_Sucursal";
                cmbSucursal.ValueMember = "Cod_Sucursal";
                
                DataRow row = dtSucursales.NewRow();
                row["Cod_Sucursal"] = 0;
                row["Nombre_Sucursal"] = "Todas las Sucursales";
                dtSucursales.Rows.InsertAt(row, 0);
                
                cmbSucursal.DataSource = dtSucursales;
                cmbSucursal.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar sucursales: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnGenerar_Click(object sender, EventArgs e)
        {
            try
            {
                int periodo = (int)nudPeriodo.Value;
                int? codSucursal = null;
                if (cmbSucursal.SelectedIndex > 0)
                {
                    codSucursal = Convert.ToInt32(cmbSucursal.SelectedValue);
                }

                string tipoCliente = null;
                if (cmbTipoCliente.SelectedIndex > 0)
                {
                    tipoCliente = cmbTipoCliente.SelectedItem.ToString();
                }

                DataSet ds = generadorReportes.GenerarDashboardVentas(periodo, codSucursal, tipoCliente);
                dsReporteActual = ds;

                if (ds.Tables.Contains("Resumen"))
                    dgvResumen.DataSource = ds.Tables["Resumen"];
                if (ds.Tables.Contains("VentasPorDia"))
                    dgvVentasPorDia.DataSource = ds.Tables["VentasPorDia"];
                if (ds.Tables.Contains("VentasPorSucursal"))
                    dgvVentasPorSucursal.DataSource = ds.Tables["VentasPorSucursal"];
                if (ds.Tables.Contains("TopClientes"))
                    dgvTopClientes.DataSource = ds.Tables["TopClientes"];

                // Habilitar botones de exportación si hay datos
                bool hayDatos = ds.Tables.Count > 0 && ds.Tables.Cast<DataTable>().Any(t => t.Rows.Count > 0);
                btnExportarPDF.Enabled = hayDatos;
                btnExportarExcel.Enabled = hayDatos;

                if (ds.Tables.Count == 0)
                {
                    MessageBox.Show("No se encontraron datos para los criterios seleccionados.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al generar dashboard: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private DataTable ObtenerTablaActual()
        {
            if (dsReporteActual == null) return null;

            int indiceTab = tabControl.SelectedIndex;
            string nombreTabla = "";
            
            switch (indiceTab)
            {
                case 0: nombreTabla = "Resumen"; break;
                case 1: nombreTabla = "VentasPorDia"; break;
                case 2: nombreTabla = "VentasPorSucursal"; break;
                case 3: nombreTabla = "TopClientes"; break;
            }

            if (!string.IsNullOrEmpty(nombreTabla) && dsReporteActual.Tables.Contains(nombreTabla))
            {
                return dsReporteActual.Tables[nombreTabla];
            }

            return null;
        }

        private void BtnExportarPDF_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = ObtenerTablaActual();
                if (dt == null || dt.Rows.Count == 0)
                {
                    MessageBox.Show("No hay datos en la pestaña actual para exportar. Por favor genere el dashboard primero.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string nombreTabla = tabControl.SelectedTab.Text;
                string rutaArchivo = exportador.ExportarAPDF(dt, $"Dashboard Ventas - {nombreTabla}", $"DashboardVentas_{nombreTabla}");
                if (MessageBox.Show("Reporte exportado exitosamente a PDF.\n\n¿Desea abrir la carpeta del archivo?", "Éxito", 
                    MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                {
                    exportador.AbrirCarpeta(rutaArchivo);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al exportar a PDF: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnExportarExcel_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = ObtenerTablaActual();
                if (dt == null || dt.Rows.Count == 0)
                {
                    MessageBox.Show("No hay datos en la pestaña actual para exportar. Por favor genere el dashboard primero.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string nombreTabla = tabControl.SelectedTab.Text;
                string rutaArchivo = exportador.ExportarAExcel(dt, $"Dashboard Ventas - {nombreTabla}", $"DashboardVentas_{nombreTabla}");
                if (MessageBox.Show("Reporte exportado exitosamente a Excel.\n\n¿Desea abrir la carpeta del archivo?", "Éxito", 
                    MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                {
                    exportador.AbrirCarpeta(rutaArchivo);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al exportar a Excel: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

