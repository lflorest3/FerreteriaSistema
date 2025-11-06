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
    /// Formulario CRUD para la gestión de Pagos de Clientes
    /// Incluye ComboBox de Ventas y recuperación automática de monto
    /// </summary>
    public partial class FrmPagosClientes : Form
    {
        private CN_PagoCliente cnPagoCliente = new CN_PagoCliente();
        private CN_Venta cnVenta = new CN_Venta();
        private bool modoEdicion = false;
        private int codPagoClienteSeleccionado = 0;

        private ComboBox cmbVenta;
        private DateTimePicker dtpFecha;
        private NumericUpDown nudMonto;
        private ComboBox cmbMetodoPago;
        private TextBox txtReferenciaPago;
        private Label lblTotalVenta;
        private CheckBox chkEstado;
        private DataGridView dgvPagosClientes;
        private Button btnGuardar;
        private Button btnEditar;
        private Button btnEliminar;

        public FrmPagosClientes()
        {
            InitializeComponent();
            this.Text = "Gestión de Pagos de Clientes";
            this.StartPosition = FormStartPosition.CenterParent;
            CargarComboBoxes();
            CargarDatos();
        }

        private void InitializeComponent()
        {
            Panel pnlPrincipal = new Panel();
            pnlPrincipal.Dock = DockStyle.Fill;
            pnlPrincipal.BackColor = Color.White;

            dgvPagosClientes = new DataGridView();
            dgvPagosClientes.Name = "dgvPagosClientes";
            dgvPagosClientes.Dock = DockStyle.Fill;
            dgvPagosClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPagosClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPagosClientes.ReadOnly = true;
            dgvPagosClientes.AllowUserToAddRows = false;
            dgvPagosClientes.BackgroundColor = Color.White;
            dgvPagosClientes.BorderStyle = BorderStyle.None;
            dgvPagosClientes.CellClick += DgvPagosClientes_CellClick;

            Panel pnlControles = new Panel();
            pnlControles.Dock = DockStyle.Top;
            pnlControles.Height = 350;
            pnlControles.BackColor = Color.FromArgb(240, 240, 240);
            pnlControles.Padding = new Padding(20);

            Label lblVenta = new Label { Text = "Venta:", Location = new Point(20, 20), AutoSize = true, Font = new Font("Segoe UI", 10) };
            cmbVenta = new ComboBox { Location = new Point(20, 45), Size = new Size(300, 25), Font = new Font("Segoe UI", 10), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbVenta.SelectedIndexChanged += CmbVenta_SelectedIndexChanged;

            Label lblTotalVentaLabel = new Label { Text = "Total de la Venta:", Location = new Point(340, 20), AutoSize = true, Font = new Font("Segoe UI", 10) };
            lblTotalVenta = new Label { Text = "Q0.00", Location = new Point(340, 45), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Color.FromArgb(0, 102, 204) };

            Label lblFecha = new Label { Text = "Fecha de Pago:", Location = new Point(20, 80), AutoSize = true, Font = new Font("Segoe UI", 10) };
            dtpFecha = new DateTimePicker { Location = new Point(20, 105), Size = new Size(200, 25), Font = new Font("Segoe UI", 10), Format = DateTimePickerFormat.Short };

            Label lblMonto = new Label { Text = "Monto:", Location = new Point(240, 80), AutoSize = true, Font = new Font("Segoe UI", 10) };
            nudMonto = new NumericUpDown { Location = new Point(240, 105), Size = new Size(150, 25), Font = new Font("Segoe UI", 10), 
                DecimalPlaces = 2, Minimum = 0, Maximum = 999999, Value = 0 };

            Label lblMetodoPago = new Label { Text = "Método de Pago:", Location = new Point(20, 140), AutoSize = true, Font = new Font("Segoe UI", 10) };
            cmbMetodoPago = new ComboBox { Location = new Point(20, 165), Size = new Size(200, 25), Font = new Font("Segoe UI", 10), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbMetodoPago.Items.AddRange(new string[] { "Efectivo", "Tarjeta", "Transferencia", "Cheque" });

            Label lblReferenciaPago = new Label { Text = "Referencia de Pago:", Location = new Point(240, 140), AutoSize = true, Font = new Font("Segoe UI", 10) };
            txtReferenciaPago = new TextBox { Location = new Point(240, 165), Size = new Size(200, 25), Font = new Font("Segoe UI", 10) };

            chkEstado = new CheckBox { Text = "Activo", Location = new Point(20, 200), Checked = true, Font = new Font("Segoe UI", 10) };

            Button btnNuevo = new Button { Text = "Nuevo", Location = new Point(450, 265), Size = new Size(90, 35), 
                BackColor = Color.FromArgb(0, 153, 0), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnNuevo.FlatAppearance.BorderSize = 0;
            btnNuevo.Click += (s, e) => { LimpiarCampos(); modoEdicion = false; cmbVenta.Focus(); };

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

            pnlControles.Controls.AddRange(new Control[] { lblVenta, cmbVenta, lblTotalVentaLabel, lblTotalVenta, 
                lblFecha, dtpFecha, lblMonto, nudMonto, lblMetodoPago, cmbMetodoPago, lblReferenciaPago, txtReferenciaPago, 
                chkEstado, btnNuevo, btnGuardar, btnEditar, btnEliminar, btnCancelar });

            Panel pnlDatos = new Panel { Dock = DockStyle.Fill };
            pnlDatos.Controls.Add(dgvPagosClientes);

            pnlPrincipal.Controls.Add(pnlDatos);
            pnlPrincipal.Controls.Add(pnlControles);
            this.Controls.Add(pnlPrincipal);
        }

        private void CmbVenta_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbVenta.SelectedIndex >= 0 && !modoEdicion)
            {
                try
                {
                    int codVenta = Convert.ToInt32(cmbVenta.SelectedValue);
                    decimal montoVenta = cnPagoCliente.ObtenerMontoVenta(codVenta);
                    lblTotalVenta.Text = $"Q{montoVenta:N2}";
                    nudMonto.Value = montoVenta;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al obtener monto de venta: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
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
                DataTable dt = cnPagoCliente.Listar();
                dgvPagosClientes.DataSource = dt;
                dgvPagosClientes.Columns["Cod_Pago_Cliente"].Visible = false;
                dgvPagosClientes.Columns["Cod_Venta"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvPagosClientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvPagosClientes.Rows[e.RowIndex];
                codPagoClienteSeleccionado = Convert.ToInt32(fila.Cells["Cod_Pago_Cliente"].Value);
                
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

                dtpFecha.Value = Convert.ToDateTime(fila.Cells["Fecha"].Value);
                nudMonto.Value = Convert.ToDecimal(fila.Cells["Monto"].Value);
                
                string metodoPago = fila.Cells["Metodo_Pago"].Value?.ToString() ?? "";
                int index = cmbMetodoPago.Items.IndexOf(metodoPago);
                if (index >= 0) cmbMetodoPago.SelectedIndex = index;
                
                txtReferenciaPago.Text = fila.Cells["Referencia_Pago"].Value?.ToString() ?? "";
                chkEstado.Checked = Convert.ToBoolean(fila.Cells["Estado"].Value);
            }
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (ValidarDatos())
                {
                    EPagoCliente pago = new EPagoCliente();
                    pago.Cod_Venta = Convert.ToInt32(cmbVenta.SelectedValue);
                    pago.Fecha = dtpFecha.Value.Date;
                    pago.Monto = nudMonto.Value;
                    pago.Metodo_Pago = cmbMetodoPago.SelectedItem?.ToString() ?? "";
                    pago.Referencia_Pago = txtReferenciaPago.Text.Trim();
                    pago.Estado = chkEstado.Checked;
                    pago.Usuario_Auditoria = SesionUsuario.UsuarioActual?.Nombre_Usuario ?? "Sistema";

                    bool resultado = false;
                    if (modoEdicion)
                    {
                        pago.Cod_Pago_Cliente = codPagoClienteSeleccionado;
                        resultado = cnPagoCliente.Actualizar(pago);
                    }
                    else
                    {
                        resultado = cnPagoCliente.Insertar(pago);
                    }

                    if (resultado)
                    {
                        MessageBox.Show("Pago de cliente guardado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            if (codPagoClienteSeleccionado > 0)
            {
                modoEdicion = true;
                cmbVenta.Focus();
            }
            else
            {
                MessageBox.Show("Debe seleccionar un pago para editar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (codPagoClienteSeleccionado > 0)
            {
                if (MessageBox.Show("¿Está seguro de eliminar este pago?", "Confirmar Eliminación", 
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        if (cnPagoCliente.Eliminar(codPagoClienteSeleccionado))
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
            codPagoClienteSeleccionado = 0;
            cmbVenta.SelectedIndex = -1;
            dtpFecha.Value = DateTime.Now;
            nudMonto.Value = 0;
            cmbMetodoPago.SelectedIndex = -1;
            txtReferenciaPago.Clear();
            lblTotalVenta.Text = "Q0.00";
            chkEstado.Checked = true;
        }

        private bool ValidarDatos()
        {
            if (cmbVenta.SelectedIndex < 0)
            {
                MessageBox.Show("Debe seleccionar una venta.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbVenta.Focus();
                return false;
            }

            if (nudMonto.Value <= 0)
            {
                MessageBox.Show("El monto debe ser mayor a cero.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudMonto.Focus();
                return false;
            }

            if (cmbMetodoPago.SelectedIndex < 0)
            {
                MessageBox.Show("Debe seleccionar un método de pago.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbMetodoPago.Focus();
                return false;
            }

            return true;
        }
    }
}
