using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace CapaDatos
{
    /// <summary>
    /// Clase para manejar la conexión a SQL Server Azure
    /// Implementa patrón Singleton
    /// </summary>
    public class Conexion
    {
        // Instancia única de la clase
        private static Conexion instancia = null;
        private SqlConnection conexion;

        // Constructor privado para evitar instanciación directa
        private Conexion()
        {
            // Obtener cadena de conexión desde App.config
            string cadenaConexion = ConfigurationManager.ConnectionStrings["ConexionAzure"].ConnectionString;
            conexion = new SqlConnection(cadenaConexion);
        }

        /// <summary>
        /// Obtiene la instancia única de la clase Conexion (Singleton)
        /// </summary>
        public static Conexion ObtenerInstancia()
        {
            if (instancia == null)
            {
                instancia = new Conexion();
            }
            return instancia;
        }

        /// <summary>
        /// Obtiene la conexión SQL
        /// </summary>
        public SqlConnection ObtenerConexion()
        {
            return conexion;
        }

        /// <summary>
        /// Abre la conexión si está cerrada
        /// </summary>
        public void AbrirConexion()
        {
            try
            {
                if (conexion.State == ConnectionState.Closed)
                {
                    conexion.Open();
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error al abrir la conexión: " + ex.Message);
            }
        }

        /// <summary>
        /// Cierra la conexión si está abierta
        /// </summary>
        public void CerrarConexion()
        {
            try
            {
                if (conexion.State == ConnectionState.Open)
                {
                    conexion.Close();
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error al cerrar la conexión: " + ex.Message);
            }
        }

        /// <summary>
        /// Verifica el estado de la conexión
        /// </summary>
        public bool EstadoConexion()
        {
            return conexion.State == ConnectionState.Open;
        }

        /// <summary>
        /// Libera recursos
        /// </summary>
        public void Dispose()
        {
            if (conexion != null)
            {
                if (conexion.State == ConnectionState.Open)
                {
                    conexion.Close();
                }
                conexion.Dispose();
            }
        }
    }
}

