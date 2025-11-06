using System;
using System.Data;
using System.Data.SqlClient;
using CapaEntidades;

namespace CapaDatos
{
    /// <summary>
    /// Clase de acceso a datos para la tabla Ventas
    /// </summary>
    public class CD_Venta
    {
        private Conexion conexion = Conexion.ObtenerInstancia();

        public DataTable Listar()
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = null;

            try
            {
                conexion.AbrirConexion();
                string consulta = "SELECT v.Cod_Venta, v.Cod_Cliente, c.Nombres AS Nombre_Cliente, " +
                                 "v.Cod_Sucursal, s.Nombre_Sucursal, v.Fecha_Venta, v.Total_Venta, " +
                                 "v.Metodo_Pago, v.Estado " +
                                 "FROM Ventas v " +
                                 "INNER JOIN Clientes c ON v.Cod_Cliente = c.Cod_Cliente " +
                                 "INNER JOIN Sucursales s ON v.Cod_Sucursal = s.Cod_Sucursal " +
                                 "WHERE v.Estado = 1 ORDER BY v.Fecha_Venta DESC";

                da = new SqlDataAdapter(consulta, conexion.ObtenerConexion());
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al listar ventas: " + ex.Message);
            }
            finally
            {
                conexion.CerrarConexion();
                if (da != null) da.Dispose();
            }

            return dt;
        }

        public bool Insertar(EVenta venta)
        {
            bool resultado = false;
            SqlCommand cmd = null;

            try
            {
                conexion.AbrirConexion();
                string consulta = "INSERT INTO Ventas (Cod_Cliente, Cod_Sucursal, Fecha_Venta, " +
                                 "Total_Venta, Metodo_Pago, Estado, Usuario_Auditoria) " +
                                 "VALUES (@Cod_Cliente, @Cod_Sucursal, @Fecha_Venta, " +
                                 "@Total_Venta, @Metodo_Pago, @Estado, @Usuario_Auditoria)";

                cmd = new SqlCommand(consulta, conexion.ObtenerConexion());
                cmd.Parameters.AddWithValue("@Cod_Cliente", venta.Cod_Cliente);
                cmd.Parameters.AddWithValue("@Cod_Sucursal", venta.Cod_Sucursal);
                cmd.Parameters.AddWithValue("@Fecha_Venta", venta.Fecha_Venta);
                cmd.Parameters.AddWithValue("@Total_Venta", venta.Total_Venta);
                cmd.Parameters.AddWithValue("@Metodo_Pago", (object)venta.Metodo_Pago ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Estado", venta.Estado);
                cmd.Parameters.AddWithValue("@Usuario_Auditoria", venta.Usuario_Auditoria);

                resultado = cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al insertar venta: " + ex.Message);
            }
            finally
            {
                conexion.CerrarConexion();
                if (cmd != null) cmd.Dispose();
            }

            return resultado;
        }

        public bool Actualizar(EVenta venta)
        {
            bool resultado = false;
            SqlCommand cmd = null;

            try
            {
                conexion.AbrirConexion();
                string consulta = "UPDATE Ventas SET Cod_Cliente = @Cod_Cliente, Cod_Sucursal = @Cod_Sucursal, " +
                                 "Fecha_Venta = @Fecha_Venta, Total_Venta = @Total_Venta, " +
                                 "Metodo_Pago = @Metodo_Pago, Estado = @Estado, " +
                                 "Usuario_Auditoria = @Usuario_Auditoria WHERE Cod_Venta = @Cod_Venta";

                cmd = new SqlCommand(consulta, conexion.ObtenerConexion());
                cmd.Parameters.AddWithValue("@Cod_Venta", venta.Cod_Venta);
                cmd.Parameters.AddWithValue("@Cod_Cliente", venta.Cod_Cliente);
                cmd.Parameters.AddWithValue("@Cod_Sucursal", venta.Cod_Sucursal);
                cmd.Parameters.AddWithValue("@Fecha_Venta", venta.Fecha_Venta);
                cmd.Parameters.AddWithValue("@Total_Venta", venta.Total_Venta);
                cmd.Parameters.AddWithValue("@Metodo_Pago", (object)venta.Metodo_Pago ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Estado", venta.Estado);
                cmd.Parameters.AddWithValue("@Usuario_Auditoria", venta.Usuario_Auditoria);

                resultado = cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al actualizar venta: " + ex.Message);
            }
            finally
            {
                conexion.CerrarConexion();
                if (cmd != null) cmd.Dispose();
            }

            return resultado;
        }

        public bool Eliminar(int codVenta)
        {
            bool resultado = false;
            SqlCommand cmd = null;

            try
            {
                conexion.AbrirConexion();
                string consulta = "UPDATE Ventas SET Estado = 0 WHERE Cod_Venta = @Cod_Venta";

                cmd = new SqlCommand(consulta, conexion.ObtenerConexion());
                cmd.Parameters.AddWithValue("@Cod_Venta", codVenta);

                resultado = cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar venta: " + ex.Message);
            }
            finally
            {
                conexion.CerrarConexion();
                if (cmd != null) cmd.Dispose();
            }

            return resultado;
        }

        public EVenta BuscarPorId(int codVenta)
        {
            EVenta venta = null;
            SqlDataReader dr = null;
            SqlCommand cmd = null;

            try
            {
                conexion.AbrirConexion();
                string consulta = "SELECT Cod_Venta, Cod_Cliente, Cod_Sucursal, Fecha_Venta, " +
                                 "Total_Venta, Metodo_Pago, Estado, Usuario_Auditoria, Fecha_Auditoria " +
                                 "FROM Ventas WHERE Cod_Venta = @Cod_Venta";

                cmd = new SqlCommand(consulta, conexion.ObtenerConexion());
                cmd.Parameters.AddWithValue("@Cod_Venta", codVenta);

                dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    venta = new EVenta();
                    venta.Cod_Venta = Convert.ToInt32(dr["Cod_Venta"]);
                    venta.Cod_Cliente = Convert.ToInt32(dr["Cod_Cliente"]);
                    venta.Cod_Sucursal = Convert.ToInt32(dr["Cod_Sucursal"]);
                    venta.Fecha_Venta = Convert.ToDateTime(dr["Fecha_Venta"]);
                    venta.Total_Venta = Convert.ToDecimal(dr["Total_Venta"]);
                    venta.Metodo_Pago = dr["Metodo_Pago"].ToString();
                    venta.Estado = Convert.ToBoolean(dr["Estado"]);
                    venta.Usuario_Auditoria = dr["Usuario_Auditoria"].ToString();
                    venta.Fecha_Auditoria = Convert.ToDateTime(dr["Fecha_Auditoria"]);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al buscar venta: " + ex.Message);
            }
            finally
            {
                if (dr != null && !dr.IsClosed) dr.Close();
                conexion.CerrarConexion();
                if (cmd != null) cmd.Dispose();
            }

            return venta;
        }
    }
}

