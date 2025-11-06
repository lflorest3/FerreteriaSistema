using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using CapaNegocio;
using CapaEntidades;

namespace CapaPresentacion.Forms.CRUD
{
    /// <summary>
    /// Formulario CRUD para la gestión de Roles
    /// </summary>
    public partial class FrmRoles : Form
    {
        private CN_Rol cnRol = new CN_Rol();
        private bool modoEdicion = false;
        private int codRolSeleccionado = 0;

        public FrmRoles()
        {
            InitializeComponent();
            this.Text = "Gestión de Roles";
            this.StartPosition = FormStartPosition.CenterScreen;
            CargarDatos();
        }

        private void InitializeComponent()
        {
            // Panel principal
            Panel pnlPrincipal = new Panel();
            pnlPrincipal.Dock = DockStyle.Fill;
            pnlPrincipal.BackColor = Color.White;

            // DataGridView
            DataGridView dgvRoles = new DataGridView();
            dgvRoles.Name = "dgvRoles";
            dgvRoles.Dock = DockStyle.Fill;
            dgvRoles.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRoles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRoles.ReadOnly = true;
            dgvRoles.AllowUserToAddRows = false;
            dgvRoles.BackgroundColor = Color.White;
            dgvRoles.BorderStyle = BorderStyle.None;
            dgvRoles.CellClick += DgvRoles_CellClick;

            // Panel de controles
            Panel pnlControles = new Panel();
            pnlControles.Dock = DockStyle.Top;
            pnlControles.Height = 300;
            pnlControles.BackColor = Color.FromArgb(240, 240, 240);
            pnlControles.Padding = new Padding(20);

            // Labels y TextBoxes
            Label lblNombreRol = new Label();
            lblNombreRol.Text = "Nombre del Rol:";
            lblNombreRol.Location = new Point(20, 20);
            lblNombreRol.AutoSize = true;
            lblNombreRol.Font = new Font("Segoe UI", 10);

            TextBox txtNombreRol = new TextBox();
            txtNombreRol.Name = "txtNombreRol";
            txtNombreRol.Location = new Point(20, 45);
            txtNombreRol.Size = new Size(300, 25);
            txtNombreRol.Font = new Font("Segoe UI", 10);

            Label lblDescripcion = new Label();
            lblDescripcion.Text = "Descripción:";
            lblDescripcion.Location = new Point(20, 80);
            lblDescripcion.AutoSize = true;
            lblDescripcion.Font = new Font("Segoe UI", 10);

            TextBox txtDescripcion = new TextBox();
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Location = new Point(20, 105);
            txtDescripcion.Size = new Size(300, 60);
            txtDescripcion.Multiline = true;
            txtDescripcion.Font = new Font("Segoe UI", 10);

            Label lblPantalla = new Label();
            lblPantalla.Text = "Pantalla:";
            lblPantalla.Location = new Point(20, 175);
            lblPantalla.AutoSize = true;
            lblPantalla.Font = new Font("Segoe UI", 10);

            TextBox txtPantalla = new TextBox();
            txtPantalla.Name = "txtPantalla";
            txtPantalla.Location = new Point(20, 200);
            txtPantalla.Size = new Size(300, 25);
            txtPantalla.Font = new Font("Segoe UI", 10);

            Label lblTipoPermiso = new Label();
            lblTipoPermiso.Text = "Tipo de Permiso:";
            lblTipoPermiso.Location = new Point(350, 20);
            lblTipoPermiso.AutoSize = true;
            lblTipoPermiso.Font = new Font("Segoe UI", 10);

            ComboBox cmbTipoPermiso = new ComboBox();
            cmbTipoPermiso.Name = "cmbTipoPermiso";
            cmbTipoPermiso.Location = new Point(350, 45);
            cmbTipoPermiso.Size = new Size(200, 25);
            cmbTipoPermiso.Font = new Font("Segoe UI", 10);
            cmbTipoPermiso.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipoPermiso.Items.AddRange(new string[] { "Completo", "Lectura/Escritura", "Lectura", "Escritura" });

            CheckBox chkEstado = new CheckBox();
            chkEstado.Name = "chkEstado";
            chkEstado.Text = "Activo";
            chkEstado.Location = new Point(350, 80);
            chkEstado.Checked = true;
            chkEstado.Font = new Font("Segoe UI", 10);

            // Botones
            Button btnNuevo = new Button();
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Text = "Nuevo";
            btnNuevo.Location = new Point(350, 200);
            btnNuevo.Size = new Size(90, 35);
            btnNuevo.BackColor = Color.FromArgb(0, 153, 0);
            btnNuevo.ForeColor = Color.White;
            btnNuevo.FlatStyle = FlatStyle.Flat;
            btnNuevo.FlatAppearance.BorderSize = 0;
            btnNuevo.Click += BtnNuevo_Click;

            Button btnGuardar = new Button();
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Text = "Guardar";
            btnGuardar.Location = new Point(450, 200);
            btnGuardar.Size = new Size(90, 35);
            btnGuardar.BackColor = Color.FromArgb(0, 102, 204);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.Click += BtnGuardar_Click;

            Button btnEditar = new Button();
            btnEditar.Name = "btnEditar";
            btnEditar.Text = "Editar";
            btnEditar.Location = new Point(550, 200);
            btnEditar.Size = new Size(90, 35);
            btnEditar.BackColor = Color.FromArgb(255, 153, 0);
            btnEditar.ForeColor = Color.White;
            btnEditar.FlatStyle = FlatStyle.Flat;
            btnEditar.FlatAppearance.BorderSize = 0;
            btnEditar.Click += BtnEditar_Click;

            Button btnEliminar = new Button();
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Text = "Eliminar";
            btnEliminar.Location = new Point(650, 200);
            btnEliminar.Size = new Size(90, 35);
            btnEliminar.BackColor = Color.FromArgb(204, 0, 0);
            btnEliminar.ForeColor = Color.White;
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.FlatAppearance.BorderSize = 0;
            btnEliminar.Click += BtnEliminar_Click;

            Button btnCancelar = new Button();
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Text = "Cancelar";
            btnCancelar.Location = new Point(750, 200);
            btnCancelar.Size = new Size(90, 35);
            btnCancelar.BackColor = Color.Gray;
            btnCancelar.ForeColor = Color.White;
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.Click += BtnCancelar_Click;

            // Agregar controles al panel de controles
            pnlControles.Controls.Add(lblNombreRol);
            pnlControles.Controls.Add(txtNombreRol);
            pnlControles.Controls.Add(lblDescripcion);
            pnlControles.Controls.Add(txtDescripcion);
            pnlControles.Controls.Add(lblPantalla);
            pnlControles.Controls.Add(txtPantalla);
            pnlControles.Controls.Add(lblTipoPermiso);
            pnlControles.Controls.Add(cmbTipoPermiso);
            pnlControles.Controls.Add(chkEstado);
            pnlControles.Controls.Add(btnNuevo);
            pnlControles.Controls.Add(btnGuardar);
            pnlControles.Controls.Add(btnEditar);
            pnlControles.Controls.Add(btnEliminar);
            pnlControles.Controls.Add(btnCancelar);

            // Panel de datos
            Panel pnlDatos = new Panel();
            pnlDatos.Dock = DockStyle.Fill;
            pnlDatos.Controls.Add(dgvRoles);

            // Agregar paneles al formulario
            pnlPrincipal.Controls.Add(pnlDatos);
            pnlPrincipal.Controls.Add(pnlControles);

            this.Controls.Add(pnlPrincipal);

            // Guardar referencias
            this.txtNombreRol = txtNombreRol;
            this.txtDescripcion = txtDescripcion;
            this.txtPantalla = txtPantalla;
            this.cmbTipoPermiso = cmbTipoPermiso;
            this.chkEstado = chkEstado;
            this.dgvRoles = dgvRoles;
            this.btnGuardar = btnGuardar;
            this.btnEditar = btnEditar;
            this.btnEliminar = btnEliminar;
        }

