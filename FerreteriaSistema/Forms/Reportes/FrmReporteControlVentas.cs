using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using CapaPresentacion.Reportes;
using CapaNegocio;

namespace CapaPresentacion.Forms.Reportes
{
    /// <summary>
    /// Formulario para mostrar el reporte de Control de Ventas
    /// </summary>
    public partial class FrmReporteControlVentas : Form
    {
        private GeneradorReportes generadorReportes = new GeneradorReportes();
        private ExportadorReportes exportador = new ExportadorReportes();
        private CN_Sucursal cnSucursal = new CN_Sucursal();
        private DataTable dtReporteActual = null;

        private DateTimePicker dtpFechaInicio;
        private DateTimePicker dtpFechaFin;
        private ComboBox cmbSucursal;
        private Button btnGenerar;
        private Button btnExportarPDF;
        private Button btnExportarExcel;
        private DataGridView dgvReporte;

        public FrmReporteControlVentas()
        {
            InitializeComponent();
            this.Text = "Reporte - Control de Ventas";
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

            Label lblFechaInicio = new Label { Text = "Fecha Inicio:", Location = new Point(20, 20), AutoSize = true, Font = new Font("Segoe UI", 10) };
            dtpFechaInicio = new DateTimePicker { Location = new Point(20, 45), Size = new Size(200, 25), Font = new Font("Segoe UI", 10), Format = DateTimePickerFormat.Short, Value = DateTime.Now.AddDays(-30) };

            Label lblFechaFin = new Label { Text = "Fecha Fin:", Location = new Point(240, 20), AutoSize = true, Font = new Font("Segoe UI", 10) };
            dtpFechaFin = new DateTimePicker { Location = new Point(240, 45), Size = new Size(200, 25), Font = new Font("Segoe UI", 10), Format = DateTimePickerFormat.Short, Value = DateTime.Now };

            Label lblSucursal = new Label { Text = "Sucursal (Opcional):", Location = new Point(460, 20), AutoSize = true, Font = new Font("Segoe UI", 10) };
            cmbSucursal = new ComboBox { Location = new Point(460, 45), Size = new Size(250, 25), Font = new Font("Segoe UI", 10), DropDownStyle = ComboBoxStyle.DropDownList };

            btnGenerar = new Button { Text = "Generar Reporte", Location = new Point(730, 20), Size = new Size(130, 35), 
                BackColor = Color.FromArgb(0, 102, 204), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10) };
            btnGenerar.FlatAppearance.BorderSize = 0;
            btnGenerar.Click += BtnGenerar_Click;

            btnExportarPDF = new Button { Text = "Exportar PDF", Location = new Point(730, 60), Size = new Size(130, 30), 
                BackColor = Color.FromArgb(220, 53, 69), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9), Enabled = false };
            btnExportarPDF.FlatAppearance.BorderSize = 0;
            btnExportarPDF.Click += BtnExportarPDF_Click;

            btnExportarExcel = new Button { Text = "Exportar Excel", Location = new Point(870, 60), Size = new Size(130, 30), 
                BackColor = Color.FromArgb(40, 167, 69), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9), Enabled = false };
            btnExportarExcel.FlatAppearance.BorderSize = 0;
            btnExportarExcel.Click += BtnExportarExcel_Click;

            pnlControles.Controls.AddRange(new Control[] { lblFechaInicio, dtpFechaInicio, lblFechaFin, dtpFechaFin, 
                lblSucursal, cmbSucursal, btnGenerar, btnExportarPDF, btnExportarExcel });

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
                DateTime fechaInicio = dtpFechaInicio.Value.Date;
                DateTime fechaFin = dtpFechaFin.Value.Date;

                if (fechaInicio > fechaFin)
                {
                    MessageBox.Show("La fecha de inicio no puede ser mayor a la fecha fin.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int? codSucursal = null;
                if (cmbSucursal.SelectedIndex > 0)
                {
                    codSucursal = Convert.ToInt32(cmbSucursal.SelectedValue);
                }

                DataTable dt = generadorReportes.GenerarReporteControlVentas(fechaInicio, fechaFin, codSucursal);
                dtReporteActual = dt;
                dgvReporte.DataSource = dt;

                // Habilitar botones de exportación si hay datos
                btnExportarPDF.Enabled = dt.Rows.Count > 0;
                btnExportarExcel.Enabled = dt.Rows.Count > 0;

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("No se encontraron datos para el rango de fechas seleccionado.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

                string rutaArchivo = exportador.ExportarAPDF(dtReporteActual, "Control de Ventas", "ControlVentas");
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

                string rutaArchivo = exportador.ExportarAExcel(dtReporteActual, "Control de Ventas", "ControlVentas");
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

