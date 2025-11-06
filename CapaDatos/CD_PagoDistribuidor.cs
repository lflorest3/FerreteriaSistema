using System;
using System.Data;
using System.Data.SqlClient;
using CapaEntidades;

namespace CapaDatos
{
    /// <summary>
    /// Clase de acceso a datos para la tabla Pagos_Distribuidores
    /// </summary>
    public class CD_PagoDistribuidor
    {
        private Conexion conexion = Conexion.ObtenerInstancia();

        /// <summary>
        /// Lista todos los pagos de distribuidores
        /// </summary>
        public DataTable Listar()
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = null;

            try
            {
                conexion.AbrirConexion();
                string consulta = "SELECT pd.Cod_Pago_Distribuidor, pd.Cod_Distribuidor, " +
                                 "d.Nombre_Distribuidor, pd.Fecha, pd.Monto, pd.Metodo_Pago, " +
                                 "pd.Referencia_Pago, pd.Estado " +
                                 "FROM Pagos_Distribuidores pd " +
                                 "INNER JOIN Distribuidores d ON pd.Cod_Distribuidor = d.Cod_Distribuidor " +
                                 "WHERE pd.Estado = 1 ORDER BY pd.Fecha DESC";

                da = new SqlDataAdapter(consulta, conexion.ObtenerConexion());
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al listar pagos de distribuidores: " + ex.Message);
            }
            finally
            {
                conexion.CerrarConexion();
                if (da != null) da.Dispose();
            }

            return dt;
        }

        /// <summary>
        /// Inserta un nuevo pago de distribuidor
        /// </summary>
        public bool Insertar(EPagoDistribuidor pago)
        {
            bool resultado = false;
            SqlCommand cmd = null;

            try
            {
                conexion.AbrirConexion();
                string consulta = "INSERT INTO Pagos_Distribuidores (Cod_Distribuidor, Fecha, Monto, " +
                                 "Metodo_Pago, Referencia_Pago, Estado, Usuario_Auditoria) " +
                                 "VALUES (@Cod_Distribuidor, @Fecha, @Monto, " +
                                 "@Metodo_Pago, @Referencia_Pago, @Estado, @Usuario_Auditoria)";

                cmd = new SqlCommand(consulta, conexion.ObtenerConexion());
                cmd.Parameters.AddWithValue("@Cod_Distribuidor", pago.Cod_Distribuidor);
                cmd.Parameters.AddWithValue("@Fecha", pago.Fecha);
                cmd.Parameters.AddWithValue("@Monto", pago.Monto);
                cmd.Parameters.AddWithValue("@Metodo_Pago", (object)pago.Metodo_Pago ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Referencia_Pago", (object)pago.Referencia_Pago ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Estado", pago.Estado);
                cmd.Parameters.AddWithValue("@Usuario_Auditoria", pago.Usuario_Auditoria);

                resultado = cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al insertar pago de distribuidor: " + ex.Message);
            }
            finally
            {
                conexion.CerrarConexion();
                if (cmd != null) cmd.Dispose();
            }

            return resultado;
        }

