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
    /// Formulario para mostrar el Dashboard de Inventario
    /// </summary>
    public partial class FrmDashboardInventario : Form
    {
        private GeneradorReportes generadorReportes = new GeneradorReportes();
        private ExportadorReportes exportador = new ExportadorReportes();
        private CN_Sucursal cnSucursal = new CN_Sucursal();
        private DataSet dsReporteActual = null;

        private ComboBox cmbSucursal;
        private TextBox txtCategoria;
        private NumericUpDown nudUmbral;
        private Button btnGenerar;
        private Button btnExportarPDF;
        private Button btnExportarExcel;
        private TabControl tabControl;
        private DataGridView dgvResumen;
        private DataGridView dgvMaterialesStockBajo;
        private DataGridView dgvInventarioPorCategoria;

        public FrmDashboardInventario()
        {
            InitializeComponent();
            this.Text = "Dashboard - Inventario";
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

            TabPage tabMaterialesStockBajo = new TabPage("Materiales Stock Bajo");
            dgvMaterialesStockBajo = new DataGridView();
            dgvMaterialesStockBajo.Dock = DockStyle.Fill;
            dgvMaterialesStockBajo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMaterialesStockBajo.ReadOnly = true;
            dgvMaterialesStockBajo.AllowUserToAddRows = false;
            tabMaterialesStockBajo.Controls.Add(dgvMaterialesStockBajo);

            TabPage tabInventarioPorCategoria = new TabPage("Inventario por Categoría");
            dgvInventarioPorCategoria = new DataGridView();
            dgvInventarioPorCategoria.Dock = DockStyle.Fill;
            dgvInventarioPorCategoria.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvInventarioPorCategoria.ReadOnly = true;
            dgvInventarioPorCategoria.AllowUserToAddRows = false;
            tabInventarioPorCategoria.Controls.Add(dgvInventarioPorCategoria);

            tabControl.TabPages.Add(tabResumen);
            tabControl.TabPages.Add(tabMaterialesStockBajo);
            tabControl.TabPages.Add(tabInventarioPorCategoria);

            Panel pnlControles = new Panel();
            pnlControles.Dock = DockStyle.Top;
            pnlControles.Height = 120;
            pnlControles.BackColor = Color.FromArgb(240, 240, 240);
            pnlControles.Padding = new Padding(20);

            Label lblSucursal = new Label { Text = "Sucursal (Opcional):", Location = new Point(20, 20), AutoSize = true, Font = new Font("Segoe UI", 10) };
            cmbSucursal = new ComboBox { Location = new Point(20, 45), Size = new Size(250, 25), Font = new Font("Segoe UI", 10), DropDownStyle = ComboBoxStyle.DropDownList };

            Label lblCategoria = new Label { Text = "Categoría (Opcional):", Location = new Point(290, 20), AutoSize = true, Font = new Font("Segoe UI", 10) };
            txtCategoria = new TextBox { Location = new Point(290, 45), Size = new Size(200, 25), Font = new Font("Segoe UI", 10) };

            Label lblUmbral = new Label { Text = "Umbral de Stock:", Location = new Point(510, 20), AutoSize = true, Font = new Font("Segoe UI", 10) };
            nudUmbral = new NumericUpDown { Location = new Point(510, 45), Size = new Size(150, 25), Font = new Font("Segoe UI", 10), Minimum = 0, Maximum = 999999, Value = 10 };

            btnGenerar = new Button { Text = "Generar Dashboard", Location = new Point(680, 20), Size = new Size(130, 35), 
                BackColor = Color.FromArgb(0, 102, 204), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10) };
            btnGenerar.FlatAppearance.BorderSize = 0;
            btnGenerar.Click += BtnGenerar_Click;

            btnExportarPDF = new Button { Text = "Exportar PDF", Location = new Point(680, 60), Size = new Size(130, 30), 
                BackColor = Color.FromArgb(220, 53, 69), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9), Enabled = false };
            btnExportarPDF.FlatAppearance.BorderSize = 0;
            btnExportarPDF.Click += BtnExportarPDF_Click;

            btnExportarExcel = new Button { Text = "Exportar Excel", Location = new Point(820, 60), Size = new Size(130, 30), 
                BackColor = Color.FromArgb(40, 167, 69), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9), Enabled = false };
            btnExportarExcel.FlatAppearance.BorderSize = 0;
            btnExportarExcel.Click += BtnExportarExcel_Click;

            pnlControles.Controls.AddRange(new Control[] { lblSucursal, cmbSucursal, lblCategoria, txtCategoria, 
                lblUmbral, nudUmbral, btnGenerar, btnExportarPDF, btnExportarExcel });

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
                int? codSucursal = null;
                if (cmbSucursal.SelectedIndex > 0)
                {
                    codSucursal = Convert.ToInt32(cmbSucursal.SelectedValue);
                }

                string categoria = string.IsNullOrWhiteSpace(txtCategoria.Text) ? null : txtCategoria.Text.Trim();
                int umbral = (int)nudUmbral.Value;

                DataSet ds = generadorReportes.GenerarDashboardInventario(codSucursal, categoria, umbral);
                dsReporteActual = ds;

                if (ds.Tables.Contains("Resumen"))
                    dgvResumen.DataSource = ds.Tables["Resumen"];
                if (ds.Tables.Contains("MaterialesStockBajo"))
                    dgvMaterialesStockBajo.DataSource = ds.Tables["MaterialesStockBajo"];
                if (ds.Tables.Contains("InventarioPorCategoria"))
                    dgvInventarioPorCategoria.DataSource = ds.Tables["InventarioPorCategoria"];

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
                case 1: nombreTabla = "MaterialesStockBajo"; break;
                case 2: nombreTabla = "InventarioPorCategoria"; break;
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
                string rutaArchivo = exportador.ExportarAPDF(dt, $"Dashboard Inventario - {nombreTabla}", $"DashboardInventario_{nombreTabla}");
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
                string rutaArchivo = exportador.ExportarAExcel(dt, $"Dashboard Inventario - {nombreTabla}", $"DashboardInventario_{nombreTabla}");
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

