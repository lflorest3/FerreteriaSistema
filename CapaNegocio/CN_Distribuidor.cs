using System;
using CapaDatos;
using CapaEntidades;

namespace CapaNegocio
{
    /// <summary>
    /// Clase de lógica de negocio para Distribuidores
    /// </summary>
    public class CN_Distribuidor
    {
        private CD_Distribuidor cdDistribuidor = new CD_Distribuidor();

        /// <summary>
        /// Lista todos los distribuidores
        /// </summary>
        public System.Data.DataTable Listar()
        {
            try
            {
                return cdDistribuidor.Listar();
            }
            catch (Exception ex)
            {
                throw new Exception("Error en la capa de negocio al listar distribuidores: " + ex.Message);
            }
        }

        /// <summary>
        /// Inserta un nuevo distribuidor con validaciones
        /// </summary>
        public bool Insertar(EDistribuidor distribuidor)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(distribuidor.Nombre_Distribuidor))
                {
                    throw new ArgumentException("Debe ingresar el nombre del distribuidor.");
                }

                return cdDistribuidor.Insertar(distribuidor);
            }
            catch (Exception ex)
            {
                throw new Exception("Error en la capa de negocio al insertar distribuidor: " + ex.Message);
            }
        }

        /// <summary>
        /// Actualiza un distribuidor con validaciones
        /// </summary>
        public bool Actualizar(EDistribuidor distribuidor)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(distribuidor.Nombre_Distribuidor))
                {
                    throw new ArgumentException("Debe ingresar el nombre del distribuidor.");
                }

                return cdDistribuidor.Actualizar(distribuidor);
            }
            catch (Exception ex)
            {
                throw new Exception("Error en la capa de negocio al actualizar distribuidor: " + ex.Message);
            }
        }

        /// <summary>
        /// Elimina un distribuidor
        /// </summary>
        public bool Eliminar(int codDistribuidor)
        {
            try
            {
                return cdDistribuidor.Eliminar(codDistribuidor);
            }
            catch (Exception ex)
            {
                throw new Exception("Error en la capa de negocio al eliminar distribuidor: " + ex.Message);
            }
        }

        /// <summary>
        /// Busca un distribuidor por su código
        /// </summary>
        public EDistribuidor BuscarPorId(int codDistribuidor)
        {
            try
            {
                return cdDistribuidor.BuscarPorId(codDistribuidor);
            }
            catch (Exception ex)
            {
                throw new Exception("Error en la capa de negocio al buscar distribuidor: " + ex.Message);
            }
        }
    }
}

