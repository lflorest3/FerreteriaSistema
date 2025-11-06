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
    /// Formulario CRUD para la gestión de Pagos de Distribuidores
    /// Incluye ComboBox de Distribuidores
    /// </summary>
    public partial class FrmPagosDistribuidores : Form
    {
        private CN_PagoDistribuidor cnPagoDistribuidor = new CN_PagoDistribuidor();
        private CN_Distribuidor cnDistribuidor = new CN_Distribuidor();
        private bool modoEdicion = false;
        private int codPagoDistribuidorSeleccionado = 0;

        private ComboBox cmbDistribuidor;
        private DateTimePicker dtpFecha;
        private NumericUpDown nudMonto;
        private ComboBox cmbMetodoPago;
        private TextBox txtReferenciaPago;
        private CheckBox chkEstado;
        private DataGridView dgvPagosDistribuidores;
        private Button btnGuardar;
        private Button btnEditar;
        private Button btnEliminar;

        public FrmPagosDistribuidores()
        {
            InitializeComponent();
            this.Text = "Gestión de Pagos de Distribuidores";
            this.StartPosition = FormStartPosition.CenterParent;
            CargarComboBoxes();
            CargarDatos();
        }

        private void InitializeComponent()
        {
            Panel pnlPrincipal = new Panel();
            pnlPrincipal.Dock = DockStyle.Fill;
            pnlPrincipal.BackColor = Color.White;

            dgvPagosDistribuidores = new DataGridView();
            dgvPagosDistribuidores.Name = "dgvPagosDistribuidores";
            dgvPagosDistribuidores.Dock = DockStyle.Fill;
            dgvPagosDistribuidores.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPagosDistribuidores.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPagosDistribuidores.ReadOnly = true;
            dgvPagosDistribuidores.AllowUserToAddRows = false;
            dgvPagosDistribuidores.BackgroundColor = Color.White;
            dgvPagosDistribuidores.BorderStyle = BorderStyle.None;
            dgvPagosDistribuidores.CellClick += DgvPagosDistribuidores_CellClick;

            Panel pnlControles = new Panel();
            pnlControles.Dock = DockStyle.Top;
            pnlControles.Height = 300;
            pnlControles.BackColor = Color.FromArgb(240, 240, 240);
            pnlControles.Padding = new Padding(20);

            Label lblDistribuidor = new Label { Text = "Distribuidor:", Location = new Point(20, 20), AutoSize = true, Font = new Font("Segoe UI", 10) };
            cmbDistribuidor = new ComboBox { Location = new Point(20, 45), Size = new Size(300, 25), Font = new Font("Segoe UI", 10), DropDownStyle = ComboBoxStyle.DropDownList };

            Label lblFecha = new Label { Text = "Fecha de Pago:", Location = new Point(340, 20), AutoSize = true, Font = new Font("Segoe UI", 10) };
            dtpFecha = new DateTimePicker { Location = new Point(340, 45), Size = new Size(200, 25), Font = new Font("Segoe UI", 10), Format = DateTimePickerFormat.Short };

            Label lblMonto = new Label { Text = "Monto:", Location = new Point(20, 80), AutoSize = true, Font = new Font("Segoe UI", 10) };
            nudMonto = new NumericUpDown { Location = new Point(20, 105), Size = new Size(150, 25), Font = new Font("Segoe UI", 10), 
                DecimalPlaces = 2, Minimum = 0, Maximum = 999999, Value = 0 };

            Label lblMetodoPago = new Label { Text = "Método de Pago:", Location = new Point(190, 80), AutoSize = true, Font = new Font("Segoe UI", 10) };
            cmbMetodoPago = new ComboBox { Location = new Point(190, 105), Size = new Size(200, 25), Font = new Font("Segoe UI", 10), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbMetodoPago.Items.AddRange(new string[] { "Efectivo", "Tarjeta", "Transferencia", "Cheque" });

            Label lblReferenciaPago = new Label { Text = "Referencia de Pago:", Location = new Point(20, 140), AutoSize = true, Font = new Font("Segoe UI", 10) };
            txtReferenciaPago = new TextBox { Location = new Point(20, 165), Size = new Size(250, 25), Font = new Font("Segoe UI", 10) };

            chkEstado = new CheckBox { Text = "Activo", Location = new Point(20, 200), Checked = true, Font = new Font("Segoe UI", 10) };

            Button btnNuevo = new Button { Text = "Nuevo", Location = new Point(450, 200), Size = new Size(90, 35), 
                BackColor = Color.FromArgb(0, 153, 0), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnNuevo.FlatAppearance.BorderSize = 0;
            btnNuevo.Click += (s, e) => { LimpiarCampos(); modoEdicion = false; cmbDistribuidor.Focus(); };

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

            pnlControles.Controls.AddRange(new Control[] { lblDistribuidor, cmbDistribuidor, lblFecha, dtpFecha, 
                lblMonto, nudMonto, lblMetodoPago, cmbMetodoPago, lblReferenciaPago, txtReferenciaPago, chkEstado, 
                btnNuevo, btnGuardar, btnEditar, btnEliminar, btnCancelar });

            Panel pnlDatos = new Panel { Dock = DockStyle.Fill };
            pnlDatos.Controls.Add(dgvPagosDistribuidores);

            pnlPrincipal.Controls.Add(pnlDatos);
            pnlPrincipal.Controls.Add(pnlControles);
            this.Controls.Add(pnlPrincipal);
        }

        private void CargarComboBoxes()
        {
            try
            {
                DataTable dtDistribuidores = cnDistribuidor.Listar();
                cmbDistribuidor.DisplayMember = "Nombre_Distribuidor";
                cmbDistribuidor.ValueMember = "Cod_Distribuidor";
                cmbDistribuidor.DataSource = dtDistribuidores;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar distribuidores: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarDatos()
        {
            try
            {
                DataTable dt = cnPagoDistribuidor.Listar();
                dgvPagosDistribuidores.DataSource = dt;
                dgvPagosDistribuidores.Columns["Cod_Pago_Distribuidor"].Visible = false;
                dgvPagosDistribuidores.Columns["Cod_Distribuidor"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvPagosDistribuidores_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvPagosDistribuidores.Rows[e.RowIndex];
                codPagoDistribuidorSeleccionado = Convert.ToInt32(fila.Cells["Cod_Pago_Distribuidor"].Value);
                
                int codDistribuidor = Convert.ToInt32(fila.Cells["Cod_Distribuidor"].Value);
                for (int i = 0; i < cmbDistribuidor.Items.Count; i++)
                {
                    DataRowView row = (DataRowView)cmbDistribuidor.Items[i];
                    if (Convert.ToInt32(row["Cod_Distribuidor"]) == codDistribuidor)
                    {
                        cmbDistribuidor.SelectedIndex = i;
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
                    EPagoDistribuidor pago = new EPagoDistribuidor();
                    pago.Cod_Distribuidor = Convert.ToInt32(cmbDistribuidor.SelectedValue);
                    pago.Fecha = dtpFecha.Value.Date;
                    pago.Monto = nudMonto.Value;
                    pago.Metodo_Pago = cmbMetodoPago.SelectedItem?.ToString() ?? "";
                    pago.Referencia_Pago = txtReferenciaPago.Text.Trim();
                    pago.Estado = chkEstado.Checked;
                    pago.Usuario_Auditoria = SesionUsuario.UsuarioActual?.Nombre_Usuario ?? "Sistema";

                    bool resultado = false;
                    if (modoEdicion)
                    {
                        pago.Cod_Pago_Distribuidor = codPagoDistribuidorSeleccionado;
                        resultado = cnPagoDistribuidor.Actualizar(pago);
                    }
                    else
                    {
                        resultado = cnPagoDistribuidor.Insertar(pago);
                    }

                    if (resultado)
                    {
                        MessageBox.Show("Pago de distribuidor guardado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            if (codPagoDistribuidorSeleccionado > 0)
            {
                modoEdicion = true;
                cmbDistribuidor.Focus();
            }
            else
            {
                MessageBox.Show("Debe seleccionar un pago para editar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (codPagoDistribuidorSeleccionado > 0)
            {
                if (MessageBox.Show("¿Está seguro de eliminar este pago?", "Confirmar Eliminación", 
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        if (cnPagoDistribuidor.Eliminar(codPagoDistribuidorSeleccionado))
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
            codPagoDistribuidorSeleccionado = 0;
            cmbDistribuidor.SelectedIndex = -1;
            dtpFecha.Value = DateTime.Now;
            nudMonto.Value = 0;
            cmbMetodoPago.SelectedIndex = -1;
            txtReferenciaPago.Clear();
            chkEstado.Checked = true;
        }

        private bool ValidarDatos()
        {
            if (cmbDistribuidor.SelectedIndex < 0)
            {
                MessageBox.Show("Debe seleccionar un distribuidor.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbDistribuidor.Focus();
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