        /// <summary>
        /// Actualiza un pago de distribuidor existente
        /// </summary>
        public bool Actualizar(EPagoDistribuidor pago)
        {
            bool resultado = false;
            SqlCommand cmd = null;

            try
            {
                conexion.AbrirConexion();
                string consulta = "UPDATE Pagos_Distribuidores SET Cod_Distribuidor = @Cod_Distribuidor, " +
                                 "Fecha = @Fecha, Monto = @Monto, Metodo_Pago = @Metodo_Pago, " +
                                 "Referencia_Pago = @Referencia_Pago, Estado = @Estado, " +
                                 "Usuario_Auditoria = @Usuario_Auditoria " +
                                 "WHERE Cod_Pago_Distribuidor = @Cod_Pago_Distribuidor";

                cmd = new SqlCommand(consulta, conexion.ObtenerConexion());
                cmd.Parameters.AddWithValue("@Cod_Pago_Distribuidor", pago.Cod_Pago_Distribuidor);
                cmd.Parameters.AddWithValue("@Cod_Distribuidor", pago.Cod_Distribuidor);
                cmd.Parameters.AddWithValue("@Fecha", pago.Fecha);
                cmd.Parameters.AddWithValue("@Monto", pago.Monto);
                cmd.Parameters.AddWithValue("@Metodo_Pago", (object)pago.Metodo_Pago ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Referencia_Pago", (object)pago.Referencia_Pago ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Estado", pago.Estado);
                cmd.Parameters.AddWithValue("@Usuario_Auditoria", pago.Usuario_Auditoria);

                resultado = cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al actualizar pago de distribuidor: " + ex.Message);
            }
            finally
            {
                conexion.CerrarConexion();
                if (cmd != null) cmd.Dispose();
            }

            return resultado;
        }

        /// <summary>
        /// Elimina lógicamente un pago de distribuidor
        /// </summary>
        public bool Eliminar(int codPagoDistribuidor)
        {
            bool resultado = false;
            SqlCommand cmd = null;

            try
            {
                conexion.AbrirConexion();
                string consulta = "UPDATE Pagos_Distribuidores SET Estado = 0 WHERE Cod_Pago_Distribuidor = @Cod_Pago_Distribuidor";

                cmd = new SqlCommand(consulta, conexion.ObtenerConexion());
                cmd.Parameters.AddWithValue("@Cod_Pago_Distribuidor", codPagoDistribuidor);

                resultado = cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar pago de distribuidor: " + ex.Message);
            }
            finally
            {
                conexion.CerrarConexion();
                if (cmd != null) cmd.Dispose();
            }

            return resultado;
        }

        /// <summary>
        /// Busca un pago de distribuidor por su código
        /// </summary>
        public EPagoDistribuidor BuscarPorId(int codPagoDistribuidor)
        {
            EPagoDistribuidor pago = null;
            SqlDataReader dr = null;
            SqlCommand cmd = null;

            try
            {
                conexion.AbrirConexion();
                string consulta = "SELECT Cod_Pago_Distribuidor, Cod_Distribuidor, Fecha, Monto, " +
                                 "Metodo_Pago, Referencia_Pago, Estado, Usuario_Auditoria, Fecha_Auditoria " +
                                 "FROM Pagos_Distribuidores WHERE Cod_Pago_Distribuidor = @Cod_Pago_Distribuidor";

                cmd = new SqlCommand(consulta, conexion.ObtenerConexion());
                cmd.Parameters.AddWithValue("@Cod_Pago_Distribuidor", codPagoDistribuidor);

                dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    pago = new EPagoDistribuidor();
                    pago.Cod_Pago_Distribuidor = Convert.ToInt32(dr["Cod_Pago_Distribuidor"]);
                    pago.Cod_Distribuidor = Convert.ToInt32(dr["Cod_Distribuidor"]);
                    pago.Fecha = Convert.ToDateTime(dr["Fecha"]);
                    pago.Monto = Convert.ToDecimal(dr["Monto"]);
                    pago.Metodo_Pago = dr["Metodo_Pago"].ToString();
                    pago.Referencia_Pago = dr["Referencia_Pago"].ToString();
                    pago.Estado = Convert.ToBoolean(dr["Estado"]);
                    pago.Usuario_Auditoria = dr["Usuario_Auditoria"].ToString();
                    pago.Fecha_Auditoria = Convert.ToDateTime(dr["Fecha_Auditoria"]);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al buscar pago de distribuidor: " + ex.Message);
            }
            finally
            {
                if (dr != null && !dr.IsClosed) dr.Close();
                conexion.CerrarConexion();
                if (cmd != null) cmd.Dispose();
            }

            return pago;
        }
    }
}

