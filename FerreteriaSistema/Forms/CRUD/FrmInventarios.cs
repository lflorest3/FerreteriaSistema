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
    /// Formulario CRUD para la gestión de Inventarios
    /// Incluye ComboBox de Sucursales y Materiales, validaciones de cantidades y fechas
    /// </summary>
    public partial class FrmInventarios : Form
    {
        private CN_Inventario cnInventario = new CN_Inventario();
        private CN_Sucursal cnSucursal = new CN_Sucursal();
        private CN_Material cnMaterial = new CN_Material();
        private bool modoEdicion = false;
        private int codInventarioSeleccionado = 0;

        private ComboBox cmbSucursal;
        private ComboBox cmbMaterial;
        private NumericUpDown nudCantidad;
        private NumericUpDown nudStockMinimo;
        private DateTimePicker dtpFechaActualizacion;
        private CheckBox chkEstado;
        private DataGridView dgvInventarios;
        private Button btnGuardar;
        private Button btnEditar;
        private Button btnEliminar;

        public FrmInventarios()
        {
            InitializeComponent();
            this.Text = "Gestión de Inventarios";
            this.StartPosition = FormStartPosition.CenterParent;
            CargarComboBoxes();
            CargarDatos();
        }

        private void InitializeComponent()
        {
            Panel pnlPrincipal = new Panel();
            pnlPrincipal.Dock = DockStyle.Fill;
            pnlPrincipal.BackColor = Color.White;

            dgvInventarios = new DataGridView();
            dgvInventarios.Name = "dgvInventarios";
            dgvInventarios.Dock = DockStyle.Fill;
            dgvInventarios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvInventarios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvInventarios.ReadOnly = true;
            dgvInventarios.AllowUserToAddRows = false;
            dgvInventarios.BackgroundColor = Color.White;
            dgvInventarios.BorderStyle = BorderStyle.None;
            dgvInventarios.CellClick += DgvInventarios_CellClick;

            Panel pnlControles = new Panel();
            pnlControles.Dock = DockStyle.Top;
            pnlControles.Height = 350;
            pnlControles.BackColor = Color.FromArgb(240, 240, 240);
            pnlControles.Padding = new Padding(20);

            Label lblSucursal = new Label { Text = "Sucursal:", Location = new Point(20, 20), AutoSize = true, Font = new Font("Segoe UI", 10) };
            cmbSucursal = new ComboBox { Location = new Point(20, 45), Size = new Size(300, 25), Font = new Font("Segoe UI", 10), DropDownStyle = ComboBoxStyle.DropDownList };

            Label lblMaterial = new Label { Text = "Material:", Location = new Point(340, 20), AutoSize = true, Font = new Font("Segoe UI", 10) };
            cmbMaterial = new ComboBox { Location = new Point(340, 45), Size = new Size(300, 25), Font = new Font("Segoe UI", 10), DropDownStyle = ComboBoxStyle.DropDownList };

            Label lblCantidad = new Label { Text = "Cantidad:", Location = new Point(20, 80), AutoSize = true, Font = new Font("Segoe UI", 10) };
            nudCantidad = new NumericUpDown { Location = new Point(20, 105), Size = new Size(150, 25), Font = new Font("Segoe UI", 10), 
                Minimum = 0, Maximum = 999999, Value = 0 };

            Label lblStockMinimo = new Label { Text = "Stock Mínimo:", Location = new Point(190, 80), AutoSize = true, Font = new Font("Segoe UI", 10) };
            nudStockMinimo = new NumericUpDown { Location = new Point(190, 105), Size = new Size(150, 25), Font = new Font("Segoe UI", 10), 
                Minimum = 0, Maximum = 999999, Value = 0 };

            Label lblFechaActualizacion = new Label { Text = "Fecha Última Actualización:", Location = new Point(20, 140), AutoSize = true, Font = new Font("Segoe UI", 10) };
            dtpFechaActualizacion = new DateTimePicker { Location = new Point(20, 165), Size = new Size(200, 25), Font = new Font("Segoe UI", 10), 
                Format = DateTimePickerFormat.Short };

            chkEstado = new CheckBox { Text = "Activo", Location = new Point(20, 200), Checked = true, Font = new Font("Segoe UI", 10) };

            Button btnNuevo = new Button { Text = "Nuevo", Location = new Point(450, 265), Size = new Size(90, 35), 
                BackColor = Color.FromArgb(0, 153, 0), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnNuevo.FlatAppearance.BorderSize = 0;
            btnNuevo.Click += (s, e) => { LimpiarCampos(); modoEdicion = false; cmbSucursal.Focus(); };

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

            pnlControles.Controls.AddRange(new Control[] { lblSucursal, cmbSucursal, lblMaterial, cmbMaterial, lblCantidad, nudCantidad, 
                lblStockMinimo, nudStockMinimo, lblFechaActualizacion, dtpFechaActualizacion, chkEstado, 
                btnNuevo, btnGuardar, btnEditar, btnEliminar, btnCancelar });

            Panel pnlDatos = new Panel { Dock = DockStyle.Fill };
            pnlDatos.Controls.Add(dgvInventarios);

            pnlPrincipal.Controls.Add(pnlDatos);
            pnlPrincipal.Controls.Add(pnlControles);
            this.Controls.Add(pnlPrincipal);
        }

        private void CargarComboBoxes()
        {
            try
            {
                // Cargar Sucursales
                DataTable dtSucursales = cnSucursal.Listar();
                cmbSucursal.DisplayMember = "Nombre_Sucursal";
                cmbSucursal.ValueMember = "Cod_Sucursal";
                cmbSucursal.DataSource = dtSucursales;

                // Cargar Materiales
                DataTable dtMateriales = cnMaterial.Listar();
                cmbMaterial.DisplayMember = "Nombre";
                cmbMaterial.ValueMember = "Cod_Material";
                cmbMaterial.DataSource = dtMateriales;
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
                DataTable dt = cnInventario.Listar();
                dgvInventarios.DataSource = dt;
                dgvInventarios.Columns["Cod_Inventario"].Visible = false;
                dgvInventarios.Columns["Cod_Sucursal"].Visible = false;
                dgvInventarios.Columns["Cod_Material"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvInventarios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvInventarios.Rows[e.RowIndex];
                codInventarioSeleccionado = Convert.ToInt32(fila.Cells["Cod_Inventario"].Value);
                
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

                int codMaterial = Convert.ToInt32(fila.Cells["Cod_Material"].Value);
                for (int i = 0; i < cmbMaterial.Items.Count; i++)
                {
                    DataRowView row = (DataRowView)cmbMaterial.Items[i];
                    if (Convert.ToInt32(row["Cod_Material"]) == codMaterial)
                    {
                        cmbMaterial.SelectedIndex = i;
                        break;
                    }
                }

                nudCantidad.Value = Convert.ToInt32(fila.Cells["Cantidad"].Value);
                nudStockMinimo.Value = Convert.ToInt32(fila.Cells["Stock_Minimo"].Value);
                dtpFechaActualizacion.Value = Convert.ToDateTime(fila.Cells["Fecha_Ultima_Actualizacion"].Value);
                chkEstado.Checked = Convert.ToBoolean(fila.Cells["Estado"].Value);
            }
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (ValidarDatos())
                {
                    EInventario inventario = new EInventario();
                    inventario.Cod_Sucursal = Convert.ToInt32(cmbSucursal.SelectedValue);
                    inventario.Cod_Material = Convert.ToInt32(cmbMaterial.SelectedValue);
                    inventario.Cantidad = (int)nudCantidad.Value;
                    inventario.Stock_Minimo = (int)nudStockMinimo.Value;
                    inventario.Fecha_Ultima_Actualizacion = dtpFechaActualizacion.Value.Date;
                    inventario.Estado = chkEstado.Checked;
                    inventario.Usuario_Auditoria = SesionUsuario.UsuarioActual?.Nombre_Usuario ?? "Sistema";

                    bool resultado = false;
                    if (modoEdicion)
                    {
                        inventario.Cod_Inventario = codInventarioSeleccionado;
                        resultado = cnInventario.Actualizar(inventario);
                    }
                    else
                    {
                        resultado = cnInventario.Insertar(inventario);
                    }

                    if (resultado)
                    {
                        MessageBox.Show("Inventario guardado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            if (codInventarioSeleccionado > 0)
            {
                modoEdicion = true;
                cmbSucursal.Focus();
            }
            else
            {
                MessageBox.Show("Debe seleccionar un inventario para editar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (codInventarioSeleccionado > 0)
            {
                if (MessageBox.Show("¿Está seguro de eliminar este inventario?", "Confirmar Eliminación", 
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        if (cnInventario.Eliminar(codInventarioSeleccionado))
                        {
                            MessageBox.Show("Inventario eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                MessageBox.Show("Debe seleccionar un inventario para eliminar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LimpiarCampos()
        {
            codInventarioSeleccionado = 0;
            cmbSucursal.SelectedIndex = -1;
            cmbMaterial.SelectedIndex = -1;
            nudCantidad.Value = 0;
            nudStockMinimo.Value = 0;
            dtpFechaActualizacion.Value = DateTime.Now;
            chkEstado.Checked = true;
        }

        private bool ValidarDatos()
        {
            if (cmbSucursal.SelectedIndex < 0)
            {
                MessageBox.Show("Debe seleccionar una sucursal.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbSucursal.Focus();
                return false;
            }

            if (cmbMaterial.SelectedIndex < 0)
            {
                MessageBox.Show("Debe seleccionar un material.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbMaterial.Focus();
                return false;
            }

            if (nudCantidad.Value < 0)
            {
                MessageBox.Show("La cantidad no puede ser negativa.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudCantidad.Focus();
                return false;
            }

            if (nudStockMinimo.Value < 0)
            {
                MessageBox.Show("El stock mínimo no puede ser negativo.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudStockMinimo.Focus();
                return false;
            }

            if (dtpFechaActualizacion.Value.Date > DateTime.Now.Date)
            {
                MessageBox.Show("La fecha de actualización no puede ser mayor a la fecha actual.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpFechaActualizacion.Focus();
                return false;
            }

            return true;
        }
    }
}
