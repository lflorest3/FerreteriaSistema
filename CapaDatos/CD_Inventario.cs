using System;
using System.Data;
using System.Data.SqlClient;
using CapaEntidades;

namespace CapaDatos
{
    /// <summary>
    /// Clase de acceso a datos para la tabla Inventarios
    /// </summary>
    public class CD_Inventario
    {
        private Conexion conexion = Conexion.ObtenerInstancia();

        public DataTable Listar()
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = null;

            try
            {
                conexion.AbrirConexion();
                string consulta = "SELECT i.Cod_Inventario, i.Cod_Sucursal, s.Nombre_Sucursal, " +
                                 "i.Cod_Material, m.Nombre AS Nombre_Material, i.Cantidad, " +
                                 "i.Fecha_Ultima_Actualizacion, i.Stock_Minimo, i.Estado " +
                                 "FROM Inventarios i " +
                                 "INNER JOIN Sucursales s ON i.Cod_Sucursal = s.Cod_Sucursal " +
                                 "INNER JOIN Materiales m ON i.Cod_Material = m.Cod_Material " +
                                 "WHERE i.Estado = 1 ORDER BY s.Nombre_Sucursal, m.Nombre";

                da = new SqlDataAdapter(consulta, conexion.ObtenerConexion());
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al listar inventarios: " + ex.Message);
            }
            finally
            {
                conexion.CerrarConexion();
                if (da != null) da.Dispose();
            }

            return dt;
        }

        public bool Insertar(EInventario inventario)
        {
            bool resultado = false;
            SqlCommand cmd = null;

            try
            {
                conexion.AbrirConexion();
                string consulta = "INSERT INTO Inventarios (Cod_Sucursal, Cod_Material, Cantidad, " +
                                 "Fecha_Ultima_Actualizacion, Stock_Minimo, Estado, Usuario_Auditoria) " +
                                 "VALUES (@Cod_Sucursal, @Cod_Material, @Cantidad, " +
                                 "@Fecha_Ultima_Actualizacion, @Stock_Minimo, @Estado, @Usuario_Auditoria)";

                cmd = new SqlCommand(consulta, conexion.ObtenerConexion());
                cmd.Parameters.AddWithValue("@Cod_Sucursal", inventario.Cod_Sucursal);
                cmd.Parameters.AddWithValue("@Cod_Material", inventario.Cod_Material);
                cmd.Parameters.AddWithValue("@Cantidad", inventario.Cantidad);
                cmd.Parameters.AddWithValue("@Fecha_Ultima_Actualizacion", inventario.Fecha_Ultima_Actualizacion);
                cmd.Parameters.AddWithValue("@Stock_Minimo", inventario.Stock_Minimo);
                cmd.Parameters.AddWithValue("@Estado", inventario.Estado);
                cmd.Parameters.AddWithValue("@Usuario_Auditoria", inventario.Usuario_Auditoria);

                resultado = cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al insertar inventario: " + ex.Message);
            }
            finally
            {
                conexion.CerrarConexion();
                if (cmd != null) cmd.Dispose();
            }

            return resultado;
        }

        public bool Actualizar(EInventario inventario)
        {
            bool resultado = false;
            SqlCommand cmd = null;

            try
            {
                conexion.AbrirConexion();
                string consulta = "UPDATE Inventarios SET Cod_Sucursal = @Cod_Sucursal, " +
                                 "Cod_Material = @Cod_Material, Cantidad = @Cantidad, " +
                                 "Fecha_Ultima_Actualizacion = @Fecha_Ultima_Actualizacion, " +
                                 "Stock_Minimo = @Stock_Minimo, Estado = @Estado, " +
                                 "Usuario_Auditoria = @Usuario_Auditoria WHERE Cod_Inventario = @Cod_Inventario";

                cmd = new SqlCommand(consulta, conexion.ObtenerConexion());
                cmd.Parameters.AddWithValue("@Cod_Inventario", inventario.Cod_Inventario);
                cmd.Parameters.AddWithValue("@Cod_Sucursal", inventario.Cod_Sucursal);
                cmd.Parameters.AddWithValue("@Cod_Material", inventario.Cod_Material);
                cmd.Parameters.AddWithValue("@Cantidad", inventario.Cantidad);
                cmd.Parameters.AddWithValue("@Fecha_Ultima_Actualizacion", inventario.Fecha_Ultima_Actualizacion);
                cmd.Parameters.AddWithValue("@Stock_Minimo", inventario.Stock_Minimo);
                cmd.Parameters.AddWithValue("@Estado", inventario.Estado);
                cmd.Parameters.AddWithValue("@Usuario_Auditoria", inventario.Usuario_Auditoria);

                resultado = cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al actualizar inventario: " + ex.Message);
            }
            finally
            {
                conexion.CerrarConexion();
                if (cmd != null) cmd.Dispose();
            }

            return resultado;
        }

        public bool Eliminar(int codInventario)
        {
            bool resultado = false;
            SqlCommand cmd = null;

            try
            {
                conexion.AbrirConexion();
                string consulta = "UPDATE Inventarios SET Estado = 0 WHERE Cod_Inventario = @Cod_Inventario";

                cmd = new SqlCommand(consulta, conexion.ObtenerConexion());
                cmd.Parameters.AddWithValue("@Cod_Inventario", codInventario);

                resultado = cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar inventario: " + ex.Message);
            }
            finally
            {
                conexion.CerrarConexion();
                if (cmd != null) cmd.Dispose();
            }

            return resultado;
        }

        public EInventario BuscarPorId(int codInventario)
        {
            EInventario inventario = null;
            SqlDataReader dr = null;
            SqlCommand cmd = null;

            try
            {
                conexion.AbrirConexion();
                string consulta = "SELECT Cod_Inventario, Cod_Sucursal, Cod_Material, Cantidad, " +
                                 "Fecha_Ultima_Actualizacion, Stock_Minimo, Estado, " +
                                 "Usuario_Auditoria, Fecha_Auditoria " +
                                 "FROM Inventarios WHERE Cod_Inventario = @Cod_Inventario";

                cmd = new SqlCommand(consulta, conexion.ObtenerConexion());
                cmd.Parameters.AddWithValue("@Cod_Inventario", codInventario);

                dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    inventario = new EInventario();
                    inventario.Cod_Inventario = Convert.ToInt32(dr["Cod_Inventario"]);
                    inventario.Cod_Sucursal = Convert.ToInt32(dr["Cod_Sucursal"]);
                    inventario.Cod_Material = Convert.ToInt32(dr["Cod_Material"]);
                    inventario.Cantidad = Convert.ToInt32(dr["Cantidad"]);
                    inventario.Fecha_Ultima_Actualizacion = Convert.ToDateTime(dr["Fecha_Ultima_Actualizacion"]);
                    inventario.Stock_Minimo = Convert.ToInt32(dr["Stock_Minimo"]);
                    inventario.Estado = Convert.ToBoolean(dr["Estado"]);
                    inventario.Usuario_Auditoria = dr["Usuario_Auditoria"].ToString();
                    inventario.Fecha_Auditoria = Convert.ToDateTime(dr["Fecha_Auditoria"]);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al buscar inventario: " + ex.Message);
            }
            finally
            {
                if (dr != null && !dr.IsClosed) dr.Close();
                conexion.CerrarConexion();
                if (cmd != null) cmd.Dispose();
            }

            return inventario;
        }
    }
}

