using System;
using System.Data;
using System.Data.SqlClient;
using CapaEntidades;

namespace CapaDatos
{
    /// <summary>
    /// Clase de acceso a datos para la tabla Envios
    /// </summary>
    public class CD_Envio
    {
        private Conexion conexion = Conexion.ObtenerInstancia();

        /// <summary>
        /// Lista todos los envíos
        /// </summary>
        public DataTable Listar()
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = null;

            try
            {
                conexion.AbrirConexion();
                string consulta = "SELECT e.Cod_Envio, e.Cod_Venta, v.Cod_Cliente, c.Nombres AS Nombre_Cliente, " +
                                 "e.Fecha_Envio, e.Direccion_Envio, e.Vehiculo_Asignado, " +
                                 "e.Costo_Envio, e.Estado, e.Usuario_Auditoria, e.Fecha_Auditoria " +
                                 "FROM Envios e " +
                                 "INNER JOIN Ventas v ON e.Cod_Venta = v.Cod_Venta " +
                                 "INNER JOIN Clientes c ON v.Cod_Cliente = c.Cod_Cliente " +
                                 "ORDER BY e.Fecha_Envio DESC";

                da = new SqlDataAdapter(consulta, conexion.ObtenerConexion());
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al listar envíos: " + ex.Message);
            }
            finally
            {
                conexion.CerrarConexion();
                if (da != null) da.Dispose();
            }

            return dt;
        }

        /// <summary>
        /// Inserta un nuevo envío
        /// </summary>
        public bool Insertar(EEnvio envio)
        {
            bool resultado = false;
            SqlCommand cmd = null;

            try
            {
                conexion.AbrirConexion();
                string consulta = "INSERT INTO Envios (Cod_Venta, Fecha_Envio, Direccion_Envio, " +
                                 "Vehiculo_Asignado, Costo_Envio, Estado, Usuario_Auditoria) " +
                                 "VALUES (@Cod_Venta, @Fecha_Envio, @Direccion_Envio, " +
                                 "@Vehiculo_Asignado, @Costo_Envio, @Estado, @Usuario_Auditoria)";

                cmd = new SqlCommand(consulta, conexion.ObtenerConexion());
                cmd.Parameters.AddWithValue("@Cod_Venta", envio.Cod_Venta);
                cmd.Parameters.AddWithValue("@Fecha_Envio", envio.Fecha_Envio);
                cmd.Parameters.AddWithValue("@Direccion_Envio", envio.Direccion_Envio);
                cmd.Parameters.AddWithValue("@Vehiculo_Asignado", (object)envio.Vehiculo_Asignado ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Costo_Envio", envio.Costo_Envio);
                cmd.Parameters.AddWithValue("@Estado", envio.Estado);
                cmd.Parameters.AddWithValue("@Usuario_Auditoria", envio.Usuario_Auditoria);

                resultado = cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al insertar envío: " + ex.Message);
            }
            finally
            {
                conexion.CerrarConexion();
                if (cmd != null) cmd.Dispose();
            }

            return resultado;
        }

        /// <summary>
        /// Actualiza un envío existente
        /// </summary>
        public bool Actualizar(EEnvio envio)
        {
            bool resultado = false;
            SqlCommand cmd = null;

            try
            {
                conexion.AbrirConexion();
                string consulta = "UPDATE Envios SET Cod_Venta = @Cod_Venta, Fecha_Envio = @Fecha_Envio, " +
                                 "Direccion_Envio = @Direccion_Envio, Vehiculo_Asignado = @Vehiculo_Asignado, " +
                                 "Costo_Envio = @Costo_Envio, Estado = @Estado, " +
                                 "Usuario_Auditoria = @Usuario_Auditoria WHERE Cod_Envio = @Cod_Envio";

                cmd = new SqlCommand(consulta, conexion.ObtenerConexion());
                cmd.Parameters.AddWithValue("@Cod_Envio", envio.Cod_Envio);
                cmd.Parameters.AddWithValue("@Cod_Venta", envio.Cod_Venta);
                cmd.Parameters.AddWithValue("@Fecha_Envio", envio.Fecha_Envio);
                cmd.Parameters.AddWithValue("@Direccion_Envio", envio.Direccion_Envio);
                cmd.Parameters.AddWithValue("@Vehiculo_Asignado", (object)envio.Vehiculo_Asignado ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Costo_Envio", envio.Costo_Envio);
                cmd.Parameters.AddWithValue("@Estado", envio.Estado);
                cmd.Parameters.AddWithValue("@Usuario_Auditoria", envio.Usuario_Auditoria);

                resultado = cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al actualizar envío: " + ex.Message);
            }
            finally
            {
                conexion.CerrarConexion();
                if (cmd != null) cmd.Dispose();
            }

            return resultado;
        }

        /// <summary>
        /// Elimina lógicamente un envío
        /// </summary>
        public bool Eliminar(int codEnvio)
        {
            bool resultado = false;
            SqlCommand cmd = null;

            try
            {
                conexion.AbrirConexion();
                string consulta = "UPDATE Envios SET Estado = 'Cancelado' WHERE Cod_Envio = @Cod_Envio";

                cmd = new SqlCommand(consulta, conexion.ObtenerConexion());
                cmd.Parameters.AddWithValue("@Cod_Envio", codEnvio);

                resultado = cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar envío: " + ex.Message);
            }
            finally
            {
                conexion.CerrarConexion();
                if (cmd != null) cmd.Dispose();
            }

            return resultado;
        }

        /// <summary>
        /// Busca un envío por su código
        /// </summary>
        public EEnvio BuscarPorId(int codEnvio)
        {
            EEnvio envio = null;
            SqlDataReader dr = null;
            SqlCommand cmd = null;

            try
            {
                conexion.AbrirConexion();
                string consulta = "SELECT Cod_Envio, Cod_Venta, Fecha_Envio, Direccion_Envio, " +
                                 "Vehiculo_Asignado, Costo_Envio, Estado, Usuario_Auditoria, Fecha_Auditoria " +
                                 "FROM Envios WHERE Cod_Envio = @Cod_Envio";

                cmd = new SqlCommand(consulta, conexion.ObtenerConexion());
                cmd.Parameters.AddWithValue("@Cod_Envio", codEnvio);

                dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    envio = new EEnvio();
                    envio.Cod_Envio = Convert.ToInt32(dr["Cod_Envio"]);
                    envio.Cod_Venta = Convert.ToInt32(dr["Cod_Venta"]);
                    envio.Fecha_Envio = Convert.ToDateTime(dr["Fecha_Envio"]);
                    envio.Direccion_Envio = dr["Direccion_Envio"].ToString();
                    envio.Vehiculo_Asignado = dr["Vehiculo_Asignado"].ToString();
                    envio.Costo_Envio = Convert.ToDecimal(dr["Costo_Envio"]);
                    envio.Estado = dr["Estado"].ToString();
                    envio.Usuario_Auditoria = dr["Usuario_Auditoria"].ToString();
                    envio.Fecha_Auditoria = Convert.ToDateTime(dr["Fecha_Auditoria"]);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al buscar envío: " + ex.Message);
            }
            finally
            {
                if (dr != null && !dr.IsClosed) dr.Close();
                conexion.CerrarConexion();
                if (cmd != null) cmd.Dispose();
            }

            return envio;
        }
    }
}

