using System;
using System.Data;
using System.Data.SqlClient;
using CapaDatos;

namespace CapaPresentacion.Reportes
{
    /// <summary>
    /// Clase para generar reportes SSRS
    /// Ejecuta stored procedures y retorna DataTables para los reportes
    /// </summary>
    public class GeneradorReportes
    {
        private Conexion conexion = Conexion.ObtenerInstancia();

        /// <summary>
        /// Genera reporte de Control de Ventas
        /// </summary>
        public DataTable GenerarReporteControlVentas(DateTime fechaInicio, DateTime fechaFin, int? codSucursal)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = null;

            try
            {
                conexion.AbrirConexion();
                cmd = new SqlCommand("SP_Reporte_ControlVentas", conexion.ObtenerConexion());
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@FechaInicio", fechaInicio);
                cmd.Parameters.AddWithValue("@FechaFin", fechaFin);
                if (codSucursal.HasValue)
                    cmd.Parameters.AddWithValue("@CodSucursal", codSucursal.Value);
                else
                    cmd.Parameters.AddWithValue("@CodSucursal", DBNull.Value);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al generar reporte de control de ventas: " + ex.Message);
            }
            finally
            {
                conexion.CerrarConexion();
                if (cmd != null) cmd.Dispose();
            }

            return dt;
        }

        /// <summary>
        /// Genera reporte de Control de Envíos
        /// </summary>
        public DataTable GenerarReporteControlEnvios(DateTime fechaInicio, DateTime fechaFin, string estado)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = null;

            try
            {
                conexion.AbrirConexion();
                cmd = new SqlCommand("SP_Reporte_ControlEnvios", conexion.ObtenerConexion());
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@FechaInicio", fechaInicio);
                cmd.Parameters.AddWithValue("@FechaFin", fechaFin);
                if (!string.IsNullOrWhiteSpace(estado))
                    cmd.Parameters.AddWithValue("@Estado", estado);
                else
                    cmd.Parameters.AddWithValue("@Estado", DBNull.Value);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al generar reporte de control de envíos: " + ex.Message);
            }
            finally
            {
                conexion.CerrarConexion();
                if (cmd != null) cmd.Dispose();
            }

