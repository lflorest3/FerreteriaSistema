using System;
using System.Data;
using System.Data.SqlClient;
using CapaEntidades;

namespace CapaDatos
{
    /// <summary>
    /// Clase de acceso a datos para la tabla Distribuidores
    /// </summary>
    public class CD_Distribuidor
    {
        private Conexion conexion = Conexion.ObtenerInstancia();

        /// <summary>
        /// Lista todos los distribuidores activos
        /// </summary>
        public DataTable Listar()
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = null;

            try
            {
                conexion.AbrirConexion();
                string consulta = "SELECT Cod_Distribuidor, Nombre_Distribuidor, Telefono, Correo, " +
                                 "Direccion, Estado, Usuario_Auditoria, Fecha_Auditoria " +
                                 "FROM Distribuidores WHERE Estado = 1 ORDER BY Nombre_Distribuidor";

                da = new SqlDataAdapter(consulta, conexion.ObtenerConexion());
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al listar distribuidores: " + ex.Message);
            }
            finally
            {
                conexion.CerrarConexion();
                if (da != null) da.Dispose();
            }

            return dt;
        }

        /// <summary>
        /// Inserta un nuevo distribuidor
        /// </summary>
        public bool Insertar(EDistribuidor distribuidor)
        {
            bool resultado = false;
            SqlCommand cmd = null;

            try
            {
                conexion.AbrirConexion();
                string consulta = "INSERT INTO Distribuidores (Nombre_Distribuidor, Telefono, Correo, " +
                                 "Direccion, Estado, Usuario_Auditoria) " +
                                 "VALUES (@Nombre_Distribuidor, @Telefono, @Correo, " +
                                 "@Direccion, @Estado, @Usuario_Auditoria)";

                cmd = new SqlCommand(consulta, conexion.ObtenerConexion());
                cmd.Parameters.AddWithValue("@Nombre_Distribuidor", distribuidor.Nombre_Distribuidor);
                cmd.Parameters.AddWithValue("@Telefono", (object)distribuidor.Telefono ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Correo", (object)distribuidor.Correo ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Direccion", (object)distribuidor.Direccion ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Estado", distribuidor.Estado);
                cmd.Parameters.AddWithValue("@Usuario_Auditoria", distribuidor.Usuario_Auditoria);

                resultado = cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al insertar distribuidor: " + ex.Message);
            }
            finally
            {
                conexion.CerrarConexion();
                if (cmd != null) cmd.Dispose();
            }

            return resultado;
        }

        /// <summary>
        /// Actualiza un distribuidor existente
        /// </summary>
        public bool Actualizar(EDistribuidor distribuidor)
        {
            bool resultado = false;
            SqlCommand cmd = null;

            try
            {
                conexion.AbrirConexion();
                string consulta = "UPDATE Distribuidores SET Nombre_Distribuidor = @Nombre_Distribuidor, " +
                                 "Telefono = @Telefono, Correo = @Correo, Direccion = @Direccion, " +
                                 "Estado = @Estado, Usuario_Auditoria = @Usuario_Auditoria " +
                                 "WHERE Cod_Distribuidor = @Cod_Distribuidor";

                cmd = new SqlCommand(consulta, conexion.ObtenerConexion());
                cmd.Parameters.AddWithValue("@Cod_Distribuidor", distribuidor.Cod_Distribuidor);
                cmd.Parameters.AddWithValue("@Nombre_Distribuidor", distribuidor.Nombre_Distribuidor);
                cmd.Parameters.AddWithValue("@Telefono", (object)distribuidor.Telefono ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Correo", (object)distribuidor.Correo ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Direccion", (object)distribuidor.Direccion ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Estado", distribuidor.Estado);
                cmd.Parameters.AddWithValue("@Usuario_Auditoria", distribuidor.Usuario_Auditoria);

                resultado = cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al actualizar distribuidor: " + ex.Message);
            }
            finally
            {
                conexion.CerrarConexion();
                if (cmd != null) cmd.Dispose();
            }

            return resultado;
        }

        /// <summary>
        /// Elimina lógicamente un distribuidor (cambia estado a false)
        /// </summary>
        public bool Eliminar(int codDistribuidor)
        {
            bool resultado = false;
            SqlCommand cmd = null;

            try
            {
                conexion.AbrirConexion();
                string consulta = "UPDATE Distribuidores SET Estado = 0 WHERE Cod_Distribuidor = @Cod_Distribuidor";

                cmd = new SqlCommand(consulta, conexion.ObtenerConexion());
                cmd.Parameters.AddWithValue("@Cod_Distribuidor", codDistribuidor);

                resultado = cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar distribuidor: " + ex.Message);
            }
            finally
            {
                conexion.CerrarConexion();
                if (cmd != null) cmd.Dispose();
            }

            return resultado;
        }

        /// <summary>
        /// Busca un distribuidor por su código
        /// </summary>
        public EDistribuidor BuscarPorId(int codDistribuidor)
        {
            EDistribuidor distribuidor = null;
            SqlDataReader dr = null;
            SqlCommand cmd = null;

            try
            {
                conexion.AbrirConexion();
                string consulta = "SELECT Cod_Distribuidor, Nombre_Distribuidor, Telefono, Correo, " +
                                 "Direccion, Estado, Usuario_Auditoria, Fecha_Auditoria " +
                                 "FROM Distribuidores WHERE Cod_Distribuidor = @Cod_Distribuidor";

                cmd = new SqlCommand(consulta, conexion.ObtenerConexion());
                cmd.Parameters.AddWithValue("@Cod_Distribuidor", codDistribuidor);

                dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    distribuidor = new EDistribuidor();
                    distribuidor.Cod_Distribuidor = Convert.ToInt32(dr["Cod_Distribuidor"]);
                    distribuidor.Nombre_Distribuidor = dr["Nombre_Distribuidor"].ToString();
                    distribuidor.Telefono = dr["Telefono"].ToString();
                    distribuidor.Correo = dr["Correo"].ToString();
                    distribuidor.Direccion = dr["Direccion"].ToString();
                    distribuidor.Estado = Convert.ToBoolean(dr["Estado"]);
                    distribuidor.Usuario_Auditoria = dr["Usuario_Auditoria"].ToString();
                    distribuidor.Fecha_Auditoria = Convert.ToDateTime(dr["Fecha_Auditoria"]);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al buscar distribuidor: " + ex.Message);
            }
            finally
            {
                if (dr != null && !dr.IsClosed) dr.Close();
                conexion.CerrarConexion();
                if (cmd != null) cmd.Dispose();
            }

            return distribuidor;
        }
    }
}