        // Referencias a controles
        private TextBox txtNombreRol;
        private TextBox txtDescripcion;
        private TextBox txtPantalla;
        private ComboBox cmbTipoPermiso;
        private CheckBox chkEstado;
        private DataGridView dgvRoles;
        private Button btnGuardar;
        private Button btnEditar;
        private Button btnEliminar;

        /// <summary>
        /// Carga los datos en el DataGridView
        /// </summary>
        private void CargarDatos()
        {
            try
            {
                DataTable dt = cnRol.Listar();
                dgvRoles.DataSource = dt;
                dgvRoles.Columns["Cod_Rol"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos: " + ex.Message, "Error", 
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Evento click del DataGridView
        /// </summary>
        private void DgvRoles_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvRoles.Rows[e.RowIndex];
                codRolSeleccionado = Convert.ToInt32(fila.Cells["Cod_Rol"].Value);
                txtNombreRol.Text = fila.Cells["Nombre_Rol"].Value.ToString();
                txtDescripcion.Text = fila.Cells["Descripcion"].Value?.ToString() ?? "";
                txtPantalla.Text = fila.Cells["Pantalla"].Value?.ToString() ?? "";
                cmbTipoPermiso.Text = fila.Cells["Tipo_Permiso"].Value?.ToString() ?? "";
                chkEstado.Checked = Convert.ToBoolean(fila.Cells["Estado_Rol"].Value);
            }
        }

        /// <summary>
        /// Evento click del botón Nuevo
        /// </summary>
        private void BtnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            modoEdicion = false;
            txtNombreRol.Focus();
        }

