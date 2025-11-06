using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using CapaNegocio;
using CapaDatos;
using CapaEntidades;

namespace CapaPresentacion.Forms.CRUD
{
    /// <summary>
    /// Formulario CRUD para la gestión de Detalle de Ventas
    /// Con cálculo automático de descuentos, impuestos y totales
    /// </summary>
    public partial class FrmDetalleVentas : Form
    {
        private CN_DetalleVenta cnDetalleVenta = new CN_DetalleVenta();
        private CD_Venta cdVenta = new CD_Venta();
        private CD_Material cdMaterial = new CD_Material();
        private bool modoEdicion = false;
        private int codDetalleVentaSeleccionado = 0;
        private int codVentaActual = 0;

        private ComboBox cmbVenta;
        private ComboBox cmbMaterial;
        private TextBox txtCantidad;
        private TextBox txtPrecioUnitario;
        private ComboBox cmbDescuento;
        private TextBox txtDescuento;
        private TextBox txtImpuesto;
        private TextBox txtTotal;
        private DataGridView dgvDetalles;
        private Label lblTotalVenta;

        public FrmDetalleVentas()
        {
            InitializeComponent();
            this.Text = "Gestión de Detalle de Ventas";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Maximized;
            CargarVentas();
            CargarMateriales();
        }

