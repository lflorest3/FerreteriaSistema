using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using CapaNegocio;
using CapaEntidades;

namespace CapaPresentacion.Forms.CRUD
{
    /// <summary>
    /// Formulario CRUD para la gestión de Sucursales
    /// </summary>
    public partial class FrmSucursales : Form
    {
        private CN_Sucursal cnSucursal = new CN_Sucursal();
        private bool modoEdicion = false;
        private int codSucursalSeleccionado = 0;

        // Referencias a controles
        private TextBox txtNombreSucursal;
        private TextBox txtDireccion;
        private TextBox txtTelefono;
        private TextBox txtCorreo;
        private TextBox txtCodigoPostal;
        private CheckBox chkEstado;
        private DataGridView dgvSucursales;
        private Button btnGuardar;
        private Button btnEditar;
        private Button btnEliminar;

        public FrmSucursales()
        {
            InitializeComponent();
            this.Text = "Gestión de Sucursales";
            this.StartPosition = FormStartPosition.CenterParent;
            CargarDatos();
        }

        private void InitializeComponent()
        {
            Panel pnlPrincipal = new Panel();
            pnlPrincipal.Dock = DockStyle.Fill;
            pnlPrincipal.BackColor = Color.White;

            DataGridView dgvSucursales = new DataGridView();
            dgvSucursales.Name = "dgvSucursales";
            dgvSucursales.Dock = DockStyle.Fill;
            dgvSucursales.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSucursales.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSucursales.ReadOnly = true;
            dgvSucursales.AllowUserToAddRows = false;
            dgvSucursales.BackgroundColor = Color.White;
            dgvSucursales.BorderStyle = BorderStyle.None;
            dgvSucursales.CellClick += DgvSucursales_CellClick;

            Panel pnlControles = new Panel();
            pnlControles.Dock = DockStyle.Top;
            pnlControles.Height = 350;
            pnlControles.BackColor = Color.FromArgb(240, 240, 240);
            pnlControles.Padding = new Padding(20);

            // Labels y TextBoxes
            Label lblNombreSucursal = new Label();
            lblNombreSucursal.Text = "Nombre de la Sucursal:";
            lblNombreSucursal.Location = new Point(20, 20);
            lblNombreSucursal.AutoSize = true;
            lblNombreSucursal.Font = new Font("Segoe UI", 10);

            txtNombreSucursal = new TextBox();
            txtNombreSucursal.Name = "txtNombreSucursal";
            txtNombreSucursal.Location = new Point(20, 45);
            txtNombreSucursal.Size = new Size(300, 25);
            txtNombreSucursal.Font = new Font("Segoe UI", 10);

            Label lblDireccion = new Label();
            lblDireccion.Text = "Dirección:";
            lblDireccion.Location = new Point(20, 80);
            lblDireccion.AutoSize = true;
            lblDireccion.Font = new Font("Segoe UI", 10);

            txtDireccion = new TextBox();
            txtDireccion.Name = "txtDireccion";
            txtDireccion.Location = new Point(20, 105);
            txtDireccion.Size = new Size(400, 25);
            txtDireccion.Font = new Font("Segoe UI", 10);

            Label lblTelefono = new Label();
            lblTelefono.Text = "Teléfono:";
            lblTelefono.Location = new Point(20, 140);
            lblTelefono.AutoSize = true;
            lblTelefono.Font = new Font("Segoe UI", 10);

            txtTelefono = new TextBox();
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Location = new Point(20, 165);
            txtTelefono.Size = new Size(200, 25);
            txtTelefono.Font = new Font("Segoe UI", 10);

            Label lblCorreo = new Label();
            lblCorreo.Text = "Correo:";
            lblCorreo.Location = new Point(240, 140);
            lblCorreo.AutoSize = true;
            lblCorreo.Font = new Font("Segoe UI", 10);

            txtCorreo = new TextBox();
            txtCorreo.Name = "txtCorreo";
            txtCorreo.Location = new Point(240, 165);
            txtCorreo.Size = new Size(250, 25);
            txtCorreo.Font = new Font("Segoe UI", 10);

            Label lblCodigoPostal = new Label();
            lblCodigoPostal.Text = "Código Postal:";
            lblCodigoPostal.Location = new Point(20, 200);
            lblCodigoPostal.AutoSize = true;
            lblCodigoPostal.Font = new Font("Segoe UI", 10);

            txtCodigoPostal = new TextBox();
            txtCodigoPostal.Name = "txtCodigoPostal";
            txtCodigoPostal.Location = new Point(20, 225);
            txtCodigoPostal.Size = new Size(150, 25);
            txtCodigoPostal.Font = new Font("Segoe UI", 10);

            chkEstado = new CheckBox();
            chkEstado.Name = "chkEstado";
            chkEstado.Text = "Activo";
            chkEstado.Location = new Point(200, 225);
            chkEstado.Checked = true;
            chkEstado.Font = new Font("Segoe UI", 10);

            // Botones
            Button btnNuevo = new Button();
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Text = "Nuevo";
            btnNuevo.Location = new Point(450, 265);
            btnNuevo.Size = new Size(90, 35);
            btnNuevo.BackColor = Color.FromArgb(0, 153, 0);
            btnNuevo.ForeColor = Color.White;
            btnNuevo.FlatStyle = FlatStyle.Flat;
            btnNuevo.FlatAppearance.BorderSize = 0;
            btnNuevo.Click += BtnNuevo_Click;

            btnGuardar = new Button();
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Text = "Guardar";
            btnGuardar.Location = new Point(550, 265);
            btnGuardar.Size = new Size(90, 35);
            btnGuardar.BackColor = Color.FromArgb(0, 102, 204);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.Click += BtnGuardar_Click;

            btnEditar = new Button();
            btnEditar.Name = "btnEditar";
            btnEditar.Text = "Editar";
            btnEditar.Location = new Point(650, 265);
            btnEditar.Size = new Size(90, 35);
            btnEditar.BackColor = Color.FromArgb(255, 153, 0);
            btnEditar.ForeColor = Color.White;
            btnEditar.FlatStyle = FlatStyle.Flat;
            btnEditar.FlatAppearance.BorderSize = 0;
            btnEditar.Click += BtnEditar_Click;

            btnEliminar = new Button();
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Text = "Eliminar";
            btnEliminar.Location = new Point(750, 265);
            btnEliminar.Size = new Size(90, 35);
            btnEliminar.BackColor = Color.FromArgb(204, 0, 0);
            btnEliminar.ForeColor = Color.White;
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.FlatAppearance.BorderSize = 0;
            btnEliminar.Click += BtnEliminar_Click;

            Button btnCancelar = new Button();
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Text = "Cancelar";
            btnCancelar.Location = new Point(850, 265);
            btnCancelar.Size = new Size(90, 35);
            btnCancelar.BackColor = Color.Gray;
            btnCancelar.ForeColor = Color.White;
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.Click += BtnCancelar_Click;

            // Agregar controles al panel
            pnlControles.Controls.Add(lblNombreSucursal);
            pnlControles.Controls.Add(txtNombreSucursal);
            pnlControles.Controls.Add(lblDireccion);
            pnlControles.Controls.Add(txtDireccion);
            pnlControles.Controls.Add(lblTelefono);
            pnlControles.Controls.Add(txtTelefono);
            pnlControles.Controls.Add(lblCorreo);
            pnlControles.Controls.Add(txtCorreo);
            pnlControles.Controls.Add(lblCodigoPostal);
            pnlControles.Controls.Add(txtCodigoPostal);
            pnlControles.Controls.Add(chkEstado);
            pnlControles.Controls.Add(btnNuevo);
            pnlControles.Controls.Add(btnGuardar);
            pnlControles.Controls.Add(btnEditar);
            pnlControles.Controls.Add(btnEliminar);
            pnlControles.Controls.Add(btnCancelar);

            Panel pnlDatos = new Panel();
            pnlDatos.Dock = DockStyle.Fill;
            pnlDatos.Controls.Add(dgvSucursales);

            pnlPrincipal.Controls.Add(pnlDatos);
            pnlPrincipal.Controls.Add(pnlControles);

            this.Controls.Add(pnlPrincipal);

            this.dgvSucursales = dgvSucursales;
        }

