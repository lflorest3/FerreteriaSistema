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
    /// Formulario CRUD para la gestión de Usuarios
    /// Incluye ComboBox de Empleados y Roles, encriptación de contraseñas
    /// </summary>
    public partial class FrmUsuarios : Form
    {
        private CN_Usuario cnUsuario = new CN_Usuario();
        private CN_Empleado cnEmpleado = new CN_Empleado();
        private CN_Rol cnRol = new CN_Rol();
        private bool modoEdicion = false;
        private int codUsuarioSeleccionado = 0;

        private ComboBox cmbEmpleado;
        private ComboBox cmbRol;
        private TextBox txtNombreUsuario;
        private TextBox txtClave;
        private CheckBox chkEstado;
        private DataGridView dgvUsuarios;
        private Button btnGuardar;
        private Button btnEditar;
        private Button btnEliminar;

        public FrmUsuarios()
        {
            InitializeComponent();
            this.Text = "Gestión de Usuarios";
            this.StartPosition = FormStartPosition.CenterParent;
            CargarComboBoxes();
            CargarDatos();
        }

        private void InitializeComponent()
        {
            Panel pnlPrincipal = new Panel();
            pnlPrincipal.Dock = DockStyle.Fill;
            pnlPrincipal.BackColor = Color.White;

            dgvUsuarios = new DataGridView();
            dgvUsuarios.Name = "dgvUsuarios";
            dgvUsuarios.Dock = DockStyle.Fill;
            dgvUsuarios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsuarios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsuarios.ReadOnly = true;
            dgvUsuarios.AllowUserToAddRows = false;
            dgvUsuarios.BackgroundColor = Color.White;
            dgvUsuarios.BorderStyle = BorderStyle.None;
            dgvUsuarios.CellClick += DgvUsuarios_CellClick;

            Panel pnlControles = new Panel();
            pnlControles.Dock = DockStyle.Top;
            pnlControles.Height = 300;
            pnlControles.BackColor = Color.FromArgb(240, 240, 240);
            pnlControles.Padding = new Padding(20);

            Label lblEmpleado = new Label { Text = "Empleado:", Location = new Point(20, 20), AutoSize = true, Font = new Font("Segoe UI", 10) };
            cmbEmpleado = new ComboBox { Location = new Point(20, 45), Size = new Size(300, 25), Font = new Font("Segoe UI", 10), DropDownStyle = ComboBoxStyle.DropDownList };

            Label lblRol = new Label { Text = "Rol:", Location = new Point(340, 20), AutoSize = true, Font = new Font("Segoe UI", 10) };
            cmbRol = new ComboBox { Location = new Point(340, 45), Size = new Size(200, 25), Font = new Font("Segoe UI", 10), DropDownStyle = ComboBoxStyle.DropDownList };

            Label lblNombreUsuario = new Label { Text = "Nombre de Usuario:", Location = new Point(20, 80), AutoSize = true, Font = new Font("Segoe UI", 10) };
            txtNombreUsuario = new TextBox { Location = new Point(20, 105), Size = new Size(250, 25), Font = new Font("Segoe UI", 10) };

            Label lblClave = new Label { Text = "Contraseña:", Location = new Point(290, 80), AutoSize = true, Font = new Font("Segoe UI", 10) };
            txtClave = new TextBox { Location = new Point(290, 105), Size = new Size(200, 25), Font = new Font("Segoe UI", 10), PasswordChar = '*' };
            Label lblClaveInfo = new Label { Text = "(Dejar vacío para mantener la actual en edición)", Location = new Point(290, 130), 
                AutoSize = true, Font = new Font("Segoe UI", 8), ForeColor = Color.Gray };

            chkEstado = new CheckBox { Text = "Activo", Location = new Point(20, 150), Checked = true, Font = new Font("Segoe UI", 10) };

            Button btnNuevo = new Button { Text = "Nuevo", Location = new Point(450, 200), Size = new Size(90, 35), 
                BackColor = Color.FromArgb(0, 153, 0), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnNuevo.FlatAppearance.BorderSize = 0;
            btnNuevo.Click += (s, e) => { LimpiarCampos(); modoEdicion = false; cmbEmpleado.Focus(); };

            btnGuardar = new Button { Text = "Guardar", Location = new Point(550, 200), Size = new Size(90, 35), 
                BackColor = Color.FromArgb(0, 102, 204), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.Click += BtnGuardar_Click;

            btnEditar = new Button { Text = "Editar", Location = new Point(650, 200), Size = new Size(90, 35), 
                BackColor = Color.FromArgb(255, 153, 0), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnEditar.FlatAppearance.BorderSize = 0;
            btnEditar.Click += BtnEditar_Click;

            btnEliminar = new Button { Text = "Eliminar", Location = new Point(750, 200), Size = new Size(90, 35), 
                BackColor = Color.FromArgb(204, 0, 0), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnEliminar.FlatAppearance.BorderSize = 0;
            btnEliminar.Click += BtnEliminar_Click;

            Button btnCancelar = new Button { Text = "Cancelar", Location = new Point(850, 200), Size = new Size(90, 35), 
                BackColor = Color.Gray, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.Click += (s, e) => { LimpiarCampos(); modoEdicion = false; };

            pnlControles.Controls.AddRange(new Control[] { lblEmpleado, cmbEmpleado, lblRol, cmbRol, lblNombreUsuario, 
                txtNombreUsuario, lblClave, txtClave, lblClaveInfo, chkEstado, btnNuevo, btnGuardar, btnEditar, btnEliminar, btnCancelar });

            Panel pnlDatos = new Panel { Dock = DockStyle.Fill };
            pnlDatos.Controls.Add(dgvUsuarios);

            pnlPrincipal.Controls.Add(pnlDatos);
            pnlPrincipal.Controls.Add(pnlControles);
            this.Controls.Add(pnlPrincipal);
        }

        private void CargarComboBoxes()
        {
            try
            {
                // Cargar Empleados
                DataTable dtEmpleados = cnEmpleado.Listar();
                cmbEmpleado.DisplayMember = "Nombres";
                cmbEmpleado.ValueMember = "Cod_Empleado";
                cmbEmpleado.DataSource = dtEmpleados;

                // Cargar Roles
                DataTable dtRoles = cnRol.Listar();
                cmbRol.DisplayMember = "Nombre_Rol";
                cmbRol.ValueMember = "Cod_Rol";
                cmbRol.DataSource = dtRoles;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos para ComboBoxes: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarDatos()
        {
            try
            {
                DataTable dt = cnUsuario.Listar();
                dgvUsuarios.DataSource = dt;
                
                // Ocultar columnas si existen
                if (dgvUsuarios.Columns.Contains("Cod_Usuario"))
                {
                    dgvUsuarios.Columns["Cod_Usuario"].Visible = false;
                }
                if (dgvUsuarios.Columns.Contains("Clave"))
                {
                    dgvUsuarios.Columns["Clave"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvUsuarios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvUsuarios.Rows[e.RowIndex].DataBoundItem != null)
            {
                try
                {
                    DataGridViewRow fila = dgvUsuarios.Rows[e.RowIndex];
                    
                    // Verificar que las columnas existan antes de acceder
                    if (!dgvUsuarios.Columns.Contains("Cod_Usuario") ||
                        !dgvUsuarios.Columns.Contains("Cod_Empleado") ||
                        !dgvUsuarios.Columns.Contains("Cod_Rol") ||
                        !dgvUsuarios.Columns.Contains("Nombre_Usuario") ||
                        !dgvUsuarios.Columns.Contains("Estado"))
                    {
                        MessageBox.Show("Error: No se encontraron todas las columnas necesarias.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    codUsuarioSeleccionado = Convert.ToInt32(fila.Cells["Cod_Usuario"].Value);
                    
                    int codEmpleado = Convert.ToInt32(fila.Cells["Cod_Empleado"].Value);
                    SeleccionarValorComboBox(cmbEmpleado, "Cod_Empleado", codEmpleado);

                    int codRol = Convert.ToInt32(fila.Cells["Cod_Rol"].Value);
                    SeleccionarValorComboBox(cmbRol, "Cod_Rol", codRol);

                    txtNombreUsuario.Text = fila.Cells["Nombre_Usuario"].Value?.ToString() ?? "";
                    txtClave.Clear(); // No mostrar la contraseña encriptada
                    chkEstado.Checked = Convert.ToBoolean(fila.Cells["Estado"].Value);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al cargar datos del usuario seleccionado: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (ValidarDatos())
                {
                    EUsuario usuario = new EUsuario();
                    usuario.Cod_Empleado = ObtenerValorComboBox(cmbEmpleado, "Cod_Empleado");
                    usuario.Cod_Rol = ObtenerValorComboBox(cmbRol, "Cod_Rol");
                    usuario.Nombre_Usuario = txtNombreUsuario.Text.Trim();
                    
                    // Si está en modo edición y no se ingresó nueva contraseña, mantener la actual
                    if (modoEdicion && string.IsNullOrWhiteSpace(txtClave.Text))
                    {
                        EUsuario usuarioActual = cnUsuario.BuscarPorId(codUsuarioSeleccionado);
                        usuario.Clave = usuarioActual?.Clave ?? "";
                    }
                    else
                    {
                        usuario.Clave = txtClave.Text.Trim();
                    }
                    
                    usuario.Estado = chkEstado.Checked;
                    usuario.Usuario_Auditoria = SesionUsuario.UsuarioActual?.Nombre_Usuario ?? "Sistema";

                    bool resultado = false;
                    if (modoEdicion)
                    {
                        usuario.Cod_Usuario = codUsuarioSeleccionado;
                        resultado = cnUsuario.Actualizar(usuario);
                    }
                    else
                    {
                        resultado = cnUsuario.Insertar(usuario);
                    }

                    if (resultado)
                    {
                        MessageBox.Show("Usuario guardado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            if (codUsuarioSeleccionado > 0)
            {
                modoEdicion = true;
                txtClave.Clear(); // Limpiar campo de contraseña para edición
                cmbEmpleado.Focus();
            }
            else
            {
                MessageBox.Show("Debe seleccionar un usuario para editar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (codUsuarioSeleccionado > 0)
            {
                if (MessageBox.Show("¿Está seguro de eliminar este usuario?", "Confirmar Eliminación", 
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        if (cnUsuario.Eliminar(codUsuarioSeleccionado))
                        {
                            MessageBox.Show("Usuario eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                MessageBox.Show("Debe seleccionar un usuario para eliminar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LimpiarCampos()
        {
            codUsuarioSeleccionado = 0;
            cmbEmpleado.SelectedIndex = -1;
            cmbRol.SelectedIndex = -1;
            txtNombreUsuario.Clear();
            txtClave.Clear();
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

            if (cmbRol.SelectedIndex < 0)
            {
                MessageBox.Show("Debe seleccionar un rol.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbRol.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtNombreUsuario.Text))
            {
                MessageBox.Show("Debe ingresar un nombre de usuario.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombreUsuario.Focus();
                return false;
            }

            // Validar contraseña solo si no está en modo edición o si está en modo edición y se ingresó una nueva
            if (!modoEdicion || (modoEdicion && !string.IsNullOrWhiteSpace(txtClave.Text)))
            {
                if (string.IsNullOrWhiteSpace(txtClave.Text))
                {
                    MessageBox.Show("Debe ingresar una contraseña.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtClave.Focus();
                    return false;
                }

                if (txtClave.Text.Length < 6)
                {
                    MessageBox.Show("La contraseña debe tener al menos 6 caracteres.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtClave.Focus();
                    return false;
                }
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
