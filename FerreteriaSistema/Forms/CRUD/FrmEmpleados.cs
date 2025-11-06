using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using CapaNegocio;
using CapaEntidades;

namespace CapaPresentacion.Forms.CRUD
{
    /// <summary>
    /// Formulario CRUD para la gestión de Empleados
    /// Incluye lógica de asignación automática de salario según cargo
    /// </summary>
    public partial class FrmEmpleados : Form
    {
        private CN_Empleado cnEmpleado = new CN_Empleado();
        private bool modoEdicion = false;
        private int codEmpleadoSeleccionado = 0;

        private TextBox txtNombres;
        private TextBox txtTelefono;
        private TextBox txtCorreo;
        private ComboBox cmbCargo;
        private NumericUpDown nudSalarioBase;
        private DateTimePicker dtpFechaIngreso;
        private CheckBox chkEstado;
        private DataGridView dgvEmpleados;
        private Button btnGuardar;
        private Button btnEditar;
        private Button btnEliminar;

        public FrmEmpleados()
        {
            InitializeComponent();
            this.Text = "Gestión de Empleados";
            this.StartPosition = FormStartPosition.CenterParent;
            CargarDatos();
        }

        private void InitializeComponent()
        {
            Panel pnlPrincipal = new Panel();
            pnlPrincipal.Dock = DockStyle.Fill;
            pnlPrincipal.BackColor = Color.White;

            dgvEmpleados = new DataGridView();
            dgvEmpleados.Name = "dgvEmpleados";
            dgvEmpleados.Dock = DockStyle.Fill;
            dgvEmpleados.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEmpleados.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEmpleados.ReadOnly = true;
            dgvEmpleados.AllowUserToAddRows = false;
            dgvEmpleados.BackgroundColor = Color.White;
            dgvEmpleados.BorderStyle = BorderStyle.None;
            dgvEmpleados.CellClick += DgvEmpleados_CellClick;

            Panel pnlControles = new Panel();
            pnlControles.Dock = DockStyle.Top;
            pnlControles.Height = 350;
            pnlControles.BackColor = Color.FromArgb(240, 240, 240);
            pnlControles.Padding = new Padding(20);

            Label lblNombres = new Label { Text = "Nombres:", Location = new Point(20, 20), AutoSize = true, Font = new Font("Segoe UI", 10) };
            txtNombres = new TextBox { Location = new Point(20, 45), Size = new Size(300, 25), Font = new Font("Segoe UI", 10) };

            Label lblTelefono = new Label { Text = "Teléfono:", Location = new Point(20, 80), AutoSize = true, Font = new Font("Segoe UI", 10) };
            txtTelefono = new TextBox { Location = new Point(20, 105), Size = new Size(200, 25), Font = new Font("Segoe UI", 10) };

            Label lblCorreo = new Label { Text = "Correo:", Location = new Point(240, 80), AutoSize = true, Font = new Font("Segoe UI", 10) };
            txtCorreo = new TextBox { Location = new Point(240, 105), Size = new Size(250, 25), Font = new Font("Segoe UI", 10) };

            Label lblCargo = new Label { Text = "Cargo:", Location = new Point(20, 140), AutoSize = true, Font = new Font("Segoe UI", 10) };
            cmbCargo = new ComboBox { Location = new Point(20, 165), Size = new Size(200, 25), Font = new Font("Segoe UI", 10), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbCargo.Items.AddRange(new string[] { "Gerente", "Vendedor", "Inventarista", "Cajero", "Supervisor", "Almacenista" });
            cmbCargo.SelectedIndexChanged += CmbCargo_SelectedIndexChanged;

            Label lblSalarioBase = new Label { Text = "Salario Base:", Location = new Point(240, 140), AutoSize = true, Font = new Font("Segoe UI", 10) };
            nudSalarioBase = new NumericUpDown { Location = new Point(240, 165), Size = new Size(150, 25), Font = new Font("Segoe UI", 10), 
                DecimalPlaces = 2, Minimum = 0, Maximum = 999999, Value = 0 };

            Label lblFechaIngreso = new Label { Text = "Fecha de Ingreso:", Location = new Point(20, 200), AutoSize = true, Font = new Font("Segoe UI", 10) };
            dtpFechaIngreso = new DateTimePicker { Location = new Point(20, 225), Size = new Size(200, 25), Font = new Font("Segoe UI", 10), 
                Format = DateTimePickerFormat.Short };

            chkEstado = new CheckBox { Text = "Activo", Location = new Point(240, 225), Checked = true, Font = new Font("Segoe UI", 10) };

            Button btnNuevo = new Button { Text = "Nuevo", Location = new Point(450, 265), Size = new Size(90, 35), 
                BackColor = Color.FromArgb(0, 153, 0), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnNuevo.FlatAppearance.BorderSize = 0;
            btnNuevo.Click += (s, e) => { LimpiarCampos(); modoEdicion = false; txtNombres.Focus(); };

            btnGuardar = new Button { Text = "Guardar", Location = new Point(550, 265), Size = new Size(90, 35), 
                BackColor = Color.FromArgb(0, 102, 204), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.Click += BtnGuardar_Click;

            btnEditar = new Button { Text = "Editar", Location = new Point(650, 265), Size = new Size(90, 35), 
                BackColor = Color.FromArgb(255, 153, 0), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnEditar.FlatAppearance.BorderSize = 0;
            btnEditar.Click += BtnEditar_Click;

            btnEliminar = new Button { Text = "Eliminar", Location = new Point(750, 265), Size = new Size(90, 35), 
                BackColor = Color.FromArgb(204, 0, 0), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnEliminar.FlatAppearance.BorderSize = 0;
            btnEliminar.Click += BtnEliminar_Click;

            Button btnCancelar = new Button { Text = "Cancelar", Location = new Point(850, 265), Size = new Size(90, 35), 
                BackColor = Color.Gray, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.Click += (s, e) => { LimpiarCampos(); modoEdicion = false; };

            pnlControles.Controls.AddRange(new Control[] { lblNombres, txtNombres, lblTelefono, txtTelefono, lblCorreo, txtCorreo, 
                lblCargo, cmbCargo, lblSalarioBase, nudSalarioBase, lblFechaIngreso, dtpFechaIngreso, chkEstado, 
                btnNuevo, btnGuardar, btnEditar, btnEliminar, btnCancelar });

            Panel pnlDatos = new Panel { Dock = DockStyle.Fill };
            pnlDatos.Controls.Add(dgvEmpleados);

            pnlPrincipal.Controls.Add(pnlDatos);
            pnlPrincipal.Controls.Add(pnlControles);
            this.Controls.Add(pnlPrincipal);
        }

        private void CmbCargo_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Asignar salario automáticamente cuando se selecciona un cargo
            if (cmbCargo.SelectedItem != null && !modoEdicion)
            {
                try
                {
                    decimal salario = cnEmpleado.AsignarSalarioPorCargo(cmbCargo.SelectedItem.ToString());
                    nudSalarioBase.Value = salario;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al asignar salario: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void CargarDatos()
        {
            try
            {
                DataTable dt = cnEmpleado.Listar();
                dgvEmpleados.DataSource = dt;
                dgvEmpleados.Columns["Cod_Empleado"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvEmpleados_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvEmpleados.Rows[e.RowIndex];
                codEmpleadoSeleccionado = Convert.ToInt32(fila.Cells["Cod_Empleado"].Value);
                txtNombres.Text = fila.Cells["Nombres"].Value.ToString();
                txtTelefono.Text = fila.Cells["Telefono"].Value?.ToString() ?? "";
                txtCorreo.Text = fila.Cells["Correo"].Value?.ToString() ?? "";
                
                string cargo = fila.Cells["Cargo"].Value?.ToString() ?? "";
                int index = cmbCargo.Items.IndexOf(cargo);
                if (index >= 0) cmbCargo.SelectedIndex = index;
                
                nudSalarioBase.Value = Convert.ToDecimal(fila.Cells["Salario_Base"].Value);
                dtpFechaIngreso.Value = Convert.ToDateTime(fila.Cells["Fecha_Ingreso"].Value);
                chkEstado.Checked = Convert.ToBoolean(fila.Cells["Estado"].Value);
            }
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (ValidarDatos())
                {
                    EEmpleado empleado = new EEmpleado();
                    empleado.Nombres = txtNombres.Text.Trim();
                    empleado.Telefono = txtTelefono.Text.Trim();
                    empleado.Correo = txtCorreo.Text.Trim();
                    empleado.Cargo = cmbCargo.SelectedItem?.ToString() ?? "";
                    empleado.Salario_Base = nudSalarioBase.Value;
                    empleado.Fecha_Ingreso = dtpFechaIngreso.Value.Date;
                    empleado.Estado = chkEstado.Checked;
                    empleado.Usuario_Auditoria = SesionUsuario.UsuarioActual?.Nombre_Usuario ?? "Sistema";

                    bool resultado = false;
                    if (modoEdicion)
                    {
                        empleado.Cod_Empleado = codEmpleadoSeleccionado;
                        resultado = cnEmpleado.Actualizar(empleado);
                    }
                    else
                    {
                        // Si el salario es 0, se asignará automáticamente en la capa de negocio
                        if (empleado.Salario_Base == 0)
                        {
                            empleado.Salario_Base = cnEmpleado.AsignarSalarioPorCargo(empleado.Cargo);
                            nudSalarioBase.Value = empleado.Salario_Base;
                        }
                        resultado = cnEmpleado.Insertar(empleado);
                    }

                    if (resultado)
                    {
                        MessageBox.Show("Empleado guardado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            if (codEmpleadoSeleccionado > 0)
            {
                modoEdicion = true;
                txtNombres.Focus();
            }
            else
            {
                MessageBox.Show("Debe seleccionar un empleado para editar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (codEmpleadoSeleccionado > 0)
            {
                if (MessageBox.Show("¿Está seguro de eliminar este empleado?", "Confirmar Eliminación", 
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        if (cnEmpleado.Eliminar(codEmpleadoSeleccionado))
                        {
                            MessageBox.Show("Empleado eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                MessageBox.Show("Debe seleccionar un empleado para eliminar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LimpiarCampos()
        {
            codEmpleadoSeleccionado = 0;
            txtNombres.Clear();
            txtTelefono.Clear();
            txtCorreo.Clear();
            cmbCargo.SelectedIndex = -1;
            nudSalarioBase.Value = 0;
            dtpFechaIngreso.Value = DateTime.Now;
            chkEstado.Checked = true;
        }

        private bool ValidarDatos()
        {
            if (string.IsNullOrWhiteSpace(txtNombres.Text))
            {
                MessageBox.Show("Debe ingresar el nombre del empleado.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombres.Focus();
                return false;
            }

            if (cmbCargo.SelectedIndex < 0)
            {
                MessageBox.Show("Debe seleccionar un cargo.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbCargo.Focus();
                return false;
            }

            return true;
        }
    }
}