        private void CargarDatos()
        {
            try
            {
                DataTable dt = cnSucursal.Listar();
                dgvSucursales.DataSource = dt;
                dgvSucursales.Columns["Cod_Sucursal"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos: " + ex.Message, "Error", 
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvSucursales_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvSucursales.Rows[e.RowIndex];
                codSucursalSeleccionado = Convert.ToInt32(fila.Cells["Cod_Sucursal"].Value);
                txtNombreSucursal.Text = fila.Cells["Nombre_Sucursal"].Value.ToString();
                txtDireccion.Text = fila.Cells["Direccion"].Value?.ToString() ?? "";
                txtTelefono.Text = fila.Cells["Telefono"].Value?.ToString() ?? "";
                txtCorreo.Text = fila.Cells["Correo"].Value?.ToString() ?? "";
                txtCodigoPostal.Text = fila.Cells["Codigo_Postal"].Value?.ToString() ?? "";
                chkEstado.Checked = Convert.ToBoolean(fila.Cells["Estado"].Value);
            }
        }

        private void BtnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            modoEdicion = false;
            txtNombreSucursal.Focus();
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (ValidarDatos())
                {
                    ESucursal sucursal = new ESucursal();
                    sucursal.Nombre_Sucursal = txtNombreSucursal.Text.Trim();
                    sucursal.Direccion = txtDireccion.Text.Trim();
                    sucursal.Telefono = txtTelefono.Text.Trim();
                    sucursal.Correo = txtCorreo.Text.Trim();
                    sucursal.Codigo_Postal = txtCodigoPostal.Text.Trim();
                    sucursal.Estado = chkEstado.Checked;
                    sucursal.Usuario_Auditoria = SesionUsuario.UsuarioActual?.Nombre_Usuario ?? "Sistema";

                    bool resultado = false;
                    if (modoEdicion)
                    {
                        sucursal.Cod_Sucursal = codSucursalSeleccionado;
                        resultado = cnSucursal.Actualizar(sucursal);
                    }
                    else
                    {
                        resultado = cnSucursal.Insertar(sucursal);
                    }

                    if (resultado)
                    {
                        MessageBox.Show("Sucursal guardada correctamente.", "Éxito", 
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

        private void BtnEditar_Click(object sender, EventArgs e)
        {
            if (codSucursalSeleccionado > 0)
            {
                modoEdicion = true;
                txtNombreSucursal.Focus();
            }
            else
            {
                MessageBox.Show("Debe seleccionar una sucursal para editar.", "Validación", 
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (codSucursalSeleccionado > 0)
            {
                DialogResult resultado = MessageBox.Show(
                    "¿Está seguro de eliminar esta sucursal?", 
                    "Confirmar Eliminación", 
                    MessageBoxButtons.YesNo, 
                    MessageBoxIcon.Question);

                if (resultado == DialogResult.Yes)
                {
                    try
                    {
                        if (cnSucursal.Eliminar(codSucursalSeleccionado))
                        {
                            MessageBox.Show("Sucursal eliminada correctamente.", "Éxito", 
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
                MessageBox.Show("Debe seleccionar una sucursal para eliminar.", "Validación", 
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            modoEdicion = false;
        }

        private void LimpiarCampos()
        {
            codSucursalSeleccionado = 0;
            txtNombreSucursal.Clear();
            txtDireccion.Clear();
            txtTelefono.Clear();
            txtCorreo.Clear();
            txtCodigoPostal.Clear();
            chkEstado.Checked = true;
        }

        private bool ValidarDatos()
        {
            if (string.IsNullOrWhiteSpace(txtNombreSucursal.Text))
            {
                MessageBox.Show("Debe ingresar el nombre de la sucursal.", "Validación", 
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombreSucursal.Focus();
                return false;
            }

            return true;
        }
    }
}
