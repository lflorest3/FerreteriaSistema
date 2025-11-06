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
    /// Formulario CRUD para la gestión de Materiales
    /// Incluye ComboBox de Distribuidores y validaciones de precio/stock
    /// </summary>
    public partial class FrmMateriales : Form
    {
        private CN_Material cnMaterial = new CN_Material();
        private CN_Distribuidor cnDistribuidor = new CN_Distribuidor();
        private bool modoEdicion = false;
        private int codMaterialSeleccionado = 0;

        private ComboBox cmbDistribuidor;
        private TextBox txtCodigoBarra;
        private TextBox txtNombre;
        private NumericUpDown nudPrecio;
        private NumericUpDown nudStock;
        private TextBox txtCategoria;
        private CheckBox chkEstado;
        private DataGridView dgvMateriales;
        private Button btnGuardar;
        private Button btnEditar;
        private Button btnEliminar;

        public FrmMateriales()
        {
            InitializeComponent();
            this.Text = "Gestión de Materiales";
            this.StartPosition = FormStartPosition.CenterParent;
            CargarComboBoxes();
            CargarDatos();
        }

        private void InitializeComponent()
        {
            Panel pnlPrincipal = new Panel();
            pnlPrincipal.Dock = DockStyle.Fill;
            pnlPrincipal.BackColor = Color.White;

            dgvMateriales = new DataGridView();
            dgvMateriales.Name = "dgvMateriales";
            dgvMateriales.Dock = DockStyle.Fill;
            dgvMateriales.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMateriales.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMateriales.ReadOnly = true;
            dgvMateriales.AllowUserToAddRows = false;
            dgvMateriales.BackgroundColor = Color.White;
            dgvMateriales.BorderStyle = BorderStyle.None;
            dgvMateriales.CellClick += DgvMateriales_CellClick;

            Panel pnlControles = new Panel();
            pnlControles.Dock = DockStyle.Top;
            pnlControles.Height = 350;
            pnlControles.BackColor = Color.FromArgb(240, 240, 240);
            pnlControles.Padding = new Padding(20);

            Label lblDistribuidor = new Label { Text = "Distribuidor:", Location = new Point(20, 20), AutoSize = true, Font = new Font("Segoe UI", 10) };
            cmbDistribuidor = new ComboBox { Location = new Point(20, 45), Size = new Size(300, 25), Font = new Font("Segoe UI", 10), DropDownStyle = ComboBoxStyle.DropDownList };

            Label lblCodigoBarra = new Label { Text = "Código de Barras:", Location = new Point(340, 20), AutoSize = true, Font = new Font("Segoe UI", 10) };
            txtCodigoBarra = new TextBox { Location = new Point(340, 45), Size = new Size(200, 25), Font = new Font("Segoe UI", 10) };

            Label lblNombre = new Label { Text = "Nombre:", Location = new Point(20, 80), AutoSize = true, Font = new Font("Segoe UI", 10) };
            txtNombre = new TextBox { Location = new Point(20, 105), Size = new Size(300, 25), Font = new Font("Segoe UI", 10) };

            Label lblPrecio = new Label { Text = "Precio:", Location = new Point(340, 80), AutoSize = true, Font = new Font("Segoe UI", 10) };
            nudPrecio = new NumericUpDown { Location = new Point(340, 105), Size = new Size(150, 25), Font = new Font("Segoe UI", 10), 
                DecimalPlaces = 2, Minimum = 0, Maximum = 999999, Value = 0 };

            Label lblStock = new Label { Text = "Stock:", Location = new Point(20, 140), AutoSize = true, Font = new Font("Segoe UI", 10) };
            nudStock = new NumericUpDown { Location = new Point(20, 165), Size = new Size(150, 25), Font = new Font("Segoe UI", 10), 
                Minimum = 0, Maximum = 999999, Value = 0 };

            Label lblCategoria = new Label { Text = "Categoría:", Location = new Point(190, 140), AutoSize = true, Font = new Font("Segoe UI", 10) };
            txtCategoria = new TextBox { Location = new Point(190, 165), Size = new Size(200, 25), Font = new Font("Segoe UI", 10) };

            chkEstado = new CheckBox { Text = "Activo", Location = new Point(20, 200), Checked = true, Font = new Font("Segoe UI", 10) };

            Button btnNuevo = new Button { Text = "Nuevo", Location = new Point(450, 265), Size = new Size(90, 35), 
                BackColor = Color.FromArgb(0, 153, 0), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnNuevo.FlatAppearance.BorderSize = 0;
            btnNuevo.Click += (s, e) => { LimpiarCampos(); modoEdicion = false; cmbDistribuidor.Focus(); };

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

            pnlControles.Controls.AddRange(new Control[] { lblDistribuidor, cmbDistribuidor, lblCodigoBarra, txtCodigoBarra, 
                lblNombre, txtNombre, lblPrecio, nudPrecio, lblStock, nudStock, lblCategoria, txtCategoria, chkEstado, 
                btnNuevo, btnGuardar, btnEditar, btnEliminar, btnCancelar });

            Panel pnlDatos = new Panel { Dock = DockStyle.Fill };
            pnlDatos.Controls.Add(dgvMateriales);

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
                DataTable dt = cnMaterial.Listar();
                dgvMateriales.DataSource = dt;
                dgvMateriales.Columns["Cod_Material"].Visible = false;
                dgvMateriales.Columns["Cod_Distribuidor"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvMateriales_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvMateriales.Rows[e.RowIndex];
                codMaterialSeleccionado = Convert.ToInt32(fila.Cells["Cod_Material"].Value);
                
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

                txtCodigoBarra.Text = fila.Cells["Codigo_Barra"].Value?.ToString() ?? "";
                txtNombre.Text = fila.Cells["Nombre"].Value.ToString();
                nudPrecio.Value = Convert.ToDecimal(fila.Cells["Precio"].Value);
                nudStock.Value = Convert.ToInt32(fila.Cells["Stock"].Value);
                txtCategoria.Text = fila.Cells["Categoria"].Value?.ToString() ?? "";
                chkEstado.Checked = Convert.ToBoolean(fila.Cells["Estado"].Value);
            }
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (ValidarDatos())
                {
                    EMaterial material = new EMaterial();
                    material.Cod_Distribuidor = Convert.ToInt32(cmbDistribuidor.SelectedValue);
                    material.Codigo_Barra = txtCodigoBarra.Text.Trim();
                    material.Nombre = txtNombre.Text.Trim();
                    material.Precio = nudPrecio.Value;
                    material.Stock = (int)nudStock.Value;
                    material.Categoria = txtCategoria.Text.Trim();
                    material.Estado = chkEstado.Checked;
                    material.Usuario_Auditoria = SesionUsuario.UsuarioActual?.Nombre_Usuario ?? "Sistema";

                    bool resultado = false;
                    if (modoEdicion)
                    {
                        material.Cod_Material = codMaterialSeleccionado;
                        resultado = cnMaterial.Actualizar(material);
                    }
                    else
                    {
                        resultado = cnMaterial.Insertar(material);
                    }

                    if (resultado)
                    {
                        MessageBox.Show("Material guardado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            if (codMaterialSeleccionado > 0)
            {
                modoEdicion = true;
                cmbDistribuidor.Focus();
            }
            else
            {
                MessageBox.Show("Debe seleccionar un material para editar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (codMaterialSeleccionado > 0)
            {
                if (MessageBox.Show("¿Está seguro de eliminar este material?", "Confirmar Eliminación", 
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        if (cnMaterial.Eliminar(codMaterialSeleccionado))
                        {
                            MessageBox.Show("Material eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                MessageBox.Show("Debe seleccionar un material para eliminar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LimpiarCampos()
        {
            codMaterialSeleccionado = 0;
            cmbDistribuidor.SelectedIndex = -1;
            txtCodigoBarra.Clear();
            txtNombre.Clear();
            nudPrecio.Value = 0;
            nudStock.Value = 0;
            txtCategoria.Clear();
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

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Debe ingresar el nombre del material.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return false;
            }

            if (nudPrecio.Value < 0)
            {
                MessageBox.Show("El precio no puede ser negativo.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudPrecio.Focus();
                return false;
            }

            if (nudStock.Value < 0)
            {
                MessageBox.Show("El stock no puede ser negativo.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudStock.Focus();
                return false;
            }

            return true;
        }
    }
}
