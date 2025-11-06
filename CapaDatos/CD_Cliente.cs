using System;
using System.Data;
using System.Data.SqlClient;
using CapaEntidades;

namespace CapaDatos
{
    /// <summary>
    /// Clase de acceso a datos para la tabla Clientes
    /// </summary>
    public class CD_Cliente
    {
        private Conexion conexion = Conexion.ObtenerInstancia();

        /// <summary>
        /// Lista todos los clientes activos
        /// </summary>
        public DataTable Listar()
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = null;

            try
            {
                conexion.AbrirConexion();
                string consulta = "SELECT Cod_Cliente, Nombres, Nit, Telefono, Direccion, " +
                                 "Departamento, Tipo_Cliente, Estado, Usuario_Auditoria, Fecha_Auditoria " +
                                 "FROM Clientes WHERE Estado = 1 ORDER BY Nombres";

                da = new SqlDataAdapter(consulta, conexion.ObtenerConexion());
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al listar clientes: " + ex.Message);
            }
            finally
            {
                conexion.CerrarConexion();
                if (da != null) da.Dispose();
            }

            return dt;
        }

        /// <summary>
        /// Inserta un nuevo cliente
        /// </summary>
        public bool Insertar(ECliente cliente)
        {
            bool resultado = false;
            SqlCommand cmd = null;

            try
            {
                conexion.AbrirConexion();
                string consulta = "INSERT INTO Clientes (Nombres, Nit, Telefono, Direccion, " +
                                 "Departamento, Tipo_Cliente, Estado, Usuario_Auditoria) " +
                                 "VALUES (@Nombres, @Nit, @Telefono, @Direccion, " +
                                 "@Departamento, @Tipo_Cliente, @Estado, @Usuario_Auditoria)";

                cmd = new SqlCommand(consulta, conexion.ObtenerConexion());
                cmd.Parameters.AddWithValue("@Nombres", cliente.Nombres);
                cmd.Parameters.AddWithValue("@Nit", (object)cliente.Nit ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Telefono", (object)cliente.Telefono ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Direccion", (object)cliente.Direccion ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Departamento", (object)cliente.Departamento ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Tipo_Cliente", (object)cliente.Tipo_Cliente ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Estado", cliente.Estado);
                cmd.Parameters.AddWithValue("@Usuario_Auditoria", cliente.Usuario_Auditoria);

                resultado = cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al insertar cliente: " + ex.Message);
            }
            finally
            {
                conexion.CerrarConexion();
                if (cmd != null) cmd.Dispose();
            }

            return resultado;
        }

        /// <summary>
        /// Actualiza un cliente existente
        /// </summary>
        public bool Actualizar(ECliente cliente)
        {
            bool resultado = false;
            SqlCommand cmd = null;

            try
            {
                conexion.AbrirConexion();
                string consulta = "UPDATE Clientes SET Nombres = @Nombres, Nit = @Nit, " +
                                 "Telefono = @Telefono, Direccion = @Direccion, " +
                                 "Departamento = @Departamento, Tipo_Cliente = @Tipo_Cliente, " +
                                 "Estado = @Estado, Usuario_Auditoria = @Usuario_Auditoria " +
                                 "WHERE Cod_Cliente = @Cod_Cliente";

                cmd = new SqlCommand(consulta, conexion.ObtenerConexion());
                cmd.Parameters.AddWithValue("@Cod_Cliente", cliente.Cod_Cliente);
                cmd.Parameters.AddWithValue("@Nombres", cliente.Nombres);
                cmd.Parameters.AddWithValue("@Nit", (object)cliente.Nit ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Telefono", (object)cliente.Telefono ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Direccion", (object)cliente.Direccion ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Departamento", (object)cliente.Departamento ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Tipo_Cliente", (object)cliente.Tipo_Cliente ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Estado", cliente.Estado);
                cmd.Parameters.AddWithValue("@Usuario_Auditoria", cliente.Usuario_Auditoria);

                resultado = cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al actualizar cliente: " + ex.Message);
            }
            finally
            {
                conexion.CerrarConexion();
                if (cmd != null) cmd.Dispose();
            }

            return resultado;
        }

        /// <summary>
        /// Elimina lógicamente un cliente (cambia estado a false)
        /// </summary>
        public bool Eliminar(int codCliente)
        {
            bool resultado = false;
            SqlCommand cmd = null;

            try
            {
                conexion.AbrirConexion();
                string consulta = "UPDATE Clientes SET Estado = 0 WHERE Cod_Cliente = @Cod_Cliente";

                cmd = new SqlCommand(consulta, conexion.ObtenerConexion());
                cmd.Parameters.AddWithValue("@Cod_Cliente", codCliente);

                resultado = cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar cliente: " + ex.Message);
            }
            finally
            {
                conexion.CerrarConexion();
                if (cmd != null) cmd.Dispose();
            }

            return resultado;
        }

        /// <summary>
        /// Busca un cliente por su código
        /// </summary>
        public ECliente BuscarPorId(int codCliente)
        {
            ECliente cliente = null;
            SqlDataReader dr = null;
            SqlCommand cmd = null;

            try
            {
                conexion.AbrirConexion();
                string consulta = "SELECT Cod_Cliente, Nombres, Nit, Telefono, Direccion, " +
                                 "Departamento, Tipo_Cliente, Estado, Usuario_Auditoria, Fecha_Auditoria " +
                                 "FROM Clientes WHERE Cod_Cliente = @Cod_Cliente";

                cmd = new SqlCommand(consulta, conexion.ObtenerConexion());
                cmd.Parameters.AddWithValue("@Cod_Cliente", codCliente);

                dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    cliente = new ECliente();
                    cliente.Cod_Cliente = Convert.ToInt32(dr["Cod_Cliente"]);
                    cliente.Nombres = dr["Nombres"].ToString();
                    cliente.Nit = dr["Nit"].ToString();
                    cliente.Telefono = dr["Telefono"].ToString();
                    cliente.Direccion = dr["Direccion"].ToString();
                    cliente.Departamento = dr["Departamento"].ToString();
                    cliente.Tipo_Cliente = dr["Tipo_Cliente"].ToString();
                    cliente.Estado = Convert.ToBoolean(dr["Estado"]);
                    cliente.Usuario_Auditoria = dr["Usuario_Auditoria"].ToString();
                    cliente.Fecha_Auditoria = Convert.ToDateTime(dr["Fecha_Auditoria"]);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al buscar cliente: " + ex.Message);
            }
            finally
            {
                if (dr != null && !dr.IsClosed) dr.Close();
                conexion.CerrarConexion();
                if (cmd != null) cmd.Dispose();
            }

            return cliente;
        }
    }
}

