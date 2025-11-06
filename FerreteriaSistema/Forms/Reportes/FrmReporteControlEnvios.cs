using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using CapaPresentacion.Reportes;

namespace CapaPresentacion.Forms.Reportes
{
    /// <summary>
    /// Formulario para mostrar el reporte de Control de Envíos
    /// </summary>
    public partial class FrmReporteControlEnvios : Form
    {
        private GeneradorReportes generadorReportes = new GeneradorReportes();
        private ExportadorReportes exportador = new ExportadorReportes();
        private DataTable dtReporteActual = null;

        private DateTimePicker dtpFechaInicio;
        private DateTimePicker dtpFechaFin;
        private ComboBox cmbEstado;
        private Button btnGenerar;
        private Button btnExportarPDF;
        private Button btnExportarExcel;
        private DataGridView dgvReporte;

        public FrmReporteControlEnvios()
        {
            InitializeComponent();
            this.Text = "Reporte - Control de Envíos";
            this.StartPosition = FormStartPosition.CenterParent;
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

            Label lblEstado = new Label { Text = "Estado (Opcional):", Location = new Point(460, 20), AutoSize = true, Font = new Font("Segoe UI", 10) };
            cmbEstado = new ComboBox { Location = new Point(460, 45), Size = new Size(200, 25), Font = new Font("Segoe UI", 10), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbEstado.Items.Add("Todos");
            cmbEstado.Items.AddRange(new string[] { "Pendiente", "En Tránsito", "En Ruta", "Entregado", "Cancelado" });
            cmbEstado.SelectedIndex = 0;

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

            pnlControles.Controls.AddRange(new Control[] { lblFechaInicio, dtpFechaInicio, lblFechaFin, dtpFechaFin, 
                lblEstado, cmbEstado, btnGenerar, btnExportarPDF, btnExportarExcel });

            Panel pnlDatos = new Panel { Dock = DockStyle.Fill };
            pnlDatos.Controls.Add(dgvReporte);

            pnlPrincipal.Controls.Add(pnlDatos);
            pnlPrincipal.Controls.Add(pnlControles);
            this.Controls.Add(pnlPrincipal);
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

                string estado = null;
                if (cmbEstado.SelectedIndex > 0)
                {
                    estado = cmbEstado.SelectedItem.ToString();
                }

                DataTable dt = generadorReportes.GenerarReporteControlEnvios(fechaInicio, fechaFin, estado);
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

                string rutaArchivo = exportador.ExportarAPDF(dtReporteActual, "Control de Envíos", "ControlEnvios");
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

                string rutaArchivo = exportador.ExportarAExcel(dtReporteActual, "Control de Envíos", "ControlEnvios");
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

