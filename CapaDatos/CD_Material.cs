using System;
using System.Data;
using System.Data.SqlClient;
using CapaEntidades;

namespace CapaDatos
{
    /// <summary>
    /// Clase de acceso a datos para la tabla Materiales
    /// </summary>
    public class CD_Material
    {
        private Conexion conexion = Conexion.ObtenerInstancia();

        public DataTable Listar()
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = null;

            try
            {
                conexion.AbrirConexion();
                string consulta = "SELECT m.Cod_Material, m.Cod_Distribuidor, d.Nombre_Distribuidor, " +
                                 "m.Codigo_Barra, m.Nombre, m.Precio, m.Stock, m.Categoria, m.Estado " +
                                 "FROM Materiales m " +
                                 "INNER JOIN Distribuidores d ON m.Cod_Distribuidor = d.Cod_Distribuidor " +
                                 "WHERE m.Estado = 1 ORDER BY m.Nombre";

                da = new SqlDataAdapter(consulta, conexion.ObtenerConexion());
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al listar materiales: " + ex.Message);
            }
            finally
            {
                conexion.CerrarConexion();
                if (da != null) da.Dispose();
            }

            return dt;
        }

        public bool Insertar(EMaterial material)
        {
            bool resultado = false;
            SqlCommand cmd = null;

            try
            {
                conexion.AbrirConexion();
                string consulta = "INSERT INTO Materiales (Cod_Distribuidor, Codigo_Barra, Nombre, Precio, " +
                                 "Stock, Categoria, Estado, Usuario_Auditoria) " +
                                 "VALUES (@Cod_Distribuidor, @Codigo_Barra, @Nombre, @Precio, " +
                                 "@Stock, @Categoria, @Estado, @Usuario_Auditoria)";

                cmd = new SqlCommand(consulta, conexion.ObtenerConexion());
                cmd.Parameters.AddWithValue("@Cod_Distribuidor", material.Cod_Distribuidor);
                cmd.Parameters.AddWithValue("@Codigo_Barra", (object)material.Codigo_Barra ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Nombre", material.Nombre);
                cmd.Parameters.AddWithValue("@Precio", material.Precio);
                cmd.Parameters.AddWithValue("@Stock", material.Stock);
                cmd.Parameters.AddWithValue("@Categoria", (object)material.Categoria ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Estado", material.Estado);
                cmd.Parameters.AddWithValue("@Usuario_Auditoria", material.Usuario_Auditoria);

                resultado = cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al insertar material: " + ex.Message);
            }
            finally
            {
                conexion.CerrarConexion();
                if (cmd != null) cmd.Dispose();
            }

            return resultado;
        }

        public bool Actualizar(EMaterial material)
        {
            bool resultado = false;
            SqlCommand cmd = null;

            try
            {
                conexion.AbrirConexion();
                string consulta = "UPDATE Materiales SET Cod_Distribuidor = @Cod_Distribuidor, " +
                                 "Codigo_Barra = @Codigo_Barra, Nombre = @Nombre, Precio = @Precio, " +
                                 "Stock = @Stock, Categoria = @Categoria, Estado = @Estado, " +
                                 "Usuario_Auditoria = @Usuario_Auditoria WHERE Cod_Material = @Cod_Material";

                cmd = new SqlCommand(consulta, conexion.ObtenerConexion());
                cmd.Parameters.AddWithValue("@Cod_Material", material.Cod_Material);
                cmd.Parameters.AddWithValue("@Cod_Distribuidor", material.Cod_Distribuidor);
                cmd.Parameters.AddWithValue("@Codigo_Barra", (object)material.Codigo_Barra ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Nombre", material.Nombre);
                cmd.Parameters.AddWithValue("@Precio", material.Precio);
                cmd.Parameters.AddWithValue("@Stock", material.Stock);
                cmd.Parameters.AddWithValue("@Categoria", (object)material.Categoria ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Estado", material.Estado);
                cmd.Parameters.AddWithValue("@Usuario_Auditoria", material.Usuario_Auditoria);

                resultado = cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al actualizar material: " + ex.Message);
            }
            finally
            {
                conexion.CerrarConexion();
                if (cmd != null) cmd.Dispose();
            }

            return resultado;
        }

        public bool Eliminar(int codMaterial)
        {
            bool resultado = false;
            SqlCommand cmd = null;

            try
            {
                conexion.AbrirConexion();
                string consulta = "UPDATE Materiales SET Estado = 0 WHERE Cod_Material = @Cod_Material";

                cmd = new SqlCommand(consulta, conexion.ObtenerConexion());
                cmd.Parameters.AddWithValue("@Cod_Material", codMaterial);

                resultado = cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar material: " + ex.Message);
            }
            finally
            {
                conexion.CerrarConexion();
                if (cmd != null) cmd.Dispose();
            }

            return resultado;
        }

        public EMaterial BuscarPorId(int codMaterial)
        {
            EMaterial material = null;
            SqlDataReader dr = null;
            SqlCommand cmd = null;

            try
            {
                conexion.AbrirConexion();
                string consulta = "SELECT Cod_Material, Cod_Distribuidor, Codigo_Barra, Nombre, Precio, " +
                                 "Stock, Categoria, Estado, Usuario_Auditoria, Fecha_Auditoria " +
                                 "FROM Materiales WHERE Cod_Material = @Cod_Material";

                cmd = new SqlCommand(consulta, conexion.ObtenerConexion());
                cmd.Parameters.AddWithValue("@Cod_Material", codMaterial);

                dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    material = new EMaterial();
                    material.Cod_Material = Convert.ToInt32(dr["Cod_Material"]);
                    material.Cod_Distribuidor = Convert.ToInt32(dr["Cod_Distribuidor"]);
                    material.Codigo_Barra = dr["Codigo_Barra"].ToString();
                    material.Nombre = dr["Nombre"].ToString();
                    material.Precio = Convert.ToDecimal(dr["Precio"]);
                    material.Stock = Convert.ToInt32(dr["Stock"]);
                    material.Categoria = dr["Categoria"].ToString();
                    material.Estado = Convert.ToBoolean(dr["Estado"]);
                    material.Usuario_Auditoria = dr["Usuario_Auditoria"].ToString();
                    material.Fecha_Auditoria = Convert.ToDateTime(dr["Fecha_Auditoria"]);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al buscar material: " + ex.Message);
            }
            finally
            {
                if (dr != null && !dr.IsClosed) dr.Close();
                conexion.CerrarConexion();
                if (cmd != null) cmd.Dispose();
            }

            return material;
        }
    }
}

