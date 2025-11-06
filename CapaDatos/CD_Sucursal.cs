using System;
using System.Data;
using System.Data.SqlClient;
using CapaEntidades;

namespace CapaDatos
{
    /// <summary>
    /// Clase de acceso a datos para la tabla Sucursales
    /// </summary>
    public class CD_Sucursal
    {
        private Conexion conexion = Conexion.ObtenerInstancia();

        /// <summary>
        /// Lista todas las sucursales activas
        /// </summary>
        public DataTable Listar()
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = null;

            try
            {
                conexion.AbrirConexion();
                string consulta = "SELECT Cod_Sucursal, Nombre_Sucursal, Direccion, Telefono, Correo, " +
                                 "Codigo_Postal, Estado, Usuario_Auditoria, Fecha_Auditoria " +
                                 "FROM Sucursales WHERE Estado = 1 ORDER BY Nombre_Sucursal";

                da = new SqlDataAdapter(consulta, conexion.ObtenerConexion());
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al listar sucursales: " + ex.Message);
            }
            finally
            {
                conexion.CerrarConexion();
                if (da != null) da.Dispose();
            }

            return dt;
        }

        /// <summary>
        /// Inserta una nueva sucursal
        /// </summary>
        public bool Insertar(ESucursal sucursal)
        {
            bool resultado = false;
            SqlCommand cmd = null;

            try
            {
                conexion.AbrirConexion();
                string consulta = "INSERT INTO Sucursales (Nombre_Sucursal, Direccion, Telefono, Correo, " +
                                 "Codigo_Postal, Estado, Usuario_Auditoria) " +
                                 "VALUES (@Nombre_Sucursal, @Direccion, @Telefono, @Correo, " +
                                 "@Codigo_Postal, @Estado, @Usuario_Auditoria)";

                cmd = new SqlCommand(consulta, conexion.ObtenerConexion());
                cmd.Parameters.AddWithValue("@Nombre_Sucursal", sucursal.Nombre_Sucursal);
                cmd.Parameters.AddWithValue("@Direccion", (object)sucursal.Direccion ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Telefono", (object)sucursal.Telefono ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Correo", (object)sucursal.Correo ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Codigo_Postal", (object)sucursal.Codigo_Postal ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Estado", sucursal.Estado);
                cmd.Parameters.AddWithValue("@Usuario_Auditoria", sucursal.Usuario_Auditoria);

                resultado = cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al insertar sucursal: " + ex.Message);
            }
            finally
            {
                conexion.CerrarConexion();
                if (cmd != null) cmd.Dispose();
            }

            return resultado;
        }

        /// <summary>
        /// Actualiza una sucursal existente
        /// </summary>
        public bool Actualizar(ESucursal sucursal)
        {
            bool resultado = false;
            SqlCommand cmd = null;

            try
            {
                conexion.AbrirConexion();
                string consulta = "UPDATE Sucursales SET Nombre_Sucursal = @Nombre_Sucursal, " +
                                 "Direccion = @Direccion, Telefono = @Telefono, Correo = @Correo, " +
                                 "Codigo_Postal = @Codigo_Postal, Estado = @Estado, " +
                                 "Usuario_Auditoria = @Usuario_Auditoria WHERE Cod_Sucursal = @Cod_Sucursal";

                cmd = new SqlCommand(consulta, conexion.ObtenerConexion());
                cmd.Parameters.AddWithValue("@Cod_Sucursal", sucursal.Cod_Sucursal);
                cmd.Parameters.AddWithValue("@Nombre_Sucursal", sucursal.Nombre_Sucursal);
                cmd.Parameters.AddWithValue("@Direccion", (object)sucursal.Direccion ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Telefono", (object)sucursal.Telefono ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Correo", (object)sucursal.Correo ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Codigo_Postal", (object)sucursal.Codigo_Postal ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Estado", sucursal.Estado);
                cmd.Parameters.AddWithValue("@Usuario_Auditoria", sucursal.Usuario_Auditoria);

                resultado = cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al actualizar sucursal: " + ex.Message);
            }
            finally
            {
                conexion.CerrarConexion();
                if (cmd != null) cmd.Dispose();
            }

            return resultado;
        }

        /// <summary>
        /// Elimina lógicamente una sucursal (cambia estado a false)
        /// </summary>
        public bool Eliminar(int codSucursal)
        {
            bool resultado = false;
            SqlCommand cmd = null;

            try
            {
                conexion.AbrirConexion();
                string consulta = "UPDATE Sucursales SET Estado = 0 WHERE Cod_Sucursal = @Cod_Sucursal";

                cmd = new SqlCommand(consulta, conexion.ObtenerConexion());
                cmd.Parameters.AddWithValue("@Cod_Sucursal", codSucursal);

                resultado = cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar sucursal: " + ex.Message);
            }
            finally
            {
                conexion.CerrarConexion();
                if (cmd != null) cmd.Dispose();
            }

            return resultado;
        }

        /// <summary>
        /// Busca una sucursal por su código
        /// </summary>
        public ESucursal BuscarPorId(int codSucursal)
        {
            ESucursal sucursal = null;
            SqlDataReader dr = null;
            SqlCommand cmd = null;

            try
            {
                conexion.AbrirConexion();
                string consulta = "SELECT Cod_Sucursal, Nombre_Sucursal, Direccion, Telefono, Correo, " +
                                 "Codigo_Postal, Estado, Usuario_Auditoria, Fecha_Auditoria " +
                                 "FROM Sucursales WHERE Cod_Sucursal = @Cod_Sucursal";

                cmd = new SqlCommand(consulta, conexion.ObtenerConexion());
                cmd.Parameters.AddWithValue("@Cod_Sucursal", codSucursal);

                dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    sucursal = new ESucursal();
                    sucursal.Cod_Sucursal = Convert.ToInt32(dr["Cod_Sucursal"]);
                    sucursal.Nombre_Sucursal = dr["Nombre_Sucursal"].ToString();
                    sucursal.Direccion = dr["Direccion"].ToString();
                    sucursal.Telefono = dr["Telefono"].ToString();
                    sucursal.Correo = dr["Correo"].ToString();
                    sucursal.Codigo_Postal = dr["Codigo_Postal"].ToString();
                    sucursal.Estado = Convert.ToBoolean(dr["Estado"]);
                    sucursal.Usuario_Auditoria = dr["Usuario_Auditoria"].ToString();
                    sucursal.Fecha_Auditoria = Convert.ToDateTime(dr["Fecha_Auditoria"]);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al buscar sucursal: " + ex.Message);
            }
            finally
            {
                if (dr != null && !dr.IsClosed) dr.Close();
                conexion.CerrarConexion();
                if (cmd != null) cmd.Dispose();
            }

            return sucursal;
        }
    }
}

