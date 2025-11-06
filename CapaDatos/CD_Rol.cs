using System;
using System.Data;
using System.Data.SqlClient;
using CapaEntidades;

namespace CapaDatos
{
    /// <summary>
    /// Clase de acceso a datos para la tabla Roles
    /// </summary>
    public class CD_Rol
    {
        private Conexion conexion = Conexion.ObtenerInstancia();

        /// <summary>
        /// Lista todos los roles activos
        /// </summary>
        public DataTable Listar()
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = null;

            try
            {
                conexion.AbrirConexion();
                string consulta = "SELECT Cod_Rol, Nombre_Rol, Descripcion, Pantalla, Tipo_Permiso, Estado_Rol, " +
                                 "Usuario_Auditoria, Fecha_Auditoria FROM Roles WHERE Estado_Rol = 1 ORDER BY Nombre_Rol";

                da = new SqlDataAdapter(consulta, conexion.ObtenerConexion());
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al listar roles: " + ex.Message);
            }
            finally
            {
                conexion.CerrarConexion();
                if (da != null) da.Dispose();
            }

            return dt;
        }

        /// <summary>
        /// Inserta un nuevo rol
        /// </summary>
        public bool Insertar(ERol rol)
        {
            bool resultado = false;
            SqlCommand cmd = null;

            try
            {
                conexion.AbrirConexion();
                string consulta = "INSERT INTO Roles (Nombre_Rol, Descripcion, Pantalla, Tipo_Permiso, Estado_Rol, Usuario_Auditoria) " +
                                 "VALUES (@Nombre_Rol, @Descripcion, @Pantalla, @Tipo_Permiso, @Estado_Rol, @Usuario_Auditoria)";

                cmd = new SqlCommand(consulta, conexion.ObtenerConexion());
                cmd.Parameters.AddWithValue("@Nombre_Rol", rol.Nombre_Rol);
                cmd.Parameters.AddWithValue("@Descripcion", (object)rol.Descripcion ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Pantalla", (object)rol.Pantalla ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Tipo_Permiso", (object)rol.Tipo_Permiso ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Estado_Rol", rol.Estado_Rol);
                cmd.Parameters.AddWithValue("@Usuario_Auditoria", rol.Usuario_Auditoria);

                resultado = cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al insertar rol: " + ex.Message);
            }
            finally
            {
                conexion.CerrarConexion();
                if (cmd != null) cmd.Dispose();
            }

            return resultado;
        }

        /// <summary>
        /// Actualiza un rol existente
        /// </summary>
        public bool Actualizar(ERol rol)
        {
            bool resultado = false;
            SqlCommand cmd = null;

            try
            {
                conexion.AbrirConexion();
                string consulta = "UPDATE Roles SET Nombre_Rol = @Nombre_Rol, Descripcion = @Descripcion, " +
                                 "Pantalla = @Pantalla, Tipo_Permiso = @Tipo_Permiso, Estado_Rol = @Estado_Rol, " +
                                 "Usuario_Auditoria = @Usuario_Auditoria WHERE Cod_Rol = @Cod_Rol";

                cmd = new SqlCommand(consulta, conexion.ObtenerConexion());
                cmd.Parameters.AddWithValue("@Cod_Rol", rol.Cod_Rol);
                cmd.Parameters.AddWithValue("@Nombre_Rol", rol.Nombre_Rol);
                cmd.Parameters.AddWithValue("@Descripcion", (object)rol.Descripcion ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Pantalla", (object)rol.Pantalla ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Tipo_Permiso", (object)rol.Tipo_Permiso ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Estado_Rol", rol.Estado_Rol);
                cmd.Parameters.AddWithValue("@Usuario_Auditoria", rol.Usuario_Auditoria);

                resultado = cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al actualizar rol: " + ex.Message);
            }
            finally
            {
                conexion.CerrarConexion();
                if (cmd != null) cmd.Dispose();
            }

            return resultado;
        }

        /// <summary>
        /// Elimina lógicamente un rol (cambia estado a false)
        /// </summary>
        public bool Eliminar(int codRol)
        {
            bool resultado = false;
            SqlCommand cmd = null;

            try
            {
                conexion.AbrirConexion();
                string consulta = "UPDATE Roles SET Estado_Rol = 0 WHERE Cod_Rol = @Cod_Rol";

                cmd = new SqlCommand(consulta, conexion.ObtenerConexion());
                cmd.Parameters.AddWithValue("@Cod_Rol", codRol);

                resultado = cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar rol: " + ex.Message);
            }
            finally
            {
                conexion.CerrarConexion();
                if (cmd != null) cmd.Dispose();
            }

            return resultado;
        }

        /// <summary>
        /// Busca un rol por su código
        /// </summary>
        public ERol BuscarPorId(int codRol)
        {
            ERol rol = null;
            SqlDataReader dr = null;
            SqlCommand cmd = null;

            try
            {
                conexion.AbrirConexion();
                string consulta = "SELECT Cod_Rol, Nombre_Rol, Descripcion, Pantalla, Tipo_Permiso, Estado_Rol, " +
                                 "Usuario_Auditoria, Fecha_Auditoria FROM Roles WHERE Cod_Rol = @Cod_Rol";

                cmd = new SqlCommand(consulta, conexion.ObtenerConexion());
                cmd.Parameters.AddWithValue("@Cod_Rol", codRol);

                dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    rol = new ERol();
                    rol.Cod_Rol = Convert.ToInt32(dr["Cod_Rol"]);
                    rol.Nombre_Rol = dr["Nombre_Rol"].ToString();
                    rol.Descripcion = dr["Descripcion"].ToString();
                    rol.Pantalla = dr["Pantalla"].ToString();
                    rol.Tipo_Permiso = dr["Tipo_Permiso"].ToString();
                    rol.Estado_Rol = Convert.ToBoolean(dr["Estado_Rol"]);
                    rol.Usuario_Auditoria = dr["Usuario_Auditoria"].ToString();
                    rol.Fecha_Auditoria = Convert.ToDateTime(dr["Fecha_Auditoria"]);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al buscar rol: " + ex.Message);
            }
            finally
            {
                if (dr != null && !dr.IsClosed) dr.Close();
                conexion.CerrarConexion();
                if (cmd != null) cmd.Dispose();
            }

            return rol;
        }
    }
}

