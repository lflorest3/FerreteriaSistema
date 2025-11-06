using System;
using System.Data;
using System.Data.SqlClient;
using CapaEntidades;

namespace CapaDatos
{
    /// <summary>
    /// Clase de acceso a datos para la tabla Detalle_Envios
    /// </summary>
    public class CD_DetalleEnvio
    {
        private Conexion conexion = Conexion.ObtenerInstancia();

        /// <summary>
        /// Lista todos los detalles de envío de un envío específico
        /// </summary>
        public DataTable ListarPorEnvio(int codEnvio)
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = null;

            try
            {
                conexion.AbrirConexion();
                string consulta = "SELECT de.Cod_Detalle_Envio, de.Cod_Envio, de.Cod_Material, " +
                                 "m.Nombre AS Nombre_Material, de.Cantidad, de.Costo_Unitario, " +
                                 "de.Costo_Total, de.Estado " +
                                 "FROM Detalle_Envios de " +
                                 "INNER JOIN Materiales m ON de.Cod_Material = m.Cod_Material " +
                                 "WHERE de.Cod_Envio = @Cod_Envio AND de.Estado = 1";

                da = new SqlDataAdapter(consulta, conexion.ObtenerConexion());
                da.SelectCommand.Parameters.AddWithValue("@Cod_Envio", codEnvio);
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al listar detalles de envío: " + ex.Message);
            }
            finally
            {
                conexion.CerrarConexion();
                if (da != null) da.Dispose();
            }

            return dt;
        }

        /// <summary>
        /// Inserta un nuevo detalle de envío
        /// </summary>
        public bool Insertar(EDetalleEnvio detalle)
        {
            bool resultado = false;
            SqlCommand cmd = null;

            try
            {
                conexion.AbrirConexion();
                string consulta = "INSERT INTO Detalle_Envios (Cod_Envio, Cod_Material, Cantidad, " +
                                 "Costo_Unitario, Costo_Total, Estado, Usuario_Auditoria) " +
                                 "VALUES (@Cod_Envio, @Cod_Material, @Cantidad, " +
                                 "@Costo_Unitario, @Costo_Total, @Estado, @Usuario_Auditoria)";

                cmd = new SqlCommand(consulta, conexion.ObtenerConexion());
                cmd.Parameters.AddWithValue("@Cod_Envio", detalle.Cod_Envio);
                cmd.Parameters.AddWithValue("@Cod_Material", detalle.Cod_Material);
                cmd.Parameters.AddWithValue("@Cantidad", detalle.Cantidad);
                cmd.Parameters.AddWithValue("@Costo_Unitario", detalle.Costo_Unitario);
                cmd.Parameters.AddWithValue("@Costo_Total", detalle.Costo_Total);
                cmd.Parameters.AddWithValue("@Estado", detalle.Estado);
                cmd.Parameters.AddWithValue("@Usuario_Auditoria", detalle.Usuario_Auditoria);

                resultado = cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al insertar detalle de envío: " + ex.Message);
            }
            finally
            {
                conexion.CerrarConexion();
                if (cmd != null) cmd.Dispose();
            }

            return resultado;
        }

        /// <summary>
        /// Actualiza un detalle de envío existente
        /// </summary>
        public bool Actualizar(EDetalleEnvio detalle)
        {
            bool resultado = false;
            SqlCommand cmd = null;

            try
            {
                conexion.AbrirConexion();
                string consulta = "UPDATE Detalle_Envios SET Cod_Material = @Cod_Material, " +
                                 "Cantidad = @Cantidad, Costo_Unitario = @Costo_Unitario, " +
                                 "Costo_Total = @Costo_Total, Estado = @Estado, " +
                                 "Usuario_Auditoria = @Usuario_Auditoria " +
                                 "WHERE Cod_Detalle_Envio = @Cod_Detalle_Envio";

                cmd = new SqlCommand(consulta, conexion.ObtenerConexion());
                cmd.Parameters.AddWithValue("@Cod_Detalle_Envio", detalle.Cod_Detalle_Envio);
                cmd.Parameters.AddWithValue("@Cod_Envio", detalle.Cod_Envio);
                cmd.Parameters.AddWithValue("@Cod_Material", detalle.Cod_Material);
                cmd.Parameters.AddWithValue("@Cantidad", detalle.Cantidad);
                cmd.Parameters.AddWithValue("@Costo_Unitario", detalle.Costo_Unitario);
                cmd.Parameters.AddWithValue("@Costo_Total", detalle.Costo_Total);
                cmd.Parameters.AddWithValue("@Estado", detalle.Estado);
                cmd.Parameters.AddWithValue("@Usuario_Auditoria", detalle.Usuario_Auditoria);

                resultado = cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al actualizar detalle de envío: " + ex.Message);
            }
            finally
            {
                conexion.CerrarConexion();
                if (cmd != null) cmd.Dispose();
            }

            return resultado;
        }

        /// <summary>
        /// Elimina lógicamente un detalle de envío
        /// </summary>
        public bool Eliminar(int codDetalleEnvio)
        {
            bool resultado = false;
            SqlCommand cmd = null;

            try
            {
                conexion.AbrirConexion();
                string consulta = "UPDATE Detalle_Envios SET Estado = 0 WHERE Cod_Detalle_Envio = @Cod_Detalle_Envio";

                cmd = new SqlCommand(consulta, conexion.ObtenerConexion());
                cmd.Parameters.AddWithValue("@Cod_Detalle_Envio", codDetalleEnvio);

                resultado = cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar detalle de envío: " + ex.Message);
            }
            finally
            {
                conexion.CerrarConexion();
                if (cmd != null) cmd.Dispose();
            }

            return resultado;
        }

        /// <summary>
        /// Busca un detalle de envío por su código
        /// </summary>
        public EDetalleEnvio BuscarPorId(int codDetalleEnvio)
        {
            EDetalleEnvio detalle = null;
            SqlDataReader dr = null;
            SqlCommand cmd = null;

            try
            {
                conexion.AbrirConexion();
                string consulta = "SELECT Cod_Detalle_Envio, Cod_Envio, Cod_Material, Cantidad, " +
                                 "Costo_Unitario, Costo_Total, Estado, Usuario_Auditoria, Fecha_Auditoria " +
                                 "FROM Detalle_Envios WHERE Cod_Detalle_Envio = @Cod_Detalle_Envio";

                cmd = new SqlCommand(consulta, conexion.ObtenerConexion());
                cmd.Parameters.AddWithValue("@Cod_Detalle_Envio", codDetalleEnvio);

                dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    detalle = new EDetalleEnvio();
                    detalle.Cod_Detalle_Envio = Convert.ToInt32(dr["Cod_Detalle_Envio"]);
                    detalle.Cod_Envio = Convert.ToInt32(dr["Cod_Envio"]);
                    detalle.Cod_Material = Convert.ToInt32(dr["Cod_Material"]);
                    detalle.Cantidad = Convert.ToInt32(dr["Cantidad"]);
                    detalle.Costo_Unitario = Convert.ToDecimal(dr["Costo_Unitario"]);
                    detalle.Costo_Total = Convert.ToDecimal(dr["Costo_Total"]);
                    detalle.Estado = Convert.ToBoolean(dr["Estado"]);
                    detalle.Usuario_Auditoria = dr["Usuario_Auditoria"].ToString();
                    detalle.Fecha_Auditoria = Convert.ToDateTime(dr["Fecha_Auditoria"]);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al buscar detalle de envío: " + ex.Message);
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

