using System;
using System.Data;
using System.Data.SqlClient;
using CapaEntidades;

namespace CapaDatos
{
    /// <summary>
    /// Clase de acceso a datos para la tabla Pagos_Clientes
    /// </summary>
    public class CD_PagoCliente
    {
        private Conexion conexion = Conexion.ObtenerInstancia();

        public DataTable Listar()
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = null;

            try
            {
                conexion.AbrirConexion();
                string consulta = "SELECT pc.Cod_Pago_Cliente, pc.Cod_Venta, c.Nombres AS Nombre_Cliente, " +
                                 "pc.Fecha, pc.Monto, pc.Metodo_Pago, pc.Referencia_Pago, pc.Estado " +
                                 "FROM Pagos_Clientes pc " +
                                 "INNER JOIN Ventas v ON pc.Cod_Venta = v.Cod_Venta " +
                                 "INNER JOIN Clientes c ON v.Cod_Cliente = c.Cod_Cliente " +
                                 "WHERE pc.Estado = 1 ORDER BY pc.Fecha DESC";

                da = new SqlDataAdapter(consulta, conexion.ObtenerConexion());
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al listar pagos de clientes: " + ex.Message);
            }
            finally
            {
                conexion.CerrarConexion();
                if (da != null) da.Dispose();
            }

            return dt;
        }

        public bool Insertar(EPagoCliente pago)
        {
            bool resultado = false;
            SqlCommand cmd = null;

            try
            {
                conexion.AbrirConexion();
                string consulta = "INSERT INTO Pagos_Clientes (Cod_Venta, Fecha, Monto, Metodo_Pago, " +
                                 "Referencia_Pago, Estado, Usuario_Auditoria) " +
                                 "VALUES (@Cod_Venta, @Fecha, @Monto, @Metodo_Pago, " +
                                 "@Referencia_Pago, @Estado, @Usuario_Auditoria)";

                cmd = new SqlCommand(consulta, conexion.ObtenerConexion());
                cmd.Parameters.AddWithValue("@Cod_Venta", pago.Cod_Venta);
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
                throw new Exception("Error al insertar pago de cliente: " + ex.Message);
            }
            finally
            {
                conexion.CerrarConexion();
                if (cmd != null) cmd.Dispose();
            }

            return resultado;
        }

        public bool Actualizar(EPagoCliente pago)
        {
            bool resultado = false;
            SqlCommand cmd = null;

            try
            {
                conexion.AbrirConexion();
                string consulta = "UPDATE Pagos_Clientes SET Cod_Venta = @Cod_Venta, Fecha = @Fecha, " +
                                 "Monto = @Monto, Metodo_Pago = @Metodo_Pago, Referencia_Pago = @Referencia_Pago, " +
                                 "Estado = @Estado, Usuario_Auditoria = @Usuario_Auditoria " +
                                 "WHERE Cod_Pago_Cliente = @Cod_Pago_Cliente";

                cmd = new SqlCommand(consulta, conexion.ObtenerConexion());
                cmd.Parameters.AddWithValue("@Cod_Pago_Cliente", pago.Cod_Pago_Cliente);
                cmd.Parameters.AddWithValue("@Cod_Venta", pago.Cod_Venta);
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
                throw new Exception("Error al actualizar pago de cliente: " + ex.Message);
            }
            finally
            {
                conexion.CerrarConexion();
                if (cmd != null) cmd.Dispose();
            }

            return resultado;
        }

        public bool Eliminar(int codPagoCliente)
        {
            bool resultado = false;
            SqlCommand cmd = null;

            try
            {
                conexion.AbrirConexion();
                string consulta = "UPDATE Pagos_Clientes SET Estado = 0 WHERE Cod_Pago_Cliente = @Cod_Pago_Cliente";

                cmd = new SqlCommand(consulta, conexion.ObtenerConexion());
                cmd.Parameters.AddWithValue("@Cod_Pago_Cliente", codPagoCliente);

                resultado = cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar pago de cliente: " + ex.Message);
            }
            finally
            {
                conexion.CerrarConexion();
                if (cmd != null) cmd.Dispose();
            }

            return resultado;
        }

        public EPagoCliente BuscarPorId(int codPagoCliente)
        {
            EPagoCliente pago = null;
            SqlDataReader dr = null;
            SqlCommand cmd = null;

            try
            {
                conexion.AbrirConexion();
                string consulta = "SELECT Cod_Pago_Cliente, Cod_Venta, Fecha, Monto, Metodo_Pago, " +
                                 "Referencia_Pago, Estado, Usuario_Auditoria, Fecha_Auditoria " +
                                 "FROM Pagos_Clientes WHERE Cod_Pago_Cliente = @Cod_Pago_Cliente";

                cmd = new SqlCommand(consulta, conexion.ObtenerConexion());
                cmd.Parameters.AddWithValue("@Cod_Pago_Cliente", codPagoCliente);

                dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    pago = new EPagoCliente();
                    pago.Cod_Pago_Cliente = Convert.ToInt32(dr["Cod_Pago_Cliente"]);
                    pago.Cod_Venta = Convert.ToInt32(dr["Cod_Venta"]);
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
                throw new Exception("Error al buscar pago de cliente: " + ex.Message);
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

