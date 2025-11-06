using System;
using System.Data;
using System.Data.SqlClient;
using CapaEntidades;

namespace CapaDatos
{
    /// <summary>
    /// Clase de acceso a datos para la tabla Usuarios
    /// </summary>
    public class CD_Usuario
    {
        private Conexion conexion = Conexion.ObtenerInstancia();

        /// <summary>
        /// Lista todos los usuarios activos
        /// </summary>
        public DataTable Listar()
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = null;

            try
            {
                conexion.AbrirConexion();
                string consulta = "SELECT u.Cod_Usuario, u.Cod_Empleado, e.Nombres AS Nombre_Empleado, " +
                                 "u.Cod_Rol, r.Nombre_Rol, u.Nombre_Usuario, u.Estado, " +
                                 "u.Usuario_Auditoria, u.Fecha_Auditoria " +
                                 "FROM Usuarios u " +
                                 "INNER JOIN Empleados e ON u.Cod_Empleado = e.Cod_Empleado " +
                                 "INNER JOIN Roles r ON u.Cod_Rol = r.Cod_Rol " +
                                 "WHERE u.Estado = 1 ORDER BY u.Nombre_Usuario";

                da = new SqlDataAdapter(consulta, conexion.ObtenerConexion());
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al listar usuarios: " + ex.Message);
            }
            finally
            {
                conexion.CerrarConexion();
                if (da != null) da.Dispose();
            }

            return dt;
        }

        /// <summary>
        /// Inserta un nuevo usuario
        /// </summary>
        public bool Insertar(EUsuario usuario)
        {
            bool resultado = false;
            SqlCommand cmd = null;

            try
            {
                // Verificar que el nombre de usuario no exista
                if (ExisteNombreUsuario(usuario.Nombre_Usuario))
                {
                    throw new Exception("El nombre de usuario ya existe.");
                }

                conexion.AbrirConexion();
                string consulta = "INSERT INTO Usuarios (Cod_Empleado, Cod_Rol, Nombre_Usuario, " +
                                 "Clave, Estado, Usuario_Auditoria) " +
                                 "VALUES (@Cod_Empleado, @Cod_Rol, @Nombre_Usuario, " +
                                 "@Clave, @Estado, @Usuario_Auditoria)";

                cmd = new SqlCommand(consulta, conexion.ObtenerConexion());
                cmd.Parameters.AddWithValue("@Cod_Empleado", usuario.Cod_Empleado);
                cmd.Parameters.AddWithValue("@Cod_Rol", usuario.Cod_Rol);
                cmd.Parameters.AddWithValue("@Nombre_Usuario", usuario.Nombre_Usuario);
                cmd.Parameters.AddWithValue("@Clave", usuario.Clave);
                cmd.Parameters.AddWithValue("@Estado", usuario.Estado);
                cmd.Parameters.AddWithValue("@Usuario_Auditoria", usuario.Usuario_Auditoria);

                resultado = cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al insertar usuario: " + ex.Message);
            }
            finally
            {
                conexion.CerrarConexion();
                if (cmd != null) cmd.Dispose();
            }

            return resultado;
        }

        /// <summary>
        /// Actualiza un usuario existente
        /// </summary>
        public bool Actualizar(EUsuario usuario)
        {
            bool resultado = false;
            SqlCommand cmd = null;

            try
            {
                // Verificar que el nombre de usuario no exista (excepto el actual)
                if (ExisteNombreUsuario(usuario.Nombre_Usuario, usuario.Cod_Usuario))
                {
                    throw new Exception("El nombre de usuario ya existe.");
                }

                conexion.AbrirConexion();
                string consulta = "UPDATE Usuarios SET Cod_Empleado = @Cod_Empleado, Cod_Rol = @Cod_Rol, " +
                                 "Nombre_Usuario = @Nombre_Usuario, Clave = @Clave, " +
                                 "Estado = @Estado, Usuario_Auditoria = @Usuario_Auditoria " +
                                 "WHERE Cod_Usuario = @Cod_Usuario";

                cmd = new SqlCommand(consulta, conexion.ObtenerConexion());
                cmd.Parameters.AddWithValue("@Cod_Usuario", usuario.Cod_Usuario);
                cmd.Parameters.AddWithValue("@Cod_Empleado", usuario.Cod_Empleado);
                cmd.Parameters.AddWithValue("@Cod_Rol", usuario.Cod_Rol);
                cmd.Parameters.AddWithValue("@Nombre_Usuario", usuario.Nombre_Usuario);
                cmd.Parameters.AddWithValue("@Clave", usuario.Clave);
                cmd.Parameters.AddWithValue("@Estado", usuario.Estado);
                cmd.Parameters.AddWithValue("@Usuario_Auditoria", usuario.Usuario_Auditoria);

                resultado = cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al actualizar usuario: " + ex.Message);
            }
            finally
            {
                conexion.CerrarConexion();
                if (cmd != null) cmd.Dispose();
            }

            return resultado;
        }

