using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using CapaNegocio;
using CapaEntidades;

namespace CapaPresentacion.Forms.CRUD
{
    /// <summary>
    /// Formulario CRUD para la gestión de Clientes
    /// </summary>
    public partial class FrmClientes : Form
    {
        private CN_Cliente cnCliente = new CN_Cliente();
        private bool modoEdicion = false;
        private int codClienteSeleccionado = 0;

        private TextBox txtNombres;
        private TextBox txtNit;
        private TextBox txtTelefono;
        private TextBox txtDireccion;
        private TextBox txtDepartamento;
        private ComboBox cmbTipoCliente;
        private CheckBox chkEstado;
        private DataGridView dgvClientes;
        private Button btnGuardar;
        private Button btnEditar;
        private Button btnEliminar;

        public FrmClientes()
        {
            InitializeComponent();
            this.Text = "Gestión de Clientes";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Maximized;
            CargarDatos();
        }

        private void InitializeComponent()
        {
            Panel pnlPrincipal = new Panel();
            pnlPrincipal.Dock = DockStyle.Fill;
            pnlPrincipal.BackColor = Color.White;

            Panel pnlControles = new Panel();
            pnlControles.Dock = DockStyle.Top;
            pnlControles.Height = 350;
            pnlControles.BackColor = Color.FromArgb(240, 240, 240);
            pnlControles.Padding = new Padding(20);

            // Labels y controles
            Label lblNombres = new Label { Text = "Nombres:", Location = new Point(20, 20), AutoSize = true, Font = new Font("Segoe UI", 10) };
            txtNombres = new TextBox { Location = new Point(20, 45), Size = new Size(300, 25), Font = new Font("Segoe UI", 10) };

            Label lblNit = new Label { Text = "NIT:", Location = new Point(20, 80), AutoSize = true, Font = new Font("Segoe UI", 10) };
            txtNit = new TextBox { Location = new Point(20, 105), Size = new Size(200, 25), Font = new Font("Segoe UI", 10) };

            Label lblTelefono = new Label { Text = "Teléfono:", Location = new Point(240, 80), AutoSize = true, Font = new Font("Segoe UI", 10) };
            txtTelefono = new TextBox { Location = new Point(240, 105), Size = new Size(150, 25), Font = new Font("Segoe UI", 10) };

            Label lblDireccion = new Label { Text = "Dirección:", Location = new Point(20, 140), AutoSize = true, Font = new Font("Segoe UI", 10) };
            txtDireccion = new TextBox { Location = new Point(20, 165), Size = new Size(400, 25), Font = new Font("Segoe UI", 10) };

            Label lblDepartamento = new Label { Text = "Departamento:", Location = new Point(20, 200), AutoSize = true, Font = new Font("Segoe UI", 10) };
            txtDepartamento = new TextBox { Location = new Point(20, 225), Size = new Size(200, 25), Font = new Font("Segoe UI", 10) };

            Label lblTipoCliente = new Label { Text = "Tipo Cliente:", Location = new Point(240, 200), AutoSize = true, Font = new Font("Segoe UI", 10) };
            cmbTipoCliente = new ComboBox { Location = new Point(240, 225), Size = new Size(150, 25), Font = new Font("Segoe UI", 10), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbTipoCliente.Items.AddRange(new string[] { "Regular", "VIP", "Mayorista" });

            chkEstado = new CheckBox { Text = "Activo", Location = new Point(410, 225), Checked = true, Font = new Font("Segoe UI", 10) };

            // Botones
            Button btnNuevo = new Button { Text = "Nuevo", Location = new Point(450, 265), Size = new Size(90, 35), BackColor = Color.FromArgb(0, 153, 0), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, FlatAppearance = { BorderSize = 0 } };
            btnNuevo.Click += (s, e) => { LimpiarCampos(); modoEdicion = false; txtNombres.Focus(); };

            btnGuardar = new Button { Text = "Guardar", Location = new Point(550, 265), Size = new Size(90, 35), BackColor = Color.FromArgb(0, 102, 204), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, FlatAppearance = { BorderSize = 0 } };
            btnGuardar.Click += BtnGuardar_Click;

            btnEditar = new Button { Text = "Editar", Location = new Point(650, 265), Size = new Size(90, 35), BackColor = Color.FromArgb(255, 153, 0), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, FlatAppearance = { BorderSize = 0 } };
            btnEditar.Click += BtnEditar_Click;

            btnEliminar = new Button { Text = "Eliminar", Location = new Point(750, 265), Size = new Size(90, 35), BackColor = Color.FromArgb(204, 0, 0), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, FlatAppearance = { BorderSize = 0 } };
            btnEliminar.Click += BtnEliminar_Click;

            Button btnCancelar = new Button { Text = "Cancelar", Location = new Point(850, 265), Size = new Size(90, 35), BackColor = Color.Gray, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, FlatAppearance = { BorderSize = 0 } };
            btnCancelar.Click += (s, e) => { LimpiarCampos(); modoEdicion = false; };

            pnlControles.Controls.AddRange(new Control[] { lblNombres, txtNombres, lblNit, txtNit, lblTelefono, txtTelefono, 
                lblDireccion, txtDireccion, lblDepartamento, txtDepartamento, lblTipoCliente, cmbTipoCliente, chkEstado,
                btnNuevo, btnGuardar, btnEditar, btnEliminar, btnCancelar });

            dgvClientes = new DataGridView { Dock = DockStyle.Fill, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, 
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, ReadOnly = true, AllowUserToAddRows = false, 
                BackgroundColor = Color.White, BorderStyle = BorderStyle.None };
            dgvClientes.CellClick += DgvClientes_CellClick;

            Panel pnlDatos = new Panel { Dock = DockStyle.Fill };
            pnlDatos.Controls.Add(dgvClientes);

            pnlPrincipal.Controls.Add(pnlDatos);
            pnlPrincipal.Controls.Add(pnlControles);
            this.Controls.Add(pnlPrincipal);
        }

        private void CargarDatos()
        {
            try
            {
                DataTable dt = cnCliente.Listar();
                dgvClientes.DataSource = dt;
                dgvClientes.Columns["Cod_Cliente"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvClientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvClientes.Rows[e.RowIndex];
                codClienteSeleccionado = Convert.ToInt32(fila.Cells["Cod_Cliente"].Value);
                txtNombres.Text = fila.Cells["Nombres"].Value.ToString();
                txtNit.Text = fila.Cells["Nit"].Value?.ToString() ?? "";
                txtTelefono.Text = fila.Cells["Telefono"].Value?.ToString() ?? "";
                txtDireccion.Text = fila.Cells["Direccion"].Value?.ToString() ?? "";
                txtDepartamento.Text = fila.Cells["Departamento"].Value?.ToString() ?? "";
                cmbTipoCliente.Text = fila.Cells["Tipo_Cliente"].Value?.ToString() ?? "";
                chkEstado.Checked = Convert.ToBoolean(fila.Cells["Estado"].Value);
            }
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (ValidarDatos())
                {
                    ECliente cliente = new ECliente();
                    cliente.Nombres = txtNombres.Text.Trim();
                    cliente.Nit = txtNit.Text.Trim();
                    cliente.Telefono = txtTelefono.Text.Trim();
                    cliente.Direccion = txtDireccion.Text.Trim();
                    cliente.Departamento = txtDepartamento.Text.Trim();
                    cliente.Tipo_Cliente = cmbTipoCliente.Text;
                    cliente.Estado = chkEstado.Checked;
                    cliente.Usuario_Auditoria = SesionUsuario.UsuarioActual?.Nombre_Usuario ?? "Sistema";

                    bool resultado = false;
                    if (modoEdicion)
                    {
                        cliente.Cod_Cliente = codClienteSeleccionado;
                        resultado = cnCliente.Actualizar(cliente);
                    }
                    else
                    {
                        resultado = cnCliente.Insertar(cliente);
                    }

                    if (resultado)
                    {
                        MessageBox.Show("Cliente guardado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            if (codClienteSeleccionado > 0)
            {
                modoEdicion = true;
                txtNombres.Focus();
            }
            else
            {
                MessageBox.Show("Debe seleccionar un cliente para editar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (codClienteSeleccionado > 0)
            {
                if (MessageBox.Show("¿Está seguro de eliminar este cliente?", "Confirmar Eliminación", 
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        if (cnCliente.Eliminar(codClienteSeleccionado))
                        {
                            MessageBox.Show("Cliente eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                MessageBox.Show("Debe seleccionar un cliente para eliminar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LimpiarCampos()
        {
            codClienteSeleccionado = 0;
            txtNombres.Clear();
            txtNit.Clear();
            txtTelefono.Clear();
            txtDireccion.Clear();
            txtDepartamento.Clear();
            cmbTipoCliente.SelectedIndex = -1;
            chkEstado.Checked = true;
        }

        private bool ValidarDatos()
        {
            if (string.IsNullOrWhiteSpace(txtNombres.Text))
            {
                MessageBox.Show("Debe ingresar el nombre del cliente.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombres.Focus();
                return false;
            }
            return true;
        }
    }
}
