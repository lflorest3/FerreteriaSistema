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
    /// Formulario CRUD para la gestión de Ventas
    /// Incluye ComboBox de Clientes y Sucursales
    /// Total_Venta se calcula automáticamente desde Detalle_Ventas
    /// </summary>
    public partial class FrmVentas : Form
    {
        private CN_Venta cnVenta = new CN_Venta();
        private CN_Cliente cnCliente = new CN_Cliente();
        private CN_Sucursal cnSucursal = new CN_Sucursal();
        private bool modoEdicion = false;
        private int codVentaSeleccionado = 0;

        private ComboBox cmbCliente;
        private ComboBox cmbSucursal;
        private DateTimePicker dtpFechaVenta;
        private ComboBox cmbMetodoPago;
        private Label lblTotalVenta;
        private CheckBox chkEstado;
        private DataGridView dgvVentas;
        private Button btnGuardar;
        private Button btnEditar;
        private Button btnEliminar;
        private Button btnDetalleVenta;

        public FrmVentas()
        {
            InitializeComponent();
            this.Text = "Gestión de Ventas";
            this.StartPosition = FormStartPosition.CenterParent;
            CargarComboBoxes();
            CargarDatos();
        }

        private void InitializeComponent()
        {
            Panel pnlPrincipal = new Panel();
            pnlPrincipal.Dock = DockStyle.Fill;
            pnlPrincipal.BackColor = Color.White;

            dgvVentas = new DataGridView();
            dgvVentas.Name = "dgvVentas";
            dgvVentas.Dock = DockStyle.Fill;
            dgvVentas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvVentas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvVentas.ReadOnly = true;
            dgvVentas.AllowUserToAddRows = false;
            dgvVentas.BackgroundColor = Color.White;
            dgvVentas.BorderStyle = BorderStyle.None;
            dgvVentas.CellClick += DgvVentas_CellClick;

            Panel pnlControles = new Panel();
            pnlControles.Dock = DockStyle.Top;
            pnlControles.Height = 350;
            pnlControles.BackColor = Color.FromArgb(240, 240, 240);
            pnlControles.Padding = new Padding(20);

            Label lblCliente = new Label { Text = "Cliente:", Location = new Point(20, 20), AutoSize = true, Font = new Font("Segoe UI", 10) };
            cmbCliente = new ComboBox { Location = new Point(20, 45), Size = new Size(300, 25), Font = new Font("Segoe UI", 10), DropDownStyle = ComboBoxStyle.DropDownList };

            Label lblSucursal = new Label { Text = "Sucursal:", Location = new Point(340, 20), AutoSize = true, Font = new Font("Segoe UI", 10) };
            cmbSucursal = new ComboBox { Location = new Point(340, 45), Size = new Size(250, 25), Font = new Font("Segoe UI", 10), DropDownStyle = ComboBoxStyle.DropDownList };

            Label lblFechaVenta = new Label { Text = "Fecha de Venta:", Location = new Point(20, 80), AutoSize = true, Font = new Font("Segoe UI", 10) };
            dtpFechaVenta = new DateTimePicker { Location = new Point(20, 105), Size = new Size(200, 25), Font = new Font("Segoe UI", 10), 
                Format = DateTimePickerFormat.Short };

            Label lblMetodoPago = new Label { Text = "Método de Pago:", Location = new Point(240, 80), AutoSize = true, Font = new Font("Segoe UI", 10) };
            cmbMetodoPago = new ComboBox { Location = new Point(240, 105), Size = new Size(200, 25), Font = new Font("Segoe UI", 10), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbMetodoPago.Items.AddRange(new string[] { "Efectivo", "Tarjeta", "Transferencia", "Cheque" });

            Label lblTotal = new Label { Text = "Total Venta:", Location = new Point(20, 140), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            lblTotalVenta = new Label { Text = "Q0.00", Location = new Point(20, 165), AutoSize = true, Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = Color.FromArgb(0, 102, 204) };
            Label lblTotalInfo = new Label { Text = "(Se calcula automáticamente desde Detalle de Ventas)", Location = new Point(120, 165), 
                AutoSize = true, Font = new Font("Segoe UI", 8), ForeColor = Color.Gray };

            chkEstado = new CheckBox { Text = "Activo", Location = new Point(20, 200), Checked = true, Font = new Font("Segoe UI", 10) };

            Button btnNuevo = new Button { Text = "Nuevo", Location = new Point(450, 265), Size = new Size(90, 35), 
                BackColor = Color.FromArgb(0, 153, 0), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnNuevo.FlatAppearance.BorderSize = 0;
            btnNuevo.Click += (s, e) => { LimpiarCampos(); modoEdicion = false; cmbCliente.Focus(); };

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

            btnDetalleVenta = new Button { Text = "Detalle Venta", Location = new Point(850, 265), Size = new Size(110, 35), 
                BackColor = Color.FromArgb(153, 51, 255), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnDetalleVenta.FlatAppearance.BorderSize = 0;
            btnDetalleVenta.Click += BtnDetalleVenta_Click;

            Button btnCancelar = new Button { Text = "Cancelar", Location = new Point(970, 265), Size = new Size(90, 35), 
                BackColor = Color.Gray, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.Click += (s, e) => { LimpiarCampos(); modoEdicion = false; };

            pnlControles.Controls.AddRange(new Control[] { lblCliente, cmbCliente, lblSucursal, cmbSucursal, lblFechaVenta, dtpFechaVenta, 
                lblMetodoPago, cmbMetodoPago, lblTotal, lblTotalVenta, lblTotalInfo, chkEstado, 
                btnNuevo, btnGuardar, btnEditar, btnEliminar, btnDetalleVenta, btnCancelar });

            Panel pnlDatos = new Panel { Dock = DockStyle.Fill };
            pnlDatos.Controls.Add(dgvVentas);

            pnlPrincipal.Controls.Add(pnlDatos);
            pnlPrincipal.Controls.Add(pnlControles);
            this.Controls.Add(pnlPrincipal);
        }

        private void CargarComboBoxes()
        {
            try
            {
                // Cargar Clientes
                DataTable dtClientes = cnCliente.Listar();
                cmbCliente.DisplayMember = "Nombres";
                cmbCliente.ValueMember = "Cod_Cliente";
                cmbCliente.DataSource = dtClientes;

                // Cargar Sucursales
                DataTable dtSucursales = cnSucursal.Listar();
                cmbSucursal.DisplayMember = "Nombre_Sucursal";
                cmbSucursal.ValueMember = "Cod_Sucursal";
                cmbSucursal.DataSource = dtSucursales;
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
                DataTable dt = cnVenta.Listar();
                dgvVentas.DataSource = dt;
                dgvVentas.Columns["Cod_Venta"].Visible = false;
                dgvVentas.Columns["Cod_Cliente"].Visible = false;
                dgvVentas.Columns["Cod_Sucursal"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvVentas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvVentas.Rows[e.RowIndex];
                codVentaSeleccionado = Convert.ToInt32(fila.Cells["Cod_Venta"].Value);
                
                int codCliente = Convert.ToInt32(fila.Cells["Cod_Cliente"].Value);
                for (int i = 0; i < cmbCliente.Items.Count; i++)
                {
                    DataRowView row = (DataRowView)cmbCliente.Items[i];
                    if (Convert.ToInt32(row["Cod_Cliente"]) == codCliente)
                    {
                        cmbCliente.SelectedIndex = i;
                        break;
                    }
                }

                int codSucursal = Convert.ToInt32(fila.Cells["Cod_Sucursal"].Value);
                for (int i = 0; i < cmbSucursal.Items.Count; i++)
                {
                    DataRowView row = (DataRowView)cmbSucursal.Items[i];
                    if (Convert.ToInt32(row["Cod_Sucursal"]) == codSucursal)
                    {
                        cmbSucursal.SelectedIndex = i;
                        break;
                    }
                }

                dtpFechaVenta.Value = Convert.ToDateTime(fila.Cells["Fecha_Venta"].Value);
                
                string metodoPago = fila.Cells["Metodo_Pago"].Value?.ToString() ?? "";
                int index = cmbMetodoPago.Items.IndexOf(metodoPago);
                if (index >= 0) cmbMetodoPago.SelectedIndex = index;
                
                decimal totalVenta = Convert.ToDecimal(fila.Cells["Total_Venta"].Value);
                lblTotalVenta.Text = $"Q{totalVenta:N2}";
                
                chkEstado.Checked = Convert.ToBoolean(fila.Cells["Estado"].Value);
            }
        }

        private void BtnDetalleVenta_Click(object sender, EventArgs e)
        {
            if (codVentaSeleccionado > 0)
            {
                try
                {
                    FrmDetalleVentas frmDetalle = new FrmDetalleVentas();
                    frmDetalle.ShowDialog();
                    CargarDatos(); // Recargar para actualizar el total
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al abrir detalle de venta: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Debe seleccionar una venta para ver su detalle.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (ValidarDatos())
                {
                    EVenta venta = new EVenta();
                    venta.Cod_Cliente = Convert.ToInt32(cmbCliente.SelectedValue);
                    venta.Cod_Sucursal = Convert.ToInt32(cmbSucursal.SelectedValue);
                    venta.Fecha_Venta = dtpFechaVenta.Value.Date;
                    venta.Metodo_Pago = cmbMetodoPago.SelectedItem?.ToString() ?? "";
                    venta.Total_Venta = 0; // Se calcula automáticamente desde Detalle_Ventas
                    venta.Estado = chkEstado.Checked;
                    venta.Usuario_Auditoria = SesionUsuario.UsuarioActual?.Nombre_Usuario ?? "Sistema";

                    bool resultado = false;
                    if (modoEdicion)
                    {
                        venta.Cod_Venta = codVentaSeleccionado;
                        resultado = cnVenta.Actualizar(venta);
                    }
                    else
                    {
                        resultado = cnVenta.Insertar(venta);
                    }

                    if (resultado)
                    {
                        MessageBox.Show("Venta guardada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            if (codVentaSeleccionado > 0)
            {
                modoEdicion = true;
                cmbCliente.Focus();
            }
            else
            {
                MessageBox.Show("Debe seleccionar una venta para editar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (codVentaSeleccionado > 0)
            {
                if (MessageBox.Show("¿Está seguro de eliminar esta venta? Esto también eliminará sus detalles.", "Confirmar Eliminación", 
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        if (cnVenta.Eliminar(codVentaSeleccionado))
                        {
                            MessageBox.Show("Venta eliminada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                MessageBox.Show("Debe seleccionar una venta para eliminar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LimpiarCampos()
        {
            codVentaSeleccionado = 0;
            cmbCliente.SelectedIndex = -1;
            cmbSucursal.SelectedIndex = -1;
            dtpFechaVenta.Value = DateTime.Now;
            cmbMetodoPago.SelectedIndex = -1;
            lblTotalVenta.Text = "Q0.00";
            chkEstado.Checked = true;
        }

        private bool ValidarDatos()
        {
            if (cmbCliente.SelectedIndex < 0)
            {
                MessageBox.Show("Debe seleccionar un cliente.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbCliente.Focus();
                return false;
            }

            if (cmbSucursal.SelectedIndex < 0)
            {
                MessageBox.Show("Debe seleccionar una sucursal.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbSucursal.Focus();
                return false;
            }

            if (cmbMetodoPago.SelectedIndex < 0)
            {
                MessageBox.Show("Debe seleccionar un método de pago.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbMetodoPago.Focus();
                return false;
            }

            if (dtpFechaVenta.Value.Date > DateTime.Now.Date)
            {
                MessageBox.Show("La fecha de venta no puede ser mayor a la fecha actual.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpFechaVenta.Focus();
                return false;
            }

            return true;
        }
    }
}
