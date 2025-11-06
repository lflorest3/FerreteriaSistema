using System;
using System.Data;
using System.Data.SqlClient;
using CapaEntidades;

namespace CapaDatos
{
    /// <summary>
    /// Clase de acceso a datos para la tabla Pagos_Empleados
    /// </summary>
    public class CD_PagoEmpleado
    {
        private Conexion conexion = Conexion.ObtenerInstancia();

        /// <summary>
        /// Lista todos los pagos de empleados
        /// </summary>
        public DataTable Listar()
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = null;

            try
            {
                conexion.AbrirConexion();
                string consulta = "SELECT pe.Cod_Pago_Empleado, pe.Cod_Empleado, e.Nombres AS Nombre_Empleado, " +
                                 "pe.Año, pe.Mes, pe.Fecha, pe.Salario_Base, pe.Horas_Extras, pe.Bonos, " +
                                 "pe.Descuentos, pe.Pago_Total, pe.Estado " +
                                 "FROM Pagos_Empleados pe " +
                                 "INNER JOIN Empleados e ON pe.Cod_Empleado = e.Cod_Empleado " +
                                 "WHERE pe.Estado = 1 ORDER BY pe.Fecha DESC";

                da = new SqlDataAdapter(consulta, conexion.ObtenerConexion());
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al listar pagos de empleados: " + ex.Message);
            }
            finally
            {
                conexion.CerrarConexion();
                if (da != null) da.Dispose();
            }

            return dt;
        }

        /// <summary>
        /// Inserta un nuevo pago de empleado
        /// </summary>
        public bool Insertar(EPagoEmpleado pago)
        {
            bool resultado = false;
            SqlCommand cmd = null;

            try
            {
                // Verificar si ya existe un pago para ese empleado en ese mes y año
                if (ExistePago(pago.Cod_Empleado, pago.Año, pago.Mes))
                {
                    throw new Exception("Ya existe un pago registrado para este empleado en el mes y año especificados.");
                }

                conexion.AbrirConexion();
                string consulta = "INSERT INTO Pagos_Empleados (Cod_Empleado, Año, Mes, Fecha, Salario_Base, " +
                                 "Horas_Extras, Bonos, Descuentos, Pago_Total, Estado, Usuario_Auditoria) " +
                                 "VALUES (@Cod_Empleado, @Año, @Mes, @Fecha, @Salario_Base, " +
                                 "@Horas_Extras, @Bonos, @Descuentos, @Pago_Total, @Estado, @Usuario_Auditoria)";

                cmd = new SqlCommand(consulta, conexion.ObtenerConexion());
                cmd.Parameters.AddWithValue("@Cod_Empleado", pago.Cod_Empleado);
                cmd.Parameters.AddWithValue("@Año", pago.Año);
                cmd.Parameters.AddWithValue("@Mes", pago.Mes);
                cmd.Parameters.AddWithValue("@Fecha", pago.Fecha);
                cmd.Parameters.AddWithValue("@Salario_Base", pago.Salario_Base);
                cmd.Parameters.AddWithValue("@Horas_Extras", pago.Horas_Extras);
                cmd.Parameters.AddWithValue("@Bonos", pago.Bonos);
                cmd.Parameters.AddWithValue("@Descuentos", pago.Descuentos);
                cmd.Parameters.AddWithValue("@Pago_Total", pago.Pago_Total);
                cmd.Parameters.AddWithValue("@Estado", pago.Estado);
                cmd.Parameters.AddWithValue("@Usuario_Auditoria", pago.Usuario_Auditoria);

                resultado = cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al insertar pago de empleado: " + ex.Message);
            }
            finally
            {
                conexion.CerrarConexion();
                if (cmd != null) cmd.Dispose();
            }

            return resultado;
        }

        /// <summary>
        /// Actualiza un pago de empleado existente
        /// </summary>
        public bool Actualizar(EPagoEmpleado pago)
        {
            bool resultado = false;
            SqlCommand cmd = null;

            try
            {
                conexion.AbrirConexion();
                string consulta = "UPDATE Pagos_Empleados SET Salario_Base = @Salario_Base, " +
                                 "Horas_Extras = @Horas_Extras, Bonos = @Bonos, Descuentos = @Descuentos, " +
                                 "Pago_Total = @Pago_Total, Estado = @Estado, Usuario_Auditoria = @Usuario_Auditoria " +
                                 "WHERE Cod_Pago_Empleado = @Cod_Pago_Empleado";

                cmd = new SqlCommand(consulta, conexion.ObtenerConexion());
                cmd.Parameters.AddWithValue("@Cod_Pago_Empleado", pago.Cod_Pago_Empleado);
                cmd.Parameters.AddWithValue("@Cod_Empleado", pago.Cod_Empleado);
                cmd.Parameters.AddWithValue("@Año", pago.Año);
                cmd.Parameters.AddWithValue("@Mes", pago.Mes);
                cmd.Parameters.AddWithValue("@Fecha", pago.Fecha);
                cmd.Parameters.AddWithValue("@Salario_Base", pago.Salario_Base);
                cmd.Parameters.AddWithValue("@Horas_Extras", pago.Horas_Extras);
                cmd.Parameters.AddWithValue("@Bonos", pago.Bonos);
                cmd.Parameters.AddWithValue("@Descuentos", pago.Descuentos);
                cmd.Parameters.AddWithValue("@Pago_Total", pago.Pago_Total);
                cmd.Parameters.AddWithValue("@Estado", pago.Estado);
                cmd.Parameters.AddWithValue("@Usuario_Auditoria", pago.Usuario_Auditoria);

                resultado = cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al actualizar pago de empleado: " + ex.Message);
            }
            finally
            {
                conexion.CerrarConexion();
                if (cmd != null) cmd.Dispose();
            }

            return resultado;
        }

