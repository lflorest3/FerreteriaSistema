using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using CapaPresentacion.Reportes;
using CapaNegocio;

namespace CapaPresentacion.Forms.Reportes
{
    /// <summary>
    /// Formulario para mostrar el reporte de Control de Inventario
    /// </summary>
    public partial class FrmReporteControlInventario : Form
    {
        private GeneradorReportes generadorReportes = new GeneradorReportes();
        private ExportadorReportes exportador = new ExportadorReportes();
        private CN_Sucursal cnSucursal = new CN_Sucursal();
        private DataTable dtReporteActual = null;

        private ComboBox cmbSucursal;
        private TextBox txtCategoria;
        private NumericUpDown nudStockMinimo;
        private Button btnGenerar;
        private Button btnExportarPDF;
        private Button btnExportarExcel;
        private DataGridView dgvReporte;

        public FrmReporteControlInventario()
        {
            InitializeComponent();
            this.Text = "Reporte - Control de Inventario";
            this.StartPosition = FormStartPosition.CenterParent;
            CargarSucursales();
        }

        private void InitializeComponent()
        {
            Panel pnlPrincipal = new Panel();
            pnlPrincipal.Dock = DockStyle.Fill;
            pnlPrincipal.BackColor = Color.White;

            dgvReporte = new DataGridView();
            dgvReporte.Name = "dgvReporte";
            dgvReporte.Dock = DockStyle.Fill;
            dgvReporte.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReporte.ReadOnly = true;
            dgvReporte.AllowUserToAddRows = false;
            dgvReporte.BackgroundColor = Color.White;

            Panel pnlControles = new Panel();
            pnlControles.Dock = DockStyle.Top;
            pnlControles.Height = 120;
            pnlControles.BackColor = Color.FromArgb(240, 240, 240);
            pnlControles.Padding = new Padding(20);

            Label lblSucursal = new Label { Text = "Sucursal (Opcional):", Location = new Point(20, 20), AutoSize = true, Font = new Font("Segoe UI", 10) };
            cmbSucursal = new ComboBox { Location = new Point(20, 45), Size = new Size(250, 25), Font = new Font("Segoe UI", 10), DropDownStyle = ComboBoxStyle.DropDownList };

            Label lblCategoria = new Label { Text = "Categoría (Opcional):", Location = new Point(290, 20), AutoSize = true, Font = new Font("Segoe UI", 10) };
            txtCategoria = new TextBox { Location = new Point(290, 45), Size = new Size(200, 25), Font = new Font("Segoe UI", 10) };

            Label lblStockMinimo = new Label { Text = "Stock Mínimo (Opcional):", Location = new Point(510, 20), AutoSize = true, Font = new Font("Segoe UI", 10) };
            nudStockMinimo = new NumericUpDown { Location = new Point(510, 45), Size = new Size(150, 25), Font = new Font("Segoe UI", 10), Minimum = 0, Maximum = 999999 };

            btnGenerar = new Button { Text = "Generar Reporte", Location = new Point(680, 20), Size = new Size(130, 35), 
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
                lblStockMinimo, nudStockMinimo, btnGenerar, btnExportarPDF, btnExportarExcel });

            Panel pnlDatos = new Panel { Dock = DockStyle.Fill };
            pnlDatos.Controls.Add(dgvReporte);

            pnlPrincipal.Controls.Add(pnlDatos);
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
                
                // Agregar opción "Todas"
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
                int? stockMinimo = nudStockMinimo.Value > 0 ? (int?)nudStockMinimo.Value : null;

                DataTable dt = generadorReportes.GenerarReporteControlInventario(codSucursal, categoria, stockMinimo);
                dtReporteActual = dt;
                dgvReporte.DataSource = dt;

                // Habilitar botones de exportación si hay datos
                btnExportarPDF.Enabled = dt.Rows.Count > 0;
                btnExportarExcel.Enabled = dt.Rows.Count > 0;

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("No se encontraron datos para los criterios seleccionados.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al generar reporte: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnExportarPDF_Click(object sender, EventArgs e)
        {
            try
            {
                if (dtReporteActual == null || dtReporteActual.Rows.Count == 0)
                {
                    MessageBox.Show("No hay datos para exportar. Por favor genere el reporte primero.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string rutaArchivo = exportador.ExportarAPDF(dtReporteActual, "Control de Inventario", "ControlInventario");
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
                if (dtReporteActual == null || dtReporteActual.Rows.Count == 0)
                {
                    MessageBox.Show("No hay datos para exportar. Por favor genere el reporte primero.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string rutaArchivo = exportador.ExportarAExcel(dtReporteActual, "Control de Inventario", "ControlInventario");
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

