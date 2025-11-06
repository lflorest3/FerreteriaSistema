using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using CapaNegocio;
using CapaEntidades;
using CapaDatos;

namespace CapaPresentacion.Forms.CRUD
{
    /// <summary>
    /// Formulario CRUD para la gestión de Pagos de Empleados
    /// Incluye cálculos automáticos de salario, horas extras y pago total
    /// </summary>
    public partial class FrmPagosEmpleados : Form
    {
        private CN_PagoEmpleado cnPagoEmpleado = new CN_PagoEmpleado();
        private CN_Empleado cnEmpleado = new CN_Empleado();
        private bool modoEdicion = false;
        private int codPagoEmpleadoSeleccionado = 0;
        private bool cargandoComboBox = false;

        private ComboBox cmbEmpleado;
        private NumericUpDown nudAnio;
        private NumericUpDown nudMes;
        private DateTimePicker dtpFecha;
        private NumericUpDown nudSalarioBase;
        private NumericUpDown nudCantidadHoras;
        private NumericUpDown nudHorasExtras;
        private NumericUpDown nudBonos;
        private NumericUpDown nudDescuentos;
        private Label lblPagoTotal;
        private CheckBox chkEstado;
        private DataGridView dgvPagosEmpleados;
        private Button btnGuardar;
        private Button btnEditar;
        private Button btnEliminar;

        public FrmPagosEmpleados()
        {
            InitializeComponent();
            this.Text = "Gestión de Pagos de Empleados";
            this.StartPosition = FormStartPosition.CenterParent;
            CargarComboBoxes();
            CargarDatos();
        }

