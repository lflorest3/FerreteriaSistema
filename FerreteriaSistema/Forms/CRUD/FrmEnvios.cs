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
    /// Formulario CRUD para la gestión de Envíos
    /// Incluye ComboBox de Ventas
    /// </summary>
    public partial class FrmEnvios : Form
    {
        private CN_Envio cnEnvio = new CN_Envio();
        private CN_Venta cnVenta = new CN_Venta();
        private bool modoEdicion = false;
        private int codEnvioSeleccionado = 0;

        private ComboBox cmbVenta;
        private TextBox txtDireccionEnvio;
        private TextBox txtTransportista;
        private NumericUpDown nudCostoEnvio;
        private ComboBox cmbEstadoEnvio;
        private DateTimePicker dtpFechaEnvio;
        private DataGridView dgvEnvios;
        private Button btnGuardar;
        private Button btnEditar;
        private Button btnEliminar;

        public FrmEnvios()
        {
            InitializeComponent();
            this.Text = "Gestión de Envíos";
            this.StartPosition = FormStartPosition.CenterParent;
            CargarComboBoxes();
            CargarDatos();
        }

        private void InitializeComponent()
        {
            Panel pnlPrincipal = new Panel();
            pnlPrincipal.Dock = DockStyle.Fill;
            pnlPrincipal.BackColor = Color.White;

            dgvEnvios = new DataGridView();
            dgvEnvios.Name = "dgvEnvios";
            dgvEnvios.Dock = DockStyle.Fill;
            dgvEnvios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEnvios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEnvios.ReadOnly = true;
            dgvEnvios.AllowUserToAddRows = false;
            dgvEnvios.BackgroundColor = Color.White;
            dgvEnvios.BorderStyle = BorderStyle.None;
            dgvEnvios.CellClick += DgvEnvios_CellClick;

            Panel pnlControles = new Panel();
            pnlControles.Dock = DockStyle.Top;
            pnlControles.Height = 400;
            pnlControles.BackColor = Color.FromArgb(240, 240, 240);
            pnlControles.Padding = new Padding(20);

            Label lblVenta = new Label { Text = "Venta:", Location = new Point(20, 20), AutoSize = true, Font = new Font("Segoe UI", 10) };
            cmbVenta = new ComboBox { Location = new Point(20, 45), Size = new Size(300, 25), Font = new Font("Segoe UI", 10), DropDownStyle = ComboBoxStyle.DropDownList };

            Label lblDireccionEnvio = new Label { Text = "Dirección de Envío:", Location = new Point(20, 80), AutoSize = true, Font = new Font("Segoe UI", 10) };
            txtDireccionEnvio = new TextBox { Location = new Point(20, 105), Size = new Size(400, 25), Font = new Font("Segoe UI", 10) };

            Label lblVehiculoAsignado = new Label { Text = "Vehículo Asignado:", Location = new Point(440, 80), AutoSize = true, Font = new Font("Segoe UI", 10) };
            txtTransportista = new TextBox { Location = new Point(440, 105), Size = new Size(250, 25), Font = new Font("Segoe UI", 10) };
            txtTransportista.Name = "txtVehiculoAsignado";

            Label lblCostoEnvio = new Label { Text = "Costo de Envío:", Location = new Point(20, 140), AutoSize = true, Font = new Font("Segoe UI", 10) };
            nudCostoEnvio = new NumericUpDown { Location = new Point(20, 165), Size = new Size(150, 25), Font = new Font("Segoe UI", 10), 
                DecimalPlaces = 2, Minimum = 0, Maximum = 999999, Value = 0 };

            Label lblEstadoEnvio = new Label { Text = "Estado:", Location = new Point(190, 140), AutoSize = true, Font = new Font("Segoe UI", 10) };
            cmbEstadoEnvio = new ComboBox { Location = new Point(190, 165), Size = new Size(200, 25), Font = new Font("Segoe UI", 10), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbEstadoEnvio.Items.AddRange(new string[] { "Pendiente", "En Tránsito", "En Ruta", "Entregado", "Cancelado" });

            Label lblFechaEnvio = new Label { Text = "Fecha de Envío:", Location = new Point(20, 200), AutoSize = true, Font = new Font("Segoe UI", 10) };
            dtpFechaEnvio = new DateTimePicker { Location = new Point(20, 225), Size = new Size(200, 25), Font = new Font("Segoe UI", 10), 
                Format = DateTimePickerFormat.Short };

            Button btnNuevo = new Button { Text = "Nuevo", Location = new Point(450, 315), Size = new Size(90, 35), 
                BackColor = Color.FromArgb(0, 153, 0), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnNuevo.FlatAppearance.BorderSize = 0;
            btnNuevo.Click += (s, e) => { LimpiarCampos(); modoEdicion = false; cmbVenta.Focus(); };

            btnGuardar = new Button { Text = "Guardar", Location = new Point(550, 315), Size = new Size(90, 35), 
                BackColor = Color.FromArgb(0, 102, 204), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.Click += BtnGuardar_Click;

            btnEditar = new Button { Text = "Editar", Location = new Point(650, 315), Size = new Size(90, 35), 
                BackColor = Color.FromArgb(255, 153, 0), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnEditar.FlatAppearance.BorderSize = 0;
            btnEditar.Click += BtnEditar_Click;

            btnEliminar = new Button { Text = "Eliminar", Location = new Point(750, 315), Size = new Size(90, 35), 
                BackColor = Color.FromArgb(204, 0, 0), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnEliminar.FlatAppearance.BorderSize = 0;
            btnEliminar.Click += BtnEliminar_Click;

            Button btnCancelar = new Button { Text = "Cancelar", Location = new Point(850, 315), Size = new Size(90, 35), 
                BackColor = Color.Gray, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.Click += (s, e) => { LimpiarCampos(); modoEdicion = false; };

            pnlControles.Controls.AddRange(new Control[] { lblVenta, cmbVenta, lblDireccionEnvio, txtDireccionEnvio, 
                lblVehiculoAsignado, txtTransportista, lblCostoEnvio, nudCostoEnvio, lblEstadoEnvio, cmbEstadoEnvio, 
                lblFechaEnvio, dtpFechaEnvio, btnNuevo, btnGuardar, btnEditar, btnEliminar, btnCancelar });

            Panel pnlDatos = new Panel { Dock = DockStyle.Fill };
            pnlDatos.Controls.Add(dgvEnvios);

            pnlPrincipal.Controls.Add(pnlDatos);
            pnlPrincipal.Controls.Add(pnlControles);
            this.Controls.Add(pnlPrincipal);
        }

        private void CargarComboBoxes()
        {
            try
            {
                DataTable dtVentas = cnVenta.Listar();
                cmbVenta.DisplayMember = "Nombre_Cliente";
                cmbVenta.ValueMember = "Cod_Venta";
                cmbVenta.DataSource = dtVentas;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar ventas: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarDatos()
        {
            try
            {
                DataTable dt = cnEnvio.Listar();
                dgvEnvios.DataSource = dt;
                dgvEnvios.Columns["Cod_Envio"].Visible = false;
                dgvEnvios.Columns["Cod_Venta"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvEnvios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvEnvios.Rows[e.RowIndex];
                codEnvioSeleccionado = Convert.ToInt32(fila.Cells["Cod_Envio"].Value);
                
                int codVenta = Convert.ToInt32(fila.Cells["Cod_Venta"].Value);
                for (int i = 0; i < cmbVenta.Items.Count; i++)
                {
                    DataRowView row = (DataRowView)cmbVenta.Items[i];
                    if (Convert.ToInt32(row["Cod_Venta"]) == codVenta)
                    {
                        cmbVenta.SelectedIndex = i;
                        break;
                    }
                }

                txtDireccionEnvio.Text = fila.Cells["Direccion_Envio"].Value?.ToString() ?? "";
                txtTransportista.Text = fila.Cells["Vehiculo_Asignado"].Value?.ToString() ?? "";
                nudCostoEnvio.Value = Convert.ToDecimal(fila.Cells["Costo_Envio"].Value);
                
                string estado = fila.Cells["Estado"].Value?.ToString() ?? "";
                int index = cmbEstadoEnvio.Items.IndexOf(estado);
                if (index >= 0) cmbEstadoEnvio.SelectedIndex = index;
                
                dtpFechaEnvio.Value = Convert.ToDateTime(fila.Cells["Fecha_Envio"].Value);
            }
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (ValidarDatos())
                {
                    EEnvio envio = new EEnvio();
                    envio.Cod_Venta = Convert.ToInt32(cmbVenta.SelectedValue);
                    envio.Direccion_Envio = txtDireccionEnvio.Text.Trim();
                    envio.Vehiculo_Asignado = txtTransportista.Text.Trim();
                    envio.Costo_Envio = nudCostoEnvio.Value;
                    envio.Estado = cmbEstadoEnvio.SelectedItem?.ToString() ?? "";
                    envio.Fecha_Envio = dtpFechaEnvio.Value.Date;
                    envio.Usuario_Auditoria = SesionUsuario.UsuarioActual?.Nombre_Usuario ?? "Sistema";

                    bool resultado = false;
                    if (modoEdicion)
                    {
                        envio.Cod_Envio = codEnvioSeleccionado;
                        resultado = cnEnvio.Actualizar(envio);
                    }
                    else
                    {
                        resultado = cnEnvio.Insertar(envio);
                    }

                    if (resultado)
                    {
                        MessageBox.Show("Envío guardado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            if (codEnvioSeleccionado > 0)
            {
                modoEdicion = true;
                cmbVenta.Focus();
            }
            else
            {
                MessageBox.Show("Debe seleccionar un envío para editar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (codEnvioSeleccionado > 0)
            {
                if (MessageBox.Show("¿Está seguro de eliminar este envío?", "Confirmar Eliminación", 
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        if (cnEnvio.Eliminar(codEnvioSeleccionado))
                        {
                            MessageBox.Show("Envío eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                MessageBox.Show("Debe seleccionar un envío para eliminar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LimpiarCampos()
        {
            codEnvioSeleccionado = 0;
            cmbVenta.SelectedIndex = -1;
            txtDireccionEnvio.Clear();
            txtTransportista.Clear();
            nudCostoEnvio.Value = 0;
            cmbEstadoEnvio.SelectedIndex = -1;
            dtpFechaEnvio.Value = DateTime.Now;
        }

        private bool ValidarDatos()
        {
            if (cmbVenta.SelectedIndex < 0)
            {
                MessageBox.Show("Debe seleccionar una venta.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbVenta.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtDireccionEnvio.Text))
            {
                MessageBox.Show("Debe ingresar la dirección de envío.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDireccionEnvio.Focus();
                return false;
            }

            if (nudCostoEnvio.Value < 0)
            {
                MessageBox.Show("El costo de envío no puede ser negativo.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudCostoEnvio.Focus();
                return false;
            }

            if (cmbEstadoEnvio.SelectedIndex < 0)
            {
                MessageBox.Show("Debe seleccionar un estado de envío.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbEstadoEnvio.Focus();
                return false;
            }

            return true;
        }
    }
}
