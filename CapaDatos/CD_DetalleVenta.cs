using System;
using System.Data;
using System.Data.SqlClient;
using CapaEntidades;

namespace CapaDatos
{
    /// <summary>
    /// Clase de acceso a datos para la tabla Detalle_Ventas
    /// </summary>
    public class CD_DetalleVenta
    {
        private Conexion conexion = Conexion.ObtenerInstancia();

        /// <summary>
        /// Lista todos los detalles de venta de una venta específica
        /// </summary>
        public DataTable ListarPorVenta(int codVenta)
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = null;

            try
            {
                conexion.AbrirConexion();
                string consulta = "SELECT dv.Cod_Detalle_Venta, dv.Cod_Venta, dv.Cod_Material, m.Nombre AS Nombre_Material, " +
                                 "dv.Cantidad, dv.Precio_Unitario, dv.Descuento, dv.Impuesto, dv.Total, dv.Estado " +
                                 "FROM Detalle_Ventas dv " +
                                 "INNER JOIN Materiales m ON dv.Cod_Material = m.Cod_Material " +
                                 "WHERE dv.Cod_Venta = @Cod_Venta AND dv.Estado = 1";

                da = new SqlDataAdapter(consulta, conexion.ObtenerConexion());
                da.SelectCommand.Parameters.AddWithValue("@Cod_Venta", codVenta);
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al listar detalles de venta: " + ex.Message);
            }
            finally
            {
                conexion.CerrarConexion();
                if (da != null) da.Dispose();
            }

            return dt;
        }