        private void InitializeComponent()
        {
            Panel pnlPrincipal = new Panel();
            pnlPrincipal.Dock = DockStyle.Fill;
            pnlPrincipal.BackColor = Color.White;

            dgvPagosEmpleados = new DataGridView();
            dgvPagosEmpleados.Name = "dgvPagosEmpleados";
            dgvPagosEmpleados.Dock = DockStyle.Fill;
            dgvPagosEmpleados.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPagosEmpleados.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPagosEmpleados.ReadOnly = true;
            dgvPagosEmpleados.AllowUserToAddRows = false;
            dgvPagosEmpleados.BackgroundColor = Color.White;
            dgvPagosEmpleados.BorderStyle = BorderStyle.None;
            dgvPagosEmpleados.CellClick += DgvPagosEmpleados_CellClick;

            Panel pnlControles = new Panel();
            pnlControles.Dock = DockStyle.Top;
            pnlControles.Height = 450;
            pnlControles.BackColor = Color.FromArgb(240, 240, 240);
            pnlControles.Padding = new Padding(20);

            Label lblEmpleado = new Label { Text = "Empleado:", Location = new Point(20, 20), AutoSize = true, Font = new Font("Segoe UI", 10) };
            cmbEmpleado = new ComboBox { Location = new Point(20, 45), Size = new Size(300, 25), Font = new Font("Segoe UI", 10), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbEmpleado.SelectedIndexChanged += CmbEmpleado_SelectedIndexChanged;

            Label lblAnio = new Label { Text = "Año:", Location = new Point(340, 20), AutoSize = true, Font = new Font("Segoe UI", 10) };
            nudAnio = new NumericUpDown { Location = new Point(340, 45), Size = new Size(100, 25), Font = new Font("Segoe UI", 10), 
                Minimum = 2000, Maximum = 2100, Value = DateTime.Now.Year };

            Label lblMes = new Label { Text = "Mes:", Location = new Point(460, 20), AutoSize = true, Font = new Font("Segoe UI", 10) };
            nudMes = new NumericUpDown { Location = new Point(460, 45), Size = new Size(100, 25), Font = new Font("Segoe UI", 10), 
                Minimum = 1, Maximum = 12, Value = DateTime.Now.Month };

            Label lblFecha = new Label { Text = "Fecha de Pago:", Location = new Point(20, 80), AutoSize = true, Font = new Font("Segoe UI", 10) };
            dtpFecha = new DateTimePicker { Location = new Point(20, 105), Size = new Size(200, 25), Font = new Font("Segoe UI", 10), Format = DateTimePickerFormat.Short };

            Label lblSalarioBase = new Label { Text = "Salario Base:", Location = new Point(240, 80), AutoSize = true, Font = new Font("Segoe UI", 10) };
            nudSalarioBase = new NumericUpDown { Location = new Point(240, 105), Size = new Size(150, 25), Font = new Font("Segoe UI", 10), 
                DecimalPlaces = 2, Minimum = 0, Maximum = 999999, Value = 0, ReadOnly = true, BackColor = Color.FromArgb(240, 240, 240) };
            Label lblSalarioInfo = new Label { Text = "(Se obtiene automáticamente del empleado)", Location = new Point(400, 105), 
                AutoSize = true, Font = new Font("Segoe UI", 8), ForeColor = Color.Gray };

            Label lblCantidadHoras = new Label { Text = "Cantidad de Horas Extras:", Location = new Point(20, 140), AutoSize = true, Font = new Font("Segoe UI", 10) };
            nudCantidadHoras = new NumericUpDown { Location = new Point(20, 165), Size = new Size(150, 25), Font = new Font("Segoe UI", 10), 
                Minimum = 0, Maximum = 999, Value = 0 };
            nudCantidadHoras.ValueChanged += NudCantidadHoras_ValueChanged;

            Label lblHorasExtras = new Label { Text = "Horas Extras (Q15/hora):", Location = new Point(190, 140), AutoSize = true, Font = new Font("Segoe UI", 10) };
            nudHorasExtras = new NumericUpDown { Location = new Point(190, 165), Size = new Size(150, 25), Font = new Font("Segoe UI", 10), 
                DecimalPlaces = 2, Minimum = 0, Maximum = 999999, Value = 0, ReadOnly = true, BackColor = Color.FromArgb(240, 240, 240) };

            Label lblBonos = new Label { Text = "Bonos:", Location = new Point(20, 200), AutoSize = true, Font = new Font("Segoe UI", 10) };
            nudBonos = new NumericUpDown { Location = new Point(20, 225), Size = new Size(150, 25), Font = new Font("Segoe UI", 10), 
                DecimalPlaces = 2, Minimum = 0, Maximum = 999999, Value = 0 };
            nudBonos.ValueChanged += CalcularPagoTotal;

            Label lblDescuentos = new Label { Text = "Descuentos:", Location = new Point(190, 200), AutoSize = true, Font = new Font("Segoe UI", 10) };
            nudDescuentos = new NumericUpDown { Location = new Point(190, 225), Size = new Size(150, 25), Font = new Font("Segoe UI", 10), 
                DecimalPlaces = 2, Minimum = 0, Maximum = 999999, Value = 0 };
            nudDescuentos.ValueChanged += CalcularPagoTotal;

            Label lblPagoTotalLabel = new Label { Text = "Pago Total:", Location = new Point(20, 260), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            lblPagoTotal = new Label { Text = "Q0.00", Location = new Point(20, 285), AutoSize = true, Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = Color.FromArgb(0, 102, 204) };

            chkEstado = new CheckBox { Text = "Activo", Location = new Point(20, 315), Checked = true, Font = new Font("Segoe UI", 10) };

            Button btnNuevo = new Button { Text = "Nuevo", Location = new Point(450, 365), Size = new Size(90, 35), 
                BackColor = Color.FromArgb(0, 153, 0), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnNuevo.FlatAppearance.BorderSize = 0;
            btnNuevo.Click += (s, e) => { LimpiarCampos(); modoEdicion = false; cmbEmpleado.Focus(); };

            btnGuardar = new Button { Text = "Guardar", Location = new Point(550, 365), Size = new Size(90, 35), 
                BackColor = Color.FromArgb(0, 102, 204), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.Click += BtnGuardar_Click;

            btnEditar = new Button { Text = "Editar", Location = new Point(650, 365), Size = new Size(90, 35), 
                BackColor = Color.FromArgb(255, 153, 0), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnEditar.FlatAppearance.BorderSize = 0;
            btnEditar.Click += BtnEditar_Click;

            btnEliminar = new Button { Text = "Eliminar", Location = new Point(750, 365), Size = new Size(90, 35), 
                BackColor = Color.FromArgb(204, 0, 0), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnEliminar.FlatAppearance.BorderSize = 0;
            btnEliminar.Click += BtnEliminar_Click;

            Button btnCancelar = new Button { Text = "Cancelar", Location = new Point(850, 365), Size = new Size(90, 35), 
                BackColor = Color.Gray, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.Click += (s, e) => { LimpiarCampos(); modoEdicion = false; };

            pnlControles.Controls.AddRange(new Control[] { lblEmpleado, cmbEmpleado, lblAnio, nudAnio, lblMes, nudMes, 
                lblFecha, dtpFecha, lblSalarioBase, nudSalarioBase, lblSalarioInfo, lblCantidadHoras, nudCantidadHoras, 
                lblHorasExtras, nudHorasExtras, lblBonos, nudBonos, lblDescuentos, nudDescuentos, 
                lblPagoTotalLabel, lblPagoTotal, chkEstado, btnNuevo, btnGuardar, btnEditar, btnEliminar, btnCancelar });

            Panel pnlDatos = new Panel { Dock = DockStyle.Fill };
            pnlDatos.Controls.Add(dgvPagosEmpleados);

            pnlPrincipal.Controls.Add(pnlDatos);
            pnlPrincipal.Controls.Add(pnlControles);
            this.Controls.Add(pnlPrincipal);
        }

        private void CmbEmpleado_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Evitar ejecución durante la carga inicial del ComboBox
            if (cargandoComboBox || cmbEmpleado.SelectedIndex < 0 || modoEdicion)
                return;

            if (cmbEmpleado.SelectedValue != null)
            {
                try
                {
                    int codEmpleado = ObtenerValorComboBox(cmbEmpleado, "Cod_Empleado");
                    if (codEmpleado > 0)
                    {
                        decimal salarioBase = cnPagoEmpleado.ObtenerSalarioBase(codEmpleado);
                        nudSalarioBase.Value = salarioBase;
                        CalcularPagoTotal(null, null);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al obtener salario base: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void NudCantidadHoras_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                int cantidadHoras = (int)nudCantidadHoras.Value;
                decimal horasExtras = cnPagoEmpleado.CalcularHorasExtras(cantidadHoras);
                nudHorasExtras.Value = horasExtras;
                CalcularPagoTotal(null, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al calcular horas extras: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CalcularPagoTotal(object sender, EventArgs e)
        {
            try
            {
                decimal pagoTotal = cnPagoEmpleado.CalcularPagoTotal(
                    nudSalarioBase.Value,
                    nudHorasExtras.Value,
                    nudBonos.Value,
                    nudDescuentos.Value);
                lblPagoTotal.Text = $"Q{pagoTotal:N2}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al calcular pago total: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarComboBoxes()
        {
            try
            {
                cargandoComboBox = true; // Deshabilitar eventos durante la carga
                DataTable dtEmpleados = cnEmpleado.Listar();
                cmbEmpleado.DisplayMember = "Nombres";
                cmbEmpleado.ValueMember = "Cod_Empleado";
                cmbEmpleado.DataSource = dtEmpleados;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar empleados: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                cargandoComboBox = false; // Rehabilitar eventos después de la carga
            }
        }

        private void CargarDatos()
        {
            try
            {
                DataTable dt = cnPagoEmpleado.Listar();
                dgvPagosEmpleados.DataSource = dt;
                dgvPagosEmpleados.Columns["Cod_Pago_Empleado"].Visible = false;
                dgvPagosEmpleados.Columns["Cod_Empleado"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvPagosEmpleados_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvPagosEmpleados.Rows[e.RowIndex].DataBoundItem != null)
            {
                try
                {
                    DataGridViewRow fila = dgvPagosEmpleados.Rows[e.RowIndex];
                    codPagoEmpleadoSeleccionado = Convert.ToInt32(fila.Cells["Cod_Pago_Empleado"].Value);
                    
                    int codEmpleado = Convert.ToInt32(fila.Cells["Cod_Empleado"].Value);
                    SeleccionarValorComboBox(cmbEmpleado, "Cod_Empleado", codEmpleado);

                nudAnio.Value = Convert.ToInt32(fila.Cells["Año"].Value);
                nudMes.Value = Convert.ToInt32(fila.Cells["Mes"].Value);
                dtpFecha.Value = Convert.ToDateTime(fila.Cells["Fecha"].Value);
                nudSalarioBase.Value = Convert.ToDecimal(fila.Cells["Salario_Base"].Value);
                nudHorasExtras.Value = Convert.ToDecimal(fila.Cells["Horas_Extras"].Value);
                
                // Calcular cantidad de horas desde horas extras
                int cantidadHoras = (int)(nudHorasExtras.Value / 15);
                nudCantidadHoras.Value = cantidadHoras;
                
                nudBonos.Value = Convert.ToDecimal(fila.Cells["Bonos"].Value);
                nudDescuentos.Value = Convert.ToDecimal(fila.Cells["Descuentos"].Value);
                
                decimal pagoTotal = Convert.ToDecimal(fila.Cells["Pago_Total"].Value);
                lblPagoTotal.Text = $"Q{pagoTotal:N2}";
                
                chkEstado.Checked = Convert.ToBoolean(fila.Cells["Estado"].Value);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al cargar datos del pago seleccionado: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (ValidarDatos())
                {
                    EPagoEmpleado pago = new EPagoEmpleado();
                    pago.Cod_Empleado = ObtenerValorComboBox(cmbEmpleado, "Cod_Empleado");
                    pago.Año = (int)nudAnio.Value;
                    pago.Mes = (int)nudMes.Value;
                    pago.Fecha = dtpFecha.Value.Date;
                    pago.Salario_Base = nudSalarioBase.Value;
                    pago.Horas_Extras = nudHorasExtras.Value;
                    pago.Bonos = nudBonos.Value;
                    pago.Descuentos = nudDescuentos.Value;
                    pago.Pago_Total = Convert.ToDecimal(lblPagoTotal.Text.Replace("Q", "").Replace(",", ""));
                    pago.Estado = chkEstado.Checked;
                    pago.Usuario_Auditoria = SesionUsuario.UsuarioActual?.Nombre_Usuario ?? "Sistema";

                    bool resultado = false;
                    if (modoEdicion)
                    {
                        pago.Cod_Pago_Empleado = codPagoEmpleadoSeleccionado;
                        resultado = cnPagoEmpleado.Actualizar(pago);
                    }
                    else
                    {
                        resultado = cnPagoEmpleado.Insertar(pago);
                    }

                    if (resultado)
                    {
                        MessageBox.Show("Pago de empleado guardado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LimpiarCampos();
                        CargarDatos();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnEditar_Click(object sender, EventArgs e)
        {
            if (codPagoEmpleadoSeleccionado > 0)
            {
                modoEdicion = true;
                cmbEmpleado.Focus();
            }
            else
            {
                MessageBox.Show("Debe seleccionar un pago para editar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (codPagoEmpleadoSeleccionado > 0)
            {
                if (MessageBox.Show("¿Está seguro de eliminar este pago?", "Confirmar Eliminación", 
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        if (cnPagoEmpleado.Eliminar(codPagoEmpleadoSeleccionado))
                        {
                            MessageBox.Show("Pago eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LimpiarCampos();
                            CargarDatos();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error al eliminar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Debe seleccionar un pago para eliminar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LimpiarCampos()
        {
            codPagoEmpleadoSeleccionado = 0;
            cmbEmpleado.SelectedIndex = -1;
            nudAnio.Value = DateTime.Now.Year;
            nudMes.Value = DateTime.Now.Month;
            dtpFecha.Value = DateTime.Now;
            nudSalarioBase.Value = 0;
            nudCantidadHoras.Value = 0;
            nudHorasExtras.Value = 0;
            nudBonos.Value = 0;
            nudDescuentos.Value = 0;
            lblPagoTotal.Text = "Q0.00";
            chkEstado.Checked = true;
        }

        private bool ValidarDatos()
        {
            if (cmbEmpleado.SelectedIndex < 0)
            {
                MessageBox.Show("Debe seleccionar un empleado.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbEmpleado.Focus();
                return false;
            }

            return true;
        }

        /// <summary>
        /// Obtiene el valor de un ComboBox vinculado a DataTable de forma segura
        /// </summary>
        private int ObtenerValorComboBox(ComboBox comboBox, string nombreColumna)
        {
            if (comboBox.SelectedIndex < 0)
                return 0;

            if (comboBox.DataSource is DataTable dt)
            {
                DataRowView rowView = (DataRowView)comboBox.SelectedItem;
                return Convert.ToInt32(rowView[nombreColumna]);
            }
            else if (comboBox.SelectedValue != null)
            {
                return Convert.ToInt32(comboBox.SelectedValue);
            }

            return 0;
        }

        /// <summary>
        /// Selecciona un valor en un ComboBox vinculado a DataTable
        /// </summary>
        private void SeleccionarValorComboBox(ComboBox comboBox, string nombreColumna, int valor)
        {
            if (comboBox.DataSource is DataTable dt)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    if (Convert.ToInt32(dt.Rows[i][nombreColumna]) == valor)
                    {
                        comboBox.SelectedIndex = i;
                        return;
                    }
                }
            }
            else
            {
                comboBox.SelectedValue = valor;
            }
        }
    }
}
