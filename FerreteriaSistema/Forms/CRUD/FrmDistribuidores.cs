using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using CapaNegocio;
using CapaEntidades;

namespace CapaPresentacion.Forms.CRUD
{
    /// <summary>
    /// Formulario CRUD para la gestión de Distribuidores
    /// </summary>
    public partial class FrmDistribuidores : Form
    {
        private CN_Distribuidor cnDistribuidor = new CN_Distribuidor();
        private bool modoEdicion = false;
        private int codDistribuidorSeleccionado = 0;

        private TextBox txtNombreDistribuidor;
        private TextBox txtTelefono;
        private TextBox txtCorreo;
        private TextBox txtDireccion;
        private CheckBox chkEstado;
        private DataGridView dgvDistribuidores;
        private Button btnGuardar;
        private Button btnEditar;
        private Button btnEliminar;

        public FrmDistribuidores()
        {
            InitializeComponent();
            this.Text = "Gestión de Distribuidores";
            this.StartPosition = FormStartPosition.CenterParent;
            CargarDatos();
        }

        private void InitializeComponent()
        {
            Panel pnlPrincipal = new Panel();
            pnlPrincipal.Dock = DockStyle.Fill;
            pnlPrincipal.BackColor = Color.White;

            dgvDistribuidores = new DataGridView();
            dgvDistribuidores.Name = "dgvDistribuidores";
            dgvDistribuidores.Dock = DockStyle.Fill;
            dgvDistribuidores.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDistribuidores.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDistribuidores.ReadOnly = true;
            dgvDistribuidores.AllowUserToAddRows = false;
            dgvDistribuidores.BackgroundColor = Color.White;
            dgvDistribuidores.BorderStyle = BorderStyle.None;
            dgvDistribuidores.CellClick += DgvDistribuidores_CellClick;

            Panel pnlControles = new Panel();
            pnlControles.Dock = DockStyle.Top;
            pnlControles.Height = 300;
            pnlControles.BackColor = Color.FromArgb(240, 240, 240);
            pnlControles.Padding = new Padding(20);

            Label lblNombreDistribuidor = new Label { Text = "Nombre del Distribuidor:", Location = new Point(20, 20), AutoSize = true, Font = new Font("Segoe UI", 10) };
            txtNombreDistribuidor = new TextBox { Location = new Point(20, 45), Size = new Size(300, 25), Font = new Font("Segoe UI", 10) };

            Label lblTelefono = new Label { Text = "Teléfono:", Location = new Point(20, 80), AutoSize = true, Font = new Font("Segoe UI", 10) };
            txtTelefono = new TextBox { Location = new Point(20, 105), Size = new Size(200, 25), Font = new Font("Segoe UI", 10) };

            Label lblCorreo = new Label { Text = "Correo:", Location = new Point(240, 80), AutoSize = true, Font = new Font("Segoe UI", 10) };
            txtCorreo = new TextBox { Location = new Point(240, 105), Size = new Size(250, 25), Font = new Font("Segoe UI", 10) };

            Label lblDireccion = new Label { Text = "Dirección:", Location = new Point(20, 140), AutoSize = true, Font = new Font("Segoe UI", 10) };
            txtDireccion = new TextBox { Location = new Point(20, 165), Size = new Size(400, 25), Font = new Font("Segoe UI", 10) };

            chkEstado = new CheckBox { Text = "Activo", Location = new Point(20, 200), Checked = true, Font = new Font("Segoe UI", 10) };

            Button btnNuevo = new Button { Text = "Nuevo", Location = new Point(450, 200), Size = new Size(90, 35), 
                BackColor = Color.FromArgb(0, 153, 0), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnNuevo.FlatAppearance.BorderSize = 0;
            btnNuevo.Click += (s, e) => { LimpiarCampos(); modoEdicion = false; txtNombreDistribuidor.Focus(); };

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

            pnlControles.Controls.AddRange(new Control[] { lblNombreDistribuidor, txtNombreDistribuidor, lblTelefono, txtTelefono, 
                lblCorreo, txtCorreo, lblDireccion, txtDireccion, chkEstado, btnNuevo, btnGuardar, btnEditar, btnEliminar, btnCancelar });

            Panel pnlDatos = new Panel { Dock = DockStyle.Fill };
            pnlDatos.Controls.Add(dgvDistribuidores);

            pnlPrincipal.Controls.Add(pnlDatos);
            pnlPrincipal.Controls.Add(pnlControles);
            this.Controls.Add(pnlPrincipal);
        }

        private void CargarDatos()
        {
            try
            {
                DataTable dt = cnDistribuidor.Listar();
                dgvDistribuidores.DataSource = dt;
                dgvDistribuidores.Columns["Cod_Distribuidor"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvDistribuidores_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvDistribuidores.Rows[e.RowIndex];
                codDistribuidorSeleccionado = Convert.ToInt32(fila.Cells["Cod_Distribuidor"].Value);
                txtNombreDistribuidor.Text = fila.Cells["Nombre_Distribuidor"].Value.ToString();
                txtTelefono.Text = fila.Cells["Telefono"].Value?.ToString() ?? "";
                txtCorreo.Text = fila.Cells["Correo"].Value?.ToString() ?? "";
                txtDireccion.Text = fila.Cells["Direccion"].Value?.ToString() ?? "";
                chkEstado.Checked = Convert.ToBoolean(fila.Cells["Estado"].Value);
            }
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (ValidarDatos())
                {
                    EDistribuidor distribuidor = new EDistribuidor();
                    distribuidor.Nombre_Distribuidor = txtNombreDistribuidor.Text.Trim();
                    distribuidor.Telefono = txtTelefono.Text.Trim();
                    distribuidor.Correo = txtCorreo.Text.Trim();
                    distribuidor.Direccion = txtDireccion.Text.Trim();
                    distribuidor.Estado = chkEstado.Checked;
                    distribuidor.Usuario_Auditoria = SesionUsuario.UsuarioActual?.Nombre_Usuario ?? "Sistema";

                    bool resultado = false;
                    if (modoEdicion)
                    {
                        distribuidor.Cod_Distribuidor = codDistribuidorSeleccionado;
                        resultado = cnDistribuidor.Actualizar(distribuidor);
                    }
                    else
                    {
                        resultado = cnDistribuidor.Insertar(distribuidor);
                    }

                    if (resultado)
                    {
                        MessageBox.Show("Distribuidor guardado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            if (codDistribuidorSeleccionado > 0)
            {
                modoEdicion = true;
                txtNombreDistribuidor.Focus();
            }
            else
            {
                MessageBox.Show("Debe seleccionar un distribuidor para editar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (codDistribuidorSeleccionado > 0)
            {
                if (MessageBox.Show("¿Está seguro de eliminar este distribuidor?", "Confirmar Eliminación", 
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        if (cnDistribuidor.Eliminar(codDistribuidorSeleccionado))
                        {
                            MessageBox.Show("Distribuidor eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                MessageBox.Show("Debe seleccionar un distribuidor para eliminar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LimpiarCampos()
        {
            codDistribuidorSeleccionado = 0;
            txtNombreDistribuidor.Clear();
            txtTelefono.Clear();
            txtCorreo.Clear();
            txtDireccion.Clear();
            chkEstado.Checked = true;
        }

        private bool ValidarDatos()
        {
            if (string.IsNullOrWhiteSpace(txtNombreDistribuidor.Text))
            {
                MessageBox.Show("Debe ingresar el nombre del distribuidor.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombreDistribuidor.Focus();
                return false;
            }
            return true;
        }
    }
}