        private void InitializeComponent()
        {
            Panel pnlPrincipal = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            Panel pnlControles = new Panel { Dock = DockStyle.Top, Height = 400, BackColor = Color.FromArgb(240, 240, 240), Padding = new Padding(20) };

            Label lblVenta = new Label { Text = "Venta:", Location = new Point(20, 20), AutoSize = true, Font = new Font("Segoe UI", 10) };
            cmbVenta = new ComboBox { Location = new Point(20, 45), Size = new Size(300, 25), Font = new Font("Segoe UI", 10), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbVenta.SelectedIndexChanged += CmbVenta_SelectedIndexChanged;

            Label lblMaterial = new Label { Text = "Material:", Location = new Point(20, 80), AutoSize = true, Font = new Font("Segoe UI", 10) };
            cmbMaterial = new ComboBox { Location = new Point(20, 105), Size = new Size(300, 25), Font = new Font("Segoe UI", 10), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbMaterial.SelectedIndexChanged += CmbMaterial_SelectedIndexChanged;

            Label lblCantidad = new Label { Text = "Cantidad:", Location = new Point(20, 140), AutoSize = true, Font = new Font("Segoe UI", 10) };
            txtCantidad = new TextBox { Location = new Point(20, 165), Size = new Size(100, 25), Font = new Font("Segoe UI", 10) };
            txtCantidad.TextChanged += CalcularValores;

            Label lblPrecioUnitario = new Label { Text = "Precio Unitario:", Location = new Point(140, 140), AutoSize = true, Font = new Font("Segoe UI", 10) };
            txtPrecioUnitario = new TextBox { Location = new Point(140, 165), Size = new Size(120, 25), Font = new Font("Segoe UI", 10), ReadOnly = true };

            Label lblDescuento = new Label { Text = "Descuento (%):", Location = new Point(20, 200), AutoSize = true, Font = new Font("Segoe UI", 10) };
            cmbDescuento = new ComboBox { Location = new Point(20, 225), Size = new Size(100, 25), Font = new Font("Segoe UI", 10), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbDescuento.Items.AddRange(new string[] { "0%", "5%", "10%", "15%" });
            cmbDescuento.SelectedIndex = 0;
            cmbDescuento.SelectedIndexChanged += CalcularValores;

            Label lblDescuentoCalculado = new Label { Text = "Descuento (Q):", Location = new Point(140, 200), AutoSize = true, Font = new Font("Segoe UI", 10) };
            txtDescuento = new TextBox { Location = new Point(140, 225), Size = new Size(120, 25), Font = new Font("Segoe UI", 10), ReadOnly = true };

            Label lblImpuesto = new Label { Text = "Impuesto (12%):", Location = new Point(280, 200), AutoSize = true, Font = new Font("Segoe UI", 10) };
            txtImpuesto = new TextBox { Location = new Point(280, 225), Size = new Size(120, 25), Font = new Font("Segoe UI", 10), ReadOnly = true };

            Label lblTotal = new Label { Text = "Total:", Location = new Point(420, 200), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            txtTotal = new TextBox { Location = new Point(420, 225), Size = new Size(150, 25), Font = new Font("Segoe UI", 10, FontStyle.Bold), ReadOnly = true };

            Button btnNuevo = new Button { Text = "Nuevo", Location = new Point(20, 280), Size = new Size(90, 35), BackColor = Color.FromArgb(0, 153, 0), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, FlatAppearance = { BorderSize = 0 } };
            btnNuevo.Click += (s, e) => { LimpiarCampos(); modoEdicion = false; };

            Button btnGuardar = new Button { Text = "Guardar", Location = new Point(120, 280), Size = new Size(90, 35), BackColor = Color.FromArgb(0, 102, 204), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, FlatAppearance = { BorderSize = 0 } };
            btnGuardar.Click += BtnGuardar_Click;

            Button btnEditar = new Button { Text = "Editar", Location = new Point(220, 280), Size = new Size(90, 35), BackColor = Color.FromArgb(255, 153, 0), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, FlatAppearance = { BorderSize = 0 } };
            btnEditar.Click += BtnEditar_Click;

            Button btnEliminar = new Button { Text = "Eliminar", Location = new Point(320, 280), Size = new Size(90, 35), BackColor = Color.FromArgb(204, 0, 0), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, FlatAppearance = { BorderSize = 0 } };
            btnEliminar.Click += BtnEliminar_Click;

            lblTotalVenta = new Label { Text = "Total Venta: Q 0.00", Location = new Point(450, 280), AutoSize = true, Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = Color.FromArgb(0, 102, 204) };

            pnlControles.Controls.AddRange(new Control[] { lblVenta, cmbVenta, lblMaterial, cmbMaterial, lblCantidad, txtCantidad,
                lblPrecioUnitario, txtPrecioUnitario, lblDescuento, cmbDescuento, lblDescuentoCalculado, txtDescuento,
                lblImpuesto, txtImpuesto, lblTotal, txtTotal, btnNuevo, btnGuardar, btnEditar, btnEliminar, lblTotalVenta });

            dgvDetalles = new DataGridView { Dock = DockStyle.Fill, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, ReadOnly = true, AllowUserToAddRows = false,
                BackgroundColor = Color.White, BorderStyle = BorderStyle.None };
            dgvDetalles.CellClick += DgvDetalles_CellClick;

            Panel pnlDatos = new Panel { Dock = DockStyle.Fill };
            pnlDatos.Controls.Add(dgvDetalles);

            pnlPrincipal.Controls.Add(pnlDatos);
            pnlPrincipal.Controls.Add(pnlControles);
            this.Controls.Add(pnlPrincipal);
        }

        private void CargarVentas()
        {
            try
            {
                DataTable dt = new CD_Venta().Listar();
                cmbVenta.DataSource = dt;
                cmbVenta.DisplayMember = "Cod_Venta";
                cmbVenta.ValueMember = "Cod_Venta";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar ventas: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarMateriales()
        {
            try
            {
                DataTable dt = cdMaterial.Listar();
                cmbMaterial.DataSource = dt;
                cmbMaterial.DisplayMember = "Nombre";
                cmbMaterial.ValueMember = "Cod_Material";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar materiales: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CmbVenta_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbVenta.SelectedIndex >= 0 && cmbVenta.SelectedValue != null)
            {
                codVentaActual = ObtenerValorComboBox(cmbVenta, "Cod_Venta");
                CargarDetalles();
                ActualizarTotalVenta();
            }
        }

        private void CmbMaterial_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbMaterial.SelectedIndex >= 0 && cmbMaterial.SelectedValue != null)
            {
                try
                {
                    int codMaterial = ObtenerValorComboBox(cmbMaterial, "Cod_Material");
                    EMaterial material = cdMaterial.BuscarPorId(codMaterial);
                    if (material != null)
                    {
                        txtPrecioUnitario.Text = material.Precio.ToString("N2");
                        CalcularValores(null, null);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al obtener precio: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void CalcularValores(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtCantidad.Text) || string.IsNullOrWhiteSpace(txtPrecioUnitario.Text))
                    return;

                int cantidad = Convert.ToInt32(txtCantidad.Text);
                decimal precioUnitario = Convert.ToDecimal(txtPrecioUnitario.Text);
                decimal porcentajeDescuento = 0;

                if (cmbDescuento.SelectedIndex > 0)
                {
                    string descStr = cmbDescuento.Text.Replace("%", "");
                    porcentajeDescuento = Convert.ToDecimal(descStr);
                }

                EDetalleVenta detalle = cnDetalleVenta.CalcularDetalleCompleto(precioUnitario, cantidad, porcentajeDescuento);
                txtDescuento.Text = detalle.Descuento.ToString("N2");
                txtImpuesto.Text = detalle.Impuesto.ToString("N2");
                txtTotal.Text = detalle.Total.ToString("N2");
            }
            catch { }
        }

        private void CargarDetalles()
        {
            try
            {
                DataTable dt = cnDetalleVenta.ListarPorVenta(codVentaActual);
                dgvDetalles.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar detalles: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ActualizarTotalVenta()
        {
            try
            {
                EVenta venta = cdVenta.BuscarPorId(codVentaActual);
                if (venta != null)
                {
                    lblTotalVenta.Text = "Total Venta: Q " + venta.Total_Venta.ToString("N2");
                }
            }
            catch { }
        }

        private void DgvDetalles_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvDetalles.Rows[e.RowIndex];
                codDetalleVentaSeleccionado = Convert.ToInt32(fila.Cells["Cod_Detalle_Venta"].Value);
                
                // Seleccionar material en el ComboBox
                int codMaterial = Convert.ToInt32(fila.Cells["Cod_Material"].Value);
                SeleccionarValorComboBox(cmbMaterial, "Cod_Material", codMaterial);
                
                txtCantidad.Text = fila.Cells["Cantidad"].Value.ToString();
                txtPrecioUnitario.Text = fila.Cells["Precio_Unitario"].Value.ToString();
                // Calcular descuento porcentaje
                decimal descuento = Convert.ToDecimal(fila.Cells["Descuento"].Value);
                decimal subtotal = Convert.ToDecimal(fila.Cells["Precio_Unitario"].Value) * Convert.ToInt32(fila.Cells["Cantidad"].Value);
                decimal porcentaje = subtotal > 0 ? (descuento / subtotal) * 100 : 0;
                if (porcentaje == 5) cmbDescuento.SelectedIndex = 1;
                else if (porcentaje == 10) cmbDescuento.SelectedIndex = 2;
                else if (porcentaje == 15) cmbDescuento.SelectedIndex = 3;
                else cmbDescuento.SelectedIndex = 0;
            }
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (ValidarDatos())
                {
                    int cantidad = Convert.ToInt32(txtCantidad.Text);
                    decimal precioUnitario = Convert.ToDecimal(txtPrecioUnitario.Text);
                    decimal porcentajeDescuento = cmbDescuento.SelectedIndex > 0 ? Convert.ToDecimal(cmbDescuento.Text.Replace("%", "")) : 0;

                    EDetalleVenta detalle = cnDetalleVenta.CalcularDetalleCompleto(precioUnitario, cantidad, porcentajeDescuento);
                    detalle.Cod_Venta = codVentaActual;
                    detalle.Cod_Material = ObtenerValorComboBox(cmbMaterial, "Cod_Material");
                    detalle.Usuario_Auditoria = SesionUsuario.UsuarioActual?.Nombre_Usuario ?? "Sistema";

                    bool resultado = false;
                    if (modoEdicion)
                    {
                        detalle.Cod_Detalle_Venta = codDetalleVentaSeleccionado;
                        resultado = cnDetalleVenta.Actualizar(detalle);
                    }
                    else
                    {
                        resultado = cnDetalleVenta.Insertar(detalle);
                    }

                    if (resultado)
                    {
                        MessageBox.Show("Detalle guardado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LimpiarCampos();
                        CargarDetalles();
                        ActualizarTotalVenta();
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
            if (codDetalleVentaSeleccionado > 0)
            {
                modoEdicion = true;
            }
            else
            {
                MessageBox.Show("Debe seleccionar un detalle para editar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (codDetalleVentaSeleccionado > 0)
            {
                if (MessageBox.Show("¿Está seguro de eliminar este detalle?", "Confirmar Eliminación",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        if (cnDetalleVenta.Eliminar(codDetalleVentaSeleccionado, codVentaActual))
                        {
                            MessageBox.Show("Detalle eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LimpiarCampos();
                            CargarDetalles();
                            ActualizarTotalVenta();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error al eliminar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void LimpiarCampos()
        {
            codDetalleVentaSeleccionado = 0;
            txtCantidad.Clear();
            txtPrecioUnitario.Clear();
            txtDescuento.Clear();
            txtImpuesto.Clear();
            txtTotal.Clear();
            cmbDescuento.SelectedIndex = 0;
        }

        private bool ValidarDatos()
        {
            if (codVentaActual <= 0)
            {
                MessageBox.Show("Debe seleccionar una venta.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (cmbMaterial.SelectedIndex < 0)
            {
                MessageBox.Show("Debe seleccionar un material.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtCantidad.Text) || Convert.ToInt32(txtCantidad.Text) <= 0)
            {
                MessageBox.Show("Debe ingresar una cantidad válida.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCantidad.Focus();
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
