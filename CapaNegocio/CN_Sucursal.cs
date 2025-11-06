using System;
using CapaDatos;
using CapaEntidades;

namespace CapaNegocio
{
    /// <summary>
    /// Clase de lógica de negocio para Sucursales
    /// </summary>
    public class CN_Sucursal
    {
        private CD_Sucursal cdSucursal = new CD_Sucursal();

        /// <summary>
        /// Lista todas las sucursales
        /// </summary>
        public System.Data.DataTable Listar()
        {
            try
            {
                return cdSucursal.Listar();
            }
            catch (Exception ex)
            {
                throw new Exception("Error en la capa de negocio al listar sucursales: " + ex.Message);
            }
        }

        /// <summary>
        /// Inserta una nueva sucursal con validaciones
        /// </summary>
        public bool Insertar(ESucursal sucursal)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(sucursal.Nombre_Sucursal))
                {
                    throw new ArgumentException("Debe ingresar el nombre de la sucursal.");
                }

                return cdSucursal.Insertar(sucursal);
            }
            catch (Exception ex)
            {
                throw new Exception("Error en la capa de negocio al insertar sucursal: " + ex.Message);
            }
        }

        /// <summary>
        /// Actualiza una sucursal con validaciones
        /// </summary>
        public bool Actualizar(ESucursal sucursal)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(sucursal.Nombre_Sucursal))
                {
                    throw new ArgumentException("Debe ingresar el nombre de la sucursal.");
                }

                return cdSucursal.Actualizar(sucursal);
            }
            catch (Exception ex)
            {
                throw new Exception("Error en la capa de negocio al actualizar sucursal: " + ex.Message);
            }
        }

        /// <summary>
        /// Elimina una sucursal
        /// </summary>
        public bool Eliminar(int codSucursal)
        {
            try
            {
                return cdSucursal.Eliminar(codSucursal);
            }
            catch (Exception ex)
            {
                throw new Exception("Error en la capa de negocio al eliminar sucursal: " + ex.Message);
            }
        }

        /// <summary>
        /// Busca una sucursal por su código
        /// </summary>
        public ESucursal BuscarPorId(int codSucursal)
        {
            try
            {
                return cdSucursal.BuscarPorId(codSucursal);
            }
            catch (Exception ex)
            {
                throw new Exception("Error en la capa de negocio al buscar sucursal: " + ex.Message);
            }
        }
    }
}