        /// <summary>
        /// Elimina lógicamente un pago de empleado
        /// </summary>
        public bool Eliminar(int codPagoEmpleado)
        {
            bool resultado = false;
            SqlCommand cmd = null;

            try
            {
                conexion.AbrirConexion();
                string consulta = "UPDATE Pagos_Empleados SET Estado = 0 WHERE Cod_Pago_Empleado = @Cod_Pago_Empleado";

                cmd = new SqlCommand(consulta, conexion.ObtenerConexion());
                cmd.Parameters.AddWithValue("@Cod_Pago_Empleado", codPagoEmpleado);

                resultado = cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar pago de empleado: " + ex.Message);
            }
            finally
            {
                conexion.CerrarConexion();
                if (cmd != null) cmd.Dispose();
            }

            return resultado;
        }

        /// <summary>
        /// Busca un pago de empleado por su código
        /// </summary>
        public EPagoEmpleado BuscarPorId(int codPagoEmpleado)
        {
            EPagoEmpleado pago = null;
            SqlDataReader dr = null;
            SqlCommand cmd = null;

            try
            {
                conexion.AbrirConexion();
                string consulta = "SELECT Cod_Pago_Empleado, Cod_Empleado, Año, Mes, Fecha, Salario_Base, " +
                                 "Horas_Extras, Bonos, Descuentos, Pago_Total, Estado, " +
                                 "Usuario_Auditoria, Fecha_Auditoria " +
                                 "FROM Pagos_Empleados WHERE Cod_Pago_Empleado = @Cod_Pago_Empleado";

                cmd = new SqlCommand(consulta, conexion.ObtenerConexion());
                cmd.Parameters.AddWithValue("@Cod_Pago_Empleado", codPagoEmpleado);

                dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    pago = new EPagoEmpleado();
                    pago.Cod_Pago_Empleado = Convert.ToInt32(dr["Cod_Pago_Empleado"]);
                    pago.Cod_Empleado = Convert.ToInt32(dr["Cod_Empleado"]);
                    pago.Año = Convert.ToInt32(dr["Año"]);
                    pago.Mes = Convert.ToInt32(dr["Mes"]);
                    pago.Fecha = Convert.ToDateTime(dr["Fecha"]);
                    pago.Salario_Base = Convert.ToDecimal(dr["Salario_Base"]);
                    pago.Horas_Extras = Convert.ToDecimal(dr["Horas_Extras"]);
                    pago.Bonos = Convert.ToDecimal(dr["Bonos"]);
                    pago.Descuentos = Convert.ToDecimal(dr["Descuentos"]);
                    pago.Pago_Total = Convert.ToDecimal(dr["Pago_Total"]);
                    pago.Estado = Convert.ToBoolean(dr["Estado"]);
                    pago.Usuario_Auditoria = dr["Usuario_Auditoria"].ToString();
                    pago.Fecha_Auditoria = Convert.ToDateTime(dr["Fecha_Auditoria"]);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al buscar pago de empleado: " + ex.Message);
            }
            finally
            {
                if (dr != null && !dr.IsClosed) dr.Close();
                conexion.CerrarConexion();
                if (cmd != null) cmd.Dispose();
            }

            return pago;
        }

        /// <summary>
        /// Verifica si ya existe un pago para un empleado en un mes y año específicos
        /// </summary>
        private bool ExistePago(int codEmpleado, int año, int mes)
        {
            bool existe = false;
            SqlCommand cmd = null;

            try
            {
                string consulta = "SELECT COUNT(*) FROM Pagos_Empleados " +
                                 "WHERE Cod_Empleado = @Cod_Empleado AND Año = @Año AND Mes = @Mes AND Estado = 1";

                cmd = new SqlCommand(consulta, conexion.ObtenerConexion());
                cmd.Parameters.AddWithValue("@Cod_Empleado", codEmpleado);
                cmd.Parameters.AddWithValue("@Año", año);
                cmd.Parameters.AddWithValue("@Mes", mes);

                int cantidad = Convert.ToInt32(cmd.ExecuteScalar());
                existe = cantidad > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al verificar existencia de pago: " + ex.Message);
            }
            finally
            {
                if (cmd != null) cmd.Dispose();
            }

            return existe;
        }

        /// <summary>
        /// Obtiene el salario base de un empleado
        /// </summary>
        public decimal ObtenerSalarioBase(int codEmpleado)
        {
            decimal salarioBase = 0;
            SqlCommand cmd = null;

            try
            {
                conexion.AbrirConexion();
                string consulta = "SELECT Salario_Base FROM Empleados WHERE Cod_Empleado = @Cod_Empleado AND Estado = 1";

                cmd = new SqlCommand(consulta, conexion.ObtenerConexion());
                cmd.Parameters.AddWithValue("@Cod_Empleado", codEmpleado);

                object resultado = cmd.ExecuteScalar();
                if (resultado != null && resultado != DBNull.Value)
                {
                    salarioBase = Convert.ToDecimal(resultado);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener salario base: " + ex.Message);
            }
            finally
            {
                conexion.CerrarConexion();
                if (cmd != null) cmd.Dispose();
            }

            return salarioBase;
        }
    }
}

