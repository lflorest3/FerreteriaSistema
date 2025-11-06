using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using CapaDatos;
using CapaEntidades;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;

namespace CapaPresentacion.Forms
{
    /// <summary>
    /// Formulario de Login con validación de usuarios
    /// </summary>
    public partial class Login : Form
    {
        private Conexion conexion = Conexion.ObtenerInstancia();

        public Login()
        {
            InitializeComponent();
            this.Text = "Sistema de Gestión Ferretería - Login";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Paint += Login_Paint; // Agregar borde personalizado
        }

        private void Login_Paint(object sender, PaintEventArgs e)
        {
            // Dibujar borde redondeado visual
            using (Pen pen = new Pen(Color.FromArgb(220, 220, 220), 1))
            {
                e.Graphics.DrawRectangle(pen, 0, 0, this.Width - 1, this.Height - 1);
            }
        }

        private void InitializeComponent()
        {
            this.Size = new Size(900, 550);
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.FormBorderStyle = FormBorderStyle.None;

            // Panel principal con sombra visual
            Panel pnlPrincipal = new Panel();
            pnlPrincipal.Dock = DockStyle.Fill;
            pnlPrincipal.BackColor = Color.FromArgb(245, 247, 250);
            pnlPrincipal.Padding = new Padding(30);

            // Panel izquierdo con gradiente (decorativo)
            Panel pnlIzquierdo = new Panel();
            pnlIzquierdo.Size = new Size(400, 550);
            pnlIzquierdo.Location = new Point(0, 0);
            pnlIzquierdo.BackColor = Color.FromArgb(0, 102, 204);
            pnlIzquierdo.Paint += (s, e) =>
            {
                // Crear efecto de gradiente
                using (LinearGradientBrush brush = new LinearGradientBrush(
                    pnlIzquierdo.ClientRectangle,
                    Color.FromArgb(0, 102, 204),
                    Color.FromArgb(0, 153, 255),
                    LinearGradientMode.Vertical))
                {
                    e.Graphics.FillRectangle(brush, pnlIzquierdo.ClientRectangle);
                }

                // Icono y texto decorativo
                Font iconFont = new Font("Segoe UI", 60, FontStyle.Bold);
                Font titleFont = new Font("Segoe UI", 28, FontStyle.Bold);
                Font subtitleFont = new Font("Segoe UI", 12);
                
                StringFormat sf = new StringFormat();
                sf.Alignment = StringAlignment.Center;
                sf.LineAlignment = StringAlignment.Center;

                // Icono de herramienta (🔧)
                e.Graphics.DrawString("🔧", iconFont, Brushes.White, new RectangleF(0, 120, 400, 80), sf);
                
                // Título
                e.Graphics.DrawString("Sistema de Gestión", titleFont, Brushes.White, new RectangleF(0, 220, 400, 50), sf);
                e.Graphics.DrawString("Ferretería", titleFont, Brushes.White, new RectangleF(0, 270, 400, 50), sf);
                
                // Subtítulo
                e.Graphics.DrawString("Bienvenido de nuevo", subtitleFont, Brushes.White, new RectangleF(0, 340, 400, 30), sf);
                e.Graphics.DrawString("Inicia sesión para continuar", subtitleFont, new SolidBrush(Color.FromArgb(200, 255, 255, 255)), new RectangleF(0, 365, 400, 30), sf);
            };

            // Panel derecho con formulario
            Panel pnlDerecho = new Panel();
            pnlDerecho.Size = new Size(500, 550);
            pnlDerecho.Location = new Point(400, 0);
            pnlDerecho.BackColor = Color.White;

            // Panel de contenido del formulario
            Panel pnlContenido = new Panel();
            pnlContenido.Size = new Size(450, 500);
            pnlContenido.Location = new Point(25, 25);
            pnlContenido.BackColor = Color.White;

            // Título del formulario
            Label lblTitulo = new Label();
            lblTitulo.Text = "Iniciar Sesión";
            lblTitulo.Font = new Font("Segoe UI", 24, FontStyle.Bold);
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(0, 40);
            lblTitulo.ForeColor = Color.FromArgb(30, 30, 30);
            pnlContenido.Controls.Add(lblTitulo);

            // Subtítulo
            Label lblSubtitulo = new Label();
            lblSubtitulo.Text = "Ingresa tus credenciales para acceder";
            lblSubtitulo.Font = new Font("Segoe UI", 10);
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.Location = new Point(0, 85);
            lblSubtitulo.ForeColor = Color.FromArgb(120, 120, 120);
            pnlContenido.Controls.Add(lblSubtitulo);

            // Panel de campo Usuario
            Panel pnlUsuario = new Panel();
            pnlUsuario.Size = new Size(450, 70);
            pnlUsuario.Location = new Point(0, 140);
            pnlUsuario.BackColor = Color.White;

            Label lblUsuario = new Label();
            lblUsuario.Text = "Usuario";
            lblUsuario.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblUsuario.AutoSize = true;
            lblUsuario.Location = new Point(0, 0);
            lblUsuario.ForeColor = Color.FromArgb(60, 60, 60);
            pnlUsuario.Controls.Add(lblUsuario);

            // TextBox usuario con estilo mejorado
            txtUsuario = new TextBox();
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Location = new Point(0, 25);
            txtUsuario.Size = new Size(450, 35);
            txtUsuario.Font = new Font("Segoe UI", 11);
            txtUsuario.BorderStyle = BorderStyle.FixedSingle;
            txtUsuario.BackColor = Color.FromArgb(250, 250, 250);
            txtUsuario.ForeColor = Color.FromArgb(30, 30, 30);
            txtUsuario.Padding = new Padding(5);
            txtUsuario.Enter += (s, e) => { txtUsuario.BackColor = Color.White; txtUsuario.BorderStyle = BorderStyle.FixedSingle; };
            txtUsuario.Leave += (s, e) => { txtUsuario.BackColor = Color.FromArgb(250, 250, 250); };
            pnlUsuario.Controls.Add(txtUsuario);

            pnlContenido.Controls.Add(pnlUsuario);

            // Panel de campo Contraseña
            Panel pnlContrasena = new Panel();
            pnlContrasena.Size = new Size(450, 70);
            pnlContrasena.Location = new Point(0, 220);
            pnlContrasena.BackColor = Color.White;

            Label lblContrasena = new Label();
            lblContrasena.Text = "Contraseña";
            lblContrasena.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblContrasena.AutoSize = true;
            lblContrasena.Location = new Point(0, 0);
            lblContrasena.ForeColor = Color.FromArgb(60, 60, 60);
            pnlContrasena.Controls.Add(lblContrasena);

            // TextBox contraseña con estilo mejorado
            txtContrasena = new TextBox();
            txtContrasena.Name = "txtContrasena";
            txtContrasena.Location = new Point(0, 25);
            txtContrasena.Size = new Size(450, 35);
            txtContrasena.Font = new Font("Segoe UI", 11);
            txtContrasena.BorderStyle = BorderStyle.FixedSingle;
            txtContrasena.BackColor = Color.FromArgb(250, 250, 250);
            txtContrasena.ForeColor = Color.FromArgb(30, 30, 30);
            txtContrasena.PasswordChar = '●';
            txtContrasena.UseSystemPasswordChar = false;
            txtContrasena.Padding = new Padding(5);
            txtContrasena.Enter += (s, e) => { txtContrasena.BackColor = Color.White; txtContrasena.BorderStyle = BorderStyle.FixedSingle; };
            txtContrasena.Leave += (s, e) => { txtContrasena.BackColor = Color.FromArgb(250, 250, 250); };
            pnlContrasena.Controls.Add(txtContrasena);

            pnlContenido.Controls.Add(pnlContrasena);

            // Botón ingresar con estilo moderno
            btnIngresar = new Button();
            btnIngresar.Name = "btnIngresar";
            btnIngresar.Text = "Ingresar";
            btnIngresar.Location = new Point(0, 320);
            btnIngresar.Size = new Size(450, 45);
            btnIngresar.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnIngresar.BackColor = Color.FromArgb(0, 102, 204);
            btnIngresar.ForeColor = Color.White;
            btnIngresar.FlatStyle = FlatStyle.Flat;
            btnIngresar.FlatAppearance.BorderSize = 0;
            btnIngresar.Cursor = Cursors.Hand;
            btnIngresar.Click += BtnIngresar_Click;
            btnIngresar.MouseEnter += (s, e) => { btnIngresar.BackColor = Color.FromArgb(0, 122, 224); };
            btnIngresar.MouseLeave += (s, e) => { btnIngresar.BackColor = Color.FromArgb(0, 102, 204); };
            pnlContenido.Controls.Add(btnIngresar);

            // Asignar eventos KeyDown después de que todas las variables estén declaradas
            txtUsuario.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) txtContrasena.Focus(); };
            txtContrasena.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) BtnIngresar_Click(btnIngresar, EventArgs.Empty); };

            // Botón cancelar con estilo moderno
            Button btnCancelar = new Button();
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Text = "Cancelar";
            btnCancelar.Location = new Point(0, 380);
            btnCancelar.Size = new Size(450, 40);
            btnCancelar.Font = new Font("Segoe UI", 10);
            btnCancelar.BackColor = Color.White;
            btnCancelar.ForeColor = Color.FromArgb(120, 120, 120);
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.FlatAppearance.BorderSize = 1;
            btnCancelar.FlatAppearance.BorderColor = Color.FromArgb(220, 220, 220);
            btnCancelar.Cursor = Cursors.Hand;
            btnCancelar.Click += (s, e) => Application.Exit();
            btnCancelar.MouseEnter += (s, e) => { btnCancelar.BackColor = Color.FromArgb(250, 250, 250); };
            btnCancelar.MouseLeave += (s, e) => { btnCancelar.BackColor = Color.White; };
            pnlContenido.Controls.Add(btnCancelar);

            // Pie de página
            Label lblPie = new Label();
            lblPie.Text = "© 2024 Sistema de Gestión Ferretería";
            lblPie.Font = new Font("Segoe UI", 8);
            lblPie.AutoSize = false;
            lblPie.Size = new Size(450, 20);
            lblPie.Location = new Point(0, 450);
            lblPie.ForeColor = Color.FromArgb(160, 160, 160);
            lblPie.TextAlign = ContentAlignment.MiddleCenter;
            pnlContenido.Controls.Add(lblPie);

            // Botón cerrar (X) en la esquina superior derecha
            Button btnCerrar = new Button();
            btnCerrar.Text = "✕";
            btnCerrar.Size = new Size(35, 35);
            btnCerrar.Location = new Point(865, 0);
            btnCerrar.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnCerrar.BackColor = Color.Transparent;
            btnCerrar.ForeColor = Color.FromArgb(120, 120, 120);
            btnCerrar.FlatStyle = FlatStyle.Flat;
            btnCerrar.FlatAppearance.BorderSize = 0;
            btnCerrar.Cursor = Cursors.Hand;
            btnCerrar.Click += (s, e) => Application.Exit();
            btnCerrar.MouseEnter += (s, e) => { btnCerrar.ForeColor = Color.Red; btnCerrar.BackColor = Color.FromArgb(250, 250, 250); };
            btnCerrar.MouseLeave += (s, e) => { btnCerrar.ForeColor = Color.FromArgb(120, 120, 120); btnCerrar.BackColor = Color.Transparent; };
            this.Controls.Add(btnCerrar);
            btnCerrar.BringToFront();

            // Agregar paneles
            pnlDerecho.Controls.Add(pnlContenido);
            pnlPrincipal.Controls.Add(pnlIzquierdo);
            pnlPrincipal.Controls.Add(pnlDerecho);
            this.Controls.Add(pnlPrincipal);

            // Hacer que el formulario sea redimensionable y centrado
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        // Referencias a controles
        private TextBox txtUsuario;
        private TextBox txtContrasena;
        private Button btnIngresar;

        /// <summary>
        /// Evento click del botón Ingresar
        /// </summary>
        private void BtnIngresar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtUsuario.Text))
                {
                    MessageBox.Show("Debe ingresar un nombre de usuario.", "Validación", 
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtUsuario.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtContrasena.Text))
                {
                    MessageBox.Show("Debe ingresar una contraseña.", "Validación", 
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtContrasena.Focus();
                    return;
                }

                // Validar credenciales
                if (ValidarUsuario(txtUsuario.Text, txtContrasena.Text))
                {
                    // Obtener información del usuario
                    EUsuario usuario = ObtenerUsuario(txtUsuario.Text);
                    
                    if (usuario != null)
                    {
                        // Guardar usuario en sesión (puede usar una clase estática o singleton)
                        SesionUsuario.UsuarioActual = usuario;

                        // Abrir formulario principal
                        MDI_Principal mdiPrincipal = new MDI_Principal();
                        mdiPrincipal.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Error al obtener información del usuario.", "Error", 
                                      MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Usuario o contraseña incorrectos.", "Error de Autenticación", 
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtContrasena.Clear();
                    txtUsuario.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al validar usuario: " + ex.Message, "Error", 
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Valida las credenciales del usuario
        /// </summary>
        private bool ValidarUsuario(string nombreUsuario, string contrasena)
        {
            bool resultado = false;
            SqlCommand cmd = null;

            try
            {
                conexion.AbrirConexion();
                
                // En producción, la contraseña debe estar encriptada (MD5, SHA256, etc.)
                // Por ahora, comparación simple (CAMBIAR EN PRODUCCIÓN)
                string consulta = "SELECT COUNT(*) FROM Usuarios " +
                                 "WHERE Nombre_Usuario = @Nombre_Usuario " +
                                 "AND Clave = @Clave AND Estado = 1";

                cmd = new SqlCommand(consulta, conexion.ObtenerConexion());
                cmd.Parameters.AddWithValue("@Nombre_Usuario", nombreUsuario);
                cmd.Parameters.AddWithValue("@Clave", contrasena); // En producción, usar hash

                int cantidad = Convert.ToInt32(cmd.ExecuteScalar());
                resultado = cantidad > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al validar usuario: " + ex.Message);
            }
            finally
            {
                conexion.CerrarConexion();
                if (cmd != null) cmd.Dispose();
            }

            return resultado;
        }

        /// <summary>
        /// Obtiene la información del usuario
        /// </summary>
        private EUsuario ObtenerUsuario(string nombreUsuario)
        {
            EUsuario usuario = null;
            SqlDataReader dr = null;
            SqlCommand cmd = null;

            try
            {
                conexion.AbrirConexion();
                string consulta = "SELECT u.Cod_Usuario, u.Cod_Empleado, u.Cod_Rol, " +
                                 "u.Nombre_Usuario, u.Estado, e.Nombres AS Nombre_Empleado, " +
                                 "r.Nombre_Rol FROM Usuarios u " +
                                 "INNER JOIN Empleados e ON u.Cod_Empleado = e.Cod_Empleado " +
                                 "INNER JOIN Roles r ON u.Cod_Rol = r.Cod_Rol " +
                                 "WHERE u.Nombre_Usuario = @Nombre_Usuario AND u.Estado = 1";

                cmd = new SqlCommand(consulta, conexion.ObtenerConexion());
                cmd.Parameters.AddWithValue("@Nombre_Usuario", nombreUsuario);

                dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    usuario = new EUsuario();
                    usuario.Cod_Usuario = Convert.ToInt32(dr["Cod_Usuario"]);
                    usuario.Cod_Empleado = Convert.ToInt32(dr["Cod_Empleado"]);
                    usuario.Cod_Rol = Convert.ToInt32(dr["Cod_Rol"]);
                    usuario.Nombre_Usuario = dr["Nombre_Usuario"].ToString();
                    usuario.Estado = Convert.ToBoolean(dr["Estado"]);
                    usuario.Nombre_Empleado = dr["Nombre_Empleado"].ToString();
                    usuario.Nombre_Rol = dr["Nombre_Rol"].ToString();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener usuario: " + ex.Message);
            }
            finally
            {
                if (dr != null && !dr.IsClosed) dr.Close();
                conexion.CerrarConexion();
                if (cmd != null) cmd.Dispose();
            }

            return usuario;
        }
    }

    /// <summary>
    /// Clase estática para manejar la sesión del usuario actual
    /// </summary>
    public static class SesionUsuario
    {
        public static EUsuario UsuarioActual { get; set; }

        public static void CerrarSesion()
        {
            UsuarioActual = null;
        }
    }
}

