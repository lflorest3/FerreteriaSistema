using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using CapaPresentacion.Reportes;

namespace CapaPresentacion.Forms.Reportes
{
    /// <summary>
    /// Formulario para mostrar el Dashboard de Envíos
    /// </summary>
    public partial class FrmDashboardEnvios : Form
    {
        private GeneradorReportes generadorReportes = new GeneradorReportes();
        private ExportadorReportes exportador = new ExportadorReportes();
        private DataSet dsReporteActual = null;

        private NumericUpDown nudPeriodo;
        private ComboBox cmbEstado;
        private TextBox txtVehiculo;
        private Button btnGenerar;
        private Button btnExportarPDF;
        private Button btnExportarExcel;
        private TabControl tabControl;
        private DataGridView dgvResumen;
        private DataGridView dgvEnviosPorEstado;
        private DataGridView dgvEnviosPorVehiculo;

        public FrmDashboardEnvios()
        {
            InitializeComponent();
            this.Text = "Dashboard - Envíos";
            this.StartPosition = FormStartPosition.CenterParent;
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

            TabPage tabEnviosPorEstado = new TabPage("Envíos por Estado");
            dgvEnviosPorEstado = new DataGridView();
            dgvEnviosPorEstado.Dock = DockStyle.Fill;
            dgvEnviosPorEstado.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEnviosPorEstado.ReadOnly = true;
            dgvEnviosPorEstado.AllowUserToAddRows = false;
            tabEnviosPorEstado.Controls.Add(dgvEnviosPorEstado);

            TabPage tabEnviosPorVehiculo = new TabPage("Envíos por Vehículo");
            dgvEnviosPorVehiculo = new DataGridView();
            dgvEnviosPorVehiculo.Dock = DockStyle.Fill;
            dgvEnviosPorVehiculo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEnviosPorVehiculo.ReadOnly = true;
            dgvEnviosPorVehiculo.AllowUserToAddRows = false;
            tabEnviosPorVehiculo.Controls.Add(dgvEnviosPorVehiculo);

            tabControl.TabPages.Add(tabResumen);
            tabControl.TabPages.Add(tabEnviosPorEstado);
            tabControl.TabPages.Add(tabEnviosPorVehiculo);

            Panel pnlControles = new Panel();
            pnlControles.Dock = DockStyle.Top;
            pnlControles.Height = 120;
            pnlControles.BackColor = Color.FromArgb(240, 240, 240);
            pnlControles.Padding = new Padding(20);

            Label lblPeriodo = new Label { Text = "Período (días):", Location = new Point(20, 20), AutoSize = true, Font = new Font("Segoe UI", 10) };
            nudPeriodo = new NumericUpDown { Location = new Point(20, 45), Size = new Size(100, 25), Font = new Font("Segoe UI", 10), Minimum = 1, Maximum = 365, Value = 30 };

            Label lblEstado = new Label { Text = "Estado (Opcional):", Location = new Point(140, 20), AutoSize = true, Font = new Font("Segoe UI", 10) };
            cmbEstado = new ComboBox { Location = new Point(140, 45), Size = new Size(200, 25), Font = new Font("Segoe UI", 10), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbEstado.Items.Add("Todos");
            cmbEstado.Items.AddRange(new string[] { "Pendiente", "En Tránsito", "En Ruta", "Entregado", "Cancelado" });
            cmbEstado.SelectedIndex = 0;

            Label lblVehiculo = new Label { Text = "Vehículo (Opcional):", Location = new Point(360, 20), AutoSize = true, Font = new Font("Segoe UI", 10) };
            txtVehiculo = new TextBox { Location = new Point(360, 45), Size = new Size(200, 25), Font = new Font("Segoe UI", 10) };

            btnGenerar = new Button { Text = "Generar Dashboard", Location = new Point(580, 20), Size = new Size(130, 35), 
                BackColor = Color.FromArgb(0, 102, 204), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10) };
            btnGenerar.FlatAppearance.BorderSize = 0;
            btnGenerar.Click += BtnGenerar_Click;

            btnExportarPDF = new Button { Text = "Exportar PDF", Location = new Point(580, 60), Size = new Size(130, 30), 
                BackColor = Color.FromArgb(220, 53, 69), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9), Enabled = false };
            btnExportarPDF.FlatAppearance.BorderSize = 0;
            btnExportarPDF.Click += BtnExportarPDF_Click;

            btnExportarExcel = new Button { Text = "Exportar Excel", Location = new Point(720, 60), Size = new Size(130, 30), 
                BackColor = Color.FromArgb(40, 167, 69), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9), Enabled = false };
            btnExportarExcel.FlatAppearance.BorderSize = 0;
            btnExportarExcel.Click += BtnExportarExcel_Click;

            pnlControles.Controls.AddRange(new Control[] { lblPeriodo, nudPeriodo, lblEstado, cmbEstado, 
                lblVehiculo, txtVehiculo, btnGenerar, btnExportarPDF, btnExportarExcel });

            pnlPrincipal.Controls.Add(tabControl);
            pnlPrincipal.Controls.Add(pnlControles);
            this.Controls.Add(pnlPrincipal);
        }

        private void BtnGenerar_Click(object sender, EventArgs e)
        {
            try
            {
                int periodo = (int)nudPeriodo.Value;
                string estado = null;
                if (cmbEstado.SelectedIndex > 0)
                {
                    estado = cmbEstado.SelectedItem.ToString();
                }

                string vehiculo = string.IsNullOrWhiteSpace(txtVehiculo.Text) ? null : txtVehiculo.Text.Trim();

                DataSet ds = generadorReportes.GenerarDashboardEnvios(periodo, estado, vehiculo);
                dsReporteActual = ds;

                if (ds.Tables.Contains("Resumen"))
                    dgvResumen.DataSource = ds.Tables["Resumen"];
                if (ds.Tables.Contains("EnviosPorEstado"))
                    dgvEnviosPorEstado.DataSource = ds.Tables["EnviosPorEstado"];
                if (ds.Tables.Contains("EnviosPorVehiculo"))
                    dgvEnviosPorVehiculo.DataSource = ds.Tables["EnviosPorVehiculo"];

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
                case 1: nombreTabla = "EnviosPorEstado"; break;
                case 2: nombreTabla = "EnviosPorVehiculo"; break;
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
                string rutaArchivo = exportador.ExportarAPDF(dt, $"Dashboard Envíos - {nombreTabla}", $"DashboardEnvios_{nombreTabla}");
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
                string rutaArchivo = exportador.ExportarAExcel(dt, $"Dashboard Envíos - {nombreTabla}", $"DashboardEnvios_{nombreTabla}");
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