        /// <summary>
        /// Inserta un nuevo detalle de venta
        /// </summary>
        public bool Insertar(EDetalleVenta detalle)
        {
            bool resultado = false;
            SqlCommand cmd = null;

            try
            {
                conexion.AbrirConexion();
                string consulta = "INSERT INTO Detalle_Ventas (Cod_Venta, Cod_Material, Cantidad, Precio_Unitario, " +
                                 "Descuento, Impuesto, Total, Estado, Usuario_Auditoria) " +
                                 "VALUES (@Cod_Venta, @Cod_Material, @Cantidad, @Precio_Unitario, " +
                                 "@Descuento, @Impuesto, @Total, @Estado, @Usuario_Auditoria)";

                cmd = new SqlCommand(consulta, conexion.ObtenerConexion());
                cmd.Parameters.AddWithValue("@Cod_Venta", detalle.Cod_Venta);
                cmd.Parameters.AddWithValue("@Cod_Material", detalle.Cod_Material);
                cmd.Parameters.AddWithValue("@Cantidad", detalle.Cantidad);
                cmd.Parameters.AddWithValue("@Precio_Unitario", detalle.Precio_Unitario);
                cmd.Parameters.AddWithValue("@Descuento", detalle.Descuento);
                cmd.Parameters.AddWithValue("@Impuesto", detalle.Impuesto);
                cmd.Parameters.AddWithValue("@Total", detalle.Total);
                cmd.Parameters.AddWithValue("@Estado", detalle.Estado);
                cmd.Parameters.AddWithValue("@Usuario_Auditoria", detalle.Usuario_Auditoria);

                resultado = cmd.ExecuteNonQuery() > 0;

                // Actualizar total de venta
                if (resultado)
                {
                    ActualizarTotalVenta(detalle.Cod_Venta);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al insertar detalle de venta: " + ex.Message);
            }
            finally
            {
                conexion.CerrarConexion();
                if (cmd != null) cmd.Dispose();
            }

            return resultado;
        }

        /// <summary>
        /// Actualiza un detalle de venta existente
        /// </summary>
        public bool Actualizar(EDetalleVenta detalle)
        {
            bool resultado = false;
            SqlCommand cmd = null;

            try
            {
                conexion.AbrirConexion();
                string consulta = "UPDATE Detalle_Ventas SET Cod_Material = @Cod_Material, Cantidad = @Cantidad, " +
                                 "Precio_Unitario = @Precio_Unitario, Descuento = @Descuento, " +
                                 "Impuesto = @Impuesto, Total = @Total, Estado = @Estado, " +
                                 "Usuario_Auditoria = @Usuario_Auditoria " +
                                 "WHERE Cod_Detalle_Venta = @Cod_Detalle_Venta";

                cmd = new SqlCommand(consulta, conexion.ObtenerConexion());
                cmd.Parameters.AddWithValue("@Cod_Detalle_Venta", detalle.Cod_Detalle_Venta);
                cmd.Parameters.AddWithValue("@Cod_Venta", detalle.Cod_Venta);
                cmd.Parameters.AddWithValue("@Cod_Material", detalle.Cod_Material);
                cmd.Parameters.AddWithValue("@Cantidad", detalle.Cantidad);
                cmd.Parameters.AddWithValue("@Precio_Unitario", detalle.Precio_Unitario);
                cmd.Parameters.AddWithValue("@Descuento", detalle.Descuento);
                cmd.Parameters.AddWithValue("@Impuesto", detalle.Impuesto);
                cmd.Parameters.AddWithValue("@Total", detalle.Total);
                cmd.Parameters.AddWithValue("@Estado", detalle.Estado);
                cmd.Parameters.AddWithValue("@Usuario_Auditoria", detalle.Usuario_Auditoria);

                resultado = cmd.ExecuteNonQuery() > 0;

                // Actualizar total de venta
                if (resultado)
                {
                    ActualizarTotalVenta(detalle.Cod_Venta);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al actualizar detalle de venta: " + ex.Message);
            }
            finally
            {
                conexion.CerrarConexion();
                if (cmd != null) cmd.Dispose();
            }

            return resultado;
        }

        /// <summary>
        /// Elimina lógicamente un detalle de venta
        /// </summary>
        public bool Eliminar(int codDetalleVenta, int codVenta)
        {
            bool resultado = false;
            SqlCommand cmd = null;

            try
            {
                conexion.AbrirConexion();
                string consulta = "UPDATE Detalle_Ventas SET Estado = 0 WHERE Cod_Detalle_Venta = @Cod_Detalle_Venta";

                cmd = new SqlCommand(consulta, conexion.ObtenerConexion());
                cmd.Parameters.AddWithValue("@Cod_Detalle_Venta", codDetalleVenta);

                resultado = cmd.ExecuteNonQuery() > 0;

                // Actualizar total de venta
                if (resultado)
                {
                    ActualizarTotalVenta(codVenta);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar detalle de venta: " + ex.Message);
            }
            finally
            {
                conexion.CerrarConexion();
                if (cmd != null) cmd.Dispose();
            }

            return resultado;
        }

        /// <summary>
        /// Actualiza el total de la venta sumando todos los detalles
        /// </summary>
        private void ActualizarTotalVenta(int codVenta)
        {
            SqlCommand cmd = null;

            try
            {
                string consulta = "UPDATE Ventas SET Total_Venta = " +
                                 "(SELECT ISNULL(SUM(Total), 0) FROM Detalle_Ventas " +
                                 "WHERE Cod_Venta = @Cod_Venta AND Estado = 1) " +
                                 "WHERE Cod_Venta = @Cod_Venta";

                cmd = new SqlCommand(consulta, conexion.ObtenerConexion());
                cmd.Parameters.AddWithValue("@Cod_Venta", codVenta);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al actualizar total de venta: " + ex.Message);
            }
            finally
            {
                if (cmd != null) cmd.Dispose();
            }
        }

        /// <summary>
        /// Busca un detalle de venta por su código
        /// </summary>
        public EDetalleVenta BuscarPorId(int codDetalleVenta)
        {
            EDetalleVenta detalle = null;
            SqlDataReader dr = null;
            SqlCommand cmd = null;

            try
            {
                conexion.AbrirConexion();
                string consulta = "SELECT Cod_Detalle_Venta, Cod_Venta, Cod_Material, Cantidad, " +
                                 "Precio_Unitario, Descuento, Impuesto, Total, Estado, " +
                                 "Usuario_Auditoria, Fecha_Auditoria " +
                                 "FROM Detalle_Ventas WHERE Cod_Detalle_Venta = @Cod_Detalle_Venta";

                cmd = new SqlCommand(consulta, conexion.ObtenerConexion());
                cmd.Parameters.AddWithValue("@Cod_Detalle_Venta", codDetalleVenta);

                dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    detalle = new EDetalleVenta();
                    detalle.Cod_Detalle_Venta = Convert.ToInt32(dr["Cod_Detalle_Venta"]);
                    detalle.Cod_Venta = Convert.ToInt32(dr["Cod_Venta"]);
                    detalle.Cod_Material = Convert.ToInt32(dr["Cod_Material"]);
                    detalle.Cantidad = Convert.ToInt32(dr["Cantidad"]);
                    detalle.Precio_Unitario = Convert.ToDecimal(dr["Precio_Unitario"]);
                    detalle.Descuento = Convert.ToDecimal(dr["Descuento"]);
                    detalle.Impuesto = Convert.ToDecimal(dr["Impuesto"]);
                    detalle.Total = Convert.ToDecimal(dr["Total"]);
                    detalle.Estado = Convert.ToBoolean(dr["Estado"]);
                    detalle.Usuario_Auditoria = dr["Usuario_Auditoria"].ToString();
                    detalle.Fecha_Auditoria = Convert.ToDateTime(dr["Fecha_Auditoria"]);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al buscar detalle de venta: " + ex.Message);
            }
            finally
            {
                if (dr != null && !dr.IsClosed) dr.Close();
                conexion.CerrarConexion();
                if (cmd != null) cmd.Dispose();
            }

            return detalle;
        }
    }
}