        /// <summary>
        /// Elimina lógicamente un usuario (cambia estado a false)
        /// </summary>
        public bool Eliminar(int codUsuario)
        {
            bool resultado = false;
            SqlCommand cmd = null;

            try
            {
                conexion.AbrirConexion();
                string consulta = "UPDATE Usuarios SET Estado = 0 WHERE Cod_Usuario = @Cod_Usuario";

                cmd = new SqlCommand(consulta, conexion.ObtenerConexion());
                cmd.Parameters.AddWithValue("@Cod_Usuario", codUsuario);

                resultado = cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar usuario: " + ex.Message);
            }
            finally
            {
                conexion.CerrarConexion();
                if (cmd != null) cmd.Dispose();
            }

            return resultado;
        }

        /// <summary>
        /// Busca un usuario por su código
        /// </summary>
        public EUsuario BuscarPorId(int codUsuario)
        {
            EUsuario usuario = null;
            SqlDataReader dr = null;
            SqlCommand cmd = null;

            try
            {
                conexion.AbrirConexion();
                string consulta = "SELECT Cod_Usuario, Cod_Empleado, Cod_Rol, Nombre_Usuario, " +
                                 "Clave, Estado, Usuario_Auditoria, Fecha_Auditoria " +
                                 "FROM Usuarios WHERE Cod_Usuario = @Cod_Usuario";

                cmd = new SqlCommand(consulta, conexion.ObtenerConexion());
                cmd.Parameters.AddWithValue("@Cod_Usuario", codUsuario);

                dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    usuario = new EUsuario();
                    usuario.Cod_Usuario = Convert.ToInt32(dr["Cod_Usuario"]);
                    usuario.Cod_Empleado = Convert.ToInt32(dr["Cod_Empleado"]);
                    usuario.Cod_Rol = Convert.ToInt32(dr["Cod_Rol"]);
                    usuario.Nombre_Usuario = dr["Nombre_Usuario"].ToString();
                    usuario.Clave = dr["Clave"].ToString();
                    usuario.Estado = Convert.ToBoolean(dr["Estado"]);
                    usuario.Usuario_Auditoria = dr["Usuario_Auditoria"].ToString();
                    usuario.Fecha_Auditoria = Convert.ToDateTime(dr["Fecha_Auditoria"]);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al buscar usuario: " + ex.Message);
            }
            finally
            {
                if (dr != null && !dr.IsClosed) dr.Close();
                conexion.CerrarConexion();
                if (cmd != null) cmd.Dispose();
            }

            return usuario;
        }

        /// <summary>
        /// Verifica si existe un nombre de usuario
        /// </summary>
        private bool ExisteNombreUsuario(string nombreUsuario, int? codUsuarioExcluir = null)
        {
            bool existe = false;
            SqlCommand cmd = null;

            try
            {
                string consulta = "SELECT COUNT(*) FROM Usuarios WHERE Nombre_Usuario = @Nombre_Usuario";
                
                if (codUsuarioExcluir.HasValue)
                {
                    consulta += " AND Cod_Usuario != @Cod_Usuario";
                }

                cmd = new SqlCommand(consulta, conexion.ObtenerConexion());
                cmd.Parameters.AddWithValue("@Nombre_Usuario", nombreUsuario);
                
                if (codUsuarioExcluir.HasValue)
                {
                    cmd.Parameters.AddWithValue("@Cod_Usuario", codUsuarioExcluir.Value);
                }

                int cantidad = Convert.ToInt32(cmd.ExecuteScalar());
                existe = cantidad > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al verificar nombre de usuario: " + ex.Message);
            }
            finally
            {
                if (cmd != null) cmd.Dispose();
            }

            return existe;
        }
    }
}