            return dt;
        }

        /// <summary>
        /// Genera reporte de Control de Inventario
        /// </summary>
        public DataTable GenerarReporteControlInventario(int? codSucursal, string categoria, int? stockMinimo)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = null;

            try
            {
                conexion.AbrirConexion();
                cmd = new SqlCommand("SP_Reporte_ControlInventario", conexion.ObtenerConexion());
                cmd.CommandType = CommandType.StoredProcedure;
                if (codSucursal.HasValue)
                    cmd.Parameters.AddWithValue("@CodSucursal", codSucursal.Value);
                else
                    cmd.Parameters.AddWithValue("@CodSucursal", DBNull.Value);

                if (!string.IsNullOrWhiteSpace(categoria))
                    cmd.Parameters.AddWithValue("@Categoria", categoria);
                else
                    cmd.Parameters.AddWithValue("@Categoria", DBNull.Value);

                if (stockMinimo.HasValue)
                    cmd.Parameters.AddWithValue("@StockMinimo", stockMinimo.Value);
                else
                    cmd.Parameters.AddWithValue("@StockMinimo", DBNull.Value);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al generar reporte de control de inventario: " + ex.Message);
            }
            finally
            {
                conexion.CerrarConexion();
                if (cmd != null) cmd.Dispose();
            }

            return dt;
        }

        /// <summary>
        /// Genera Dashboard de Ventas (retorna múltiples DataTables)
        /// </summary>
        public DataSet GenerarDashboardVentas(int periodo, int? codSucursal, string tipoCliente)
        {
            DataSet ds = new DataSet();
            SqlCommand cmd = null;

            try
            {
                conexion.AbrirConexion();
                cmd = new SqlCommand("SP_Reporte_DashboardVentas", conexion.ObtenerConexion());
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Periodo", periodo);
                if (codSucursal.HasValue)
                    cmd.Parameters.AddWithValue("@CodSucursal", codSucursal.Value);
                else
                    cmd.Parameters.AddWithValue("@CodSucursal", DBNull.Value);

                if (!string.IsNullOrWhiteSpace(tipoCliente))
                    cmd.Parameters.AddWithValue("@TipoCliente", tipoCliente);
                else
                    cmd.Parameters.AddWithValue("@TipoCliente", DBNull.Value);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);
                
                // Nombrar las tablas del DataSet
                if (ds.Tables.Count > 0) ds.Tables[0].TableName = "Resumen";
                if (ds.Tables.Count > 1) ds.Tables[1].TableName = "VentasPorDia";
                if (ds.Tables.Count > 2) ds.Tables[2].TableName = "VentasPorSucursal";
                if (ds.Tables.Count > 3) ds.Tables[3].TableName = "TopClientes";
            }
            catch (Exception ex)
            {
                throw new Exception("Error al generar dashboard de ventas: " + ex.Message);
            }
            finally
            {
                conexion.CerrarConexion();
                if (cmd != null) cmd.Dispose();
            }

            return ds;
        }

        /// <summary>
        /// Genera Dashboard de Envíos
        /// </summary>
        public DataSet GenerarDashboardEnvios(int periodo, string estado, string vehiculo)
        {
            DataSet ds = new DataSet();
            SqlCommand cmd = null;

            try
            {
                conexion.AbrirConexion();
                cmd = new SqlCommand("SP_Reporte_DashboardEnvios", conexion.ObtenerConexion());
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Periodo", periodo);
                if (!string.IsNullOrWhiteSpace(estado))
                    cmd.Parameters.AddWithValue("@Estado", estado);
                else
                    cmd.Parameters.AddWithValue("@Estado", DBNull.Value);

                if (!string.IsNullOrWhiteSpace(vehiculo))
                    cmd.Parameters.AddWithValue("@Vehiculo", vehiculo);
                else
                    cmd.Parameters.AddWithValue("@Vehiculo", DBNull.Value);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);
                
                if (ds.Tables.Count > 0) ds.Tables[0].TableName = "Resumen";
                if (ds.Tables.Count > 1) ds.Tables[1].TableName = "EnviosPorEstado";
                if (ds.Tables.Count > 2) ds.Tables[2].TableName = "EnviosPorVehiculo";
            }
            catch (Exception ex)
            {
                throw new Exception("Error al generar dashboard de envíos: " + ex.Message);
            }
            finally
            {
                conexion.CerrarConexion();
                if (cmd != null) cmd.Dispose();
            }

            return ds;
        }

        /// <summary>
        /// Genera Dashboard de Inventario
        /// </summary>
        public DataSet GenerarDashboardInventario(int? codSucursal, string categoria, int umbral)
        {
            DataSet ds = new DataSet();
            SqlCommand cmd = null;

            try
            {
                conexion.AbrirConexion();
                cmd = new SqlCommand("SP_Reporte_DashboardInventario", conexion.ObtenerConexion());
                cmd.CommandType = CommandType.StoredProcedure;
                if (codSucursal.HasValue)
                    cmd.Parameters.AddWithValue("@CodSucursal", codSucursal.Value);
                else
                    cmd.Parameters.AddWithValue("@CodSucursal", DBNull.Value);

                if (!string.IsNullOrWhiteSpace(categoria))
                    cmd.Parameters.AddWithValue("@Categoria", categoria);
                else
                    cmd.Parameters.AddWithValue("@Categoria", DBNull.Value);

                cmd.Parameters.AddWithValue("@Umbral", umbral);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);
                
                if (ds.Tables.Count > 0) ds.Tables[0].TableName = "Resumen";
                if (ds.Tables.Count > 1) ds.Tables[1].TableName = "MaterialesStockBajo";
                if (ds.Tables.Count > 2) ds.Tables[2].TableName = "InventarioPorCategoria";
            }
            catch (Exception ex)
            {
                throw new Exception("Error al generar dashboard de inventario: " + ex.Message);
            }
            finally
            {
                conexion.CerrarConexion();
                if (cmd != null) cmd.Dispose();
            }

            return ds;
        }
    }
}