        /// <summary>
        /// Evento click del botón Guardar
        /// </summary>
        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (ValidarDatos())
                {
                    ERol rol = new ERol();
                    rol.Nombre_Rol = txtNombreRol.Text.Trim();
                    rol.Descripcion = txtDescripcion.Text.Trim();
                    rol.Pantalla = txtPantalla.Text.Trim();
                    rol.Tipo_Permiso = cmbTipoPermiso.Text;
                    rol.Estado_Rol = chkEstado.Checked;
                    rol.Usuario_Auditoria = SesionUsuario.UsuarioActual?.Nombre_Usuario ?? "Sistema";

                    bool resultado = false;
                    if (modoEdicion)
                    {
                        rol.Cod_Rol = codRolSeleccionado;
                        resultado = cnRol.Actualizar(rol);
                    }
                    else
                    {
                        resultado = cnRol.Insertar(rol);
                    }

                    if (resultado)
                    {
                        MessageBox.Show("Rol guardado correctamente.", "Éxito", 
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LimpiarCampos();
                        CargarDatos();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message, "Error", 
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Evento click del botón Editar
        /// </summary>
        private void BtnEditar_Click(object sender, EventArgs e)
        {
            if (codRolSeleccionado > 0)
            {
                modoEdicion = true;
                txtNombreRol.Focus();
            }
            else
            {
                MessageBox.Show("Debe seleccionar un rol para editar.", "Validación", 
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        /// <summary>
        /// Evento click del botón Eliminar
        /// </summary>
        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (codRolSeleccionado > 0)
            {
                DialogResult resultado = MessageBox.Show(
                    "¿Está seguro de eliminar este rol?", 
                    "Confirmar Eliminación", 
                    MessageBoxButtons.YesNo, 
                    MessageBoxIcon.Question);

                if (resultado == DialogResult.Yes)
                {
                    try
                    {
                        if (cnRol.Eliminar(codRolSeleccionado))
                        {
                            MessageBox.Show("Rol eliminado correctamente.", "Éxito", 
                                          MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LimpiarCampos();
                            CargarDatos();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error al eliminar: " + ex.Message, "Error", 
                                      MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Debe seleccionar un rol para eliminar.", "Validación", 
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        /// <summary>
        /// Evento click del botón Cancelar
        /// </summary>
        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            modoEdicion = false;
        }

        /// <summary>
        /// Limpia los campos del formulario
        /// </summary>
        private void LimpiarCampos()
        {
            codRolSeleccionado = 0;
            txtNombreRol.Clear();
            txtDescripcion.Clear();
            txtPantalla.Clear();
            cmbTipoPermiso.SelectedIndex = -1;
            chkEstado.Checked = true;
        }

        /// <summary>
        /// Valida los datos antes de guardar
        /// </summary>
        private bool ValidarDatos()
        {
            if (string.IsNullOrWhiteSpace(txtNombreRol.Text))
            {
                MessageBox.Show("Debe ingresar el nombre del rol.", "Validación", 
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombreRol.Focus();
                return false;
            }

            return true;
        }
    }
}

