using System;
using System.Data;
using System.Data.SqlClient;
using CapaEntidades;

namespace CapaDatos
{
    /// <summary>
    /// Clase de acceso a datos para la tabla Empleados
    /// </summary>
    public class CD_Empleado
    {
        private Conexion conexion = Conexion.ObtenerInstancia();

        public DataTable Listar()
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = null;

            try
            {
                conexion.AbrirConexion();
                string consulta = "SELECT Cod_Empleado, Nombres, Telefono, Correo, Cargo, Salario_Base, " +
                                 "Fecha_Ingreso, Estado, Usuario_Auditoria, Fecha_Auditoria " +
                                 "FROM Empleados WHERE Estado = 1 ORDER BY Nombres";

                da = new SqlDataAdapter(consulta, conexion.ObtenerConexion());
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al listar empleados: " + ex.Message);
            }
            finally
            {
                conexion.CerrarConexion();
                if (da != null) da.Dispose();
            }

            return dt;
        }

        public bool Insertar(EEmpleado empleado)
        {
            bool resultado = false;
            SqlCommand cmd = null;

            try
            {
                conexion.AbrirConexion();
                string consulta = "INSERT INTO Empleados (Nombres, Telefono, Correo, Cargo, Salario_Base, " +
                                 "Fecha_Ingreso, Estado, Usuario_Auditoria) " +
                                 "VALUES (@Nombres, @Telefono, @Correo, @Cargo, @Salario_Base, " +
                                 "@Fecha_Ingreso, @Estado, @Usuario_Auditoria)";

                cmd = new SqlCommand(consulta, conexion.ObtenerConexion());
                cmd.Parameters.AddWithValue("@Nombres", empleado.Nombres);
                cmd.Parameters.AddWithValue("@Telefono", (object)empleado.Telefono ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Correo", (object)empleado.Correo ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Cargo", empleado.Cargo);
                cmd.Parameters.AddWithValue("@Salario_Base", empleado.Salario_Base);
                cmd.Parameters.AddWithValue("@Fecha_Ingreso", empleado.Fecha_Ingreso);
                cmd.Parameters.AddWithValue("@Estado", empleado.Estado);
                cmd.Parameters.AddWithValue("@Usuario_Auditoria", empleado.Usuario_Auditoria);

                resultado = cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al insertar empleado: " + ex.Message);
            }
            finally
            {
                conexion.CerrarConexion();
                if (cmd != null) cmd.Dispose();
            }

            return resultado;
        }

        public bool Actualizar(EEmpleado empleado)
        {
            bool resultado = false;
            SqlCommand cmd = null;

            try
            {
                conexion.AbrirConexion();
                string consulta = "UPDATE Empleados SET Nombres = @Nombres, Telefono = @Telefono, " +
                                 "Correo = @Correo, Cargo = @Cargo, Salario_Base = @Salario_Base, " +
                                 "Fecha_Ingreso = @Fecha_Ingreso, Estado = @Estado, " +
                                 "Usuario_Auditoria = @Usuario_Auditoria WHERE Cod_Empleado = @Cod_Empleado";

                cmd = new SqlCommand(consulta, conexion.ObtenerConexion());
                cmd.Parameters.AddWithValue("@Cod_Empleado", empleado.Cod_Empleado);
                cmd.Parameters.AddWithValue("@Nombres", empleado.Nombres);
                cmd.Parameters.AddWithValue("@Telefono", (object)empleado.Telefono ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Correo", (object)empleado.Correo ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Cargo", empleado.Cargo);
                cmd.Parameters.AddWithValue("@Salario_Base", empleado.Salario_Base);
                cmd.Parameters.AddWithValue("@Fecha_Ingreso", empleado.Fecha_Ingreso);
                cmd.Parameters.AddWithValue("@Estado", empleado.Estado);
                cmd.Parameters.AddWithValue("@Usuario_Auditoria", empleado.Usuario_Auditoria);

                resultado = cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al actualizar empleado: " + ex.Message);
            }
            finally
            {
                conexion.CerrarConexion();
                if (cmd != null) cmd.Dispose();
            }

            return resultado;
        }

        public bool Eliminar(int codEmpleado)
        {
            bool resultado = false;
            SqlCommand cmd = null;

            try
            {
                conexion.AbrirConexion();
                string consulta = "UPDATE Empleados SET Estado = 0 WHERE Cod_Empleado = @Cod_Empleado";

                cmd = new SqlCommand(consulta, conexion.ObtenerConexion());
                cmd.Parameters.AddWithValue("@Cod_Empleado", codEmpleado);

                resultado = cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar empleado: " + ex.Message);
            }
            finally
            {
                conexion.CerrarConexion();
                if (cmd != null) cmd.Dispose();
            }

            return resultado;
        }

        public EEmpleado BuscarPorId(int codEmpleado)
        {
            EEmpleado empleado = null;
            SqlDataReader dr = null;
            SqlCommand cmd = null;

            try
            {
                conexion.AbrirConexion();
                string consulta = "SELECT Cod_Empleado, Nombres, Telefono, Correo, Cargo, Salario_Base, " +
                                 "Fecha_Ingreso, Estado, Usuario_Auditoria, Fecha_Auditoria " +
                                 "FROM Empleados WHERE Cod_Empleado = @Cod_Empleado";

                cmd = new SqlCommand(consulta, conexion.ObtenerConexion());
                cmd.Parameters.AddWithValue("@Cod_Empleado", codEmpleado);

                dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    empleado = new EEmpleado();
                    empleado.Cod_Empleado = Convert.ToInt32(dr["Cod_Empleado"]);
                    empleado.Nombres = dr["Nombres"].ToString();
                    empleado.Telefono = dr["Telefono"].ToString();
                    empleado.Correo = dr["Correo"].ToString();
                    empleado.Cargo = dr["Cargo"].ToString();
                    empleado.Salario_Base = Convert.ToDecimal(dr["Salario_Base"]);
                    empleado.Fecha_Ingreso = Convert.ToDateTime(dr["Fecha_Ingreso"]);
                    empleado.Estado = Convert.ToBoolean(dr["Estado"]);
                    empleado.Usuario_Auditoria = dr["Usuario_Auditoria"].ToString();
                    empleado.Fecha_Auditoria = Convert.ToDateTime(dr["Fecha_Auditoria"]);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al buscar empleado: " + ex.Message);
            }
            finally
            {
                if (dr != null && !dr.IsClosed) dr.Close();
                conexion.CerrarConexion();
                if (cmd != null) cmd.Dispose();
            }

            return empleado;
        }
    }
}

