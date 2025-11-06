using System;
using CapaDatos;
using CapaEntidades;

namespace CapaNegocio
{
    /// <summary>
    /// Clase de lógica de negocio para Envíos
    /// </summary>
    public class CN_Envio
    {
        private CD_Envio cdEnvio = new CD_Envio();

        /// <summary>
        /// Valida los datos antes de insertar
        /// </summary>
        public bool ValidarDatos(EEnvio envio)
        {
            if (envio.Cod_Venta <= 0)
            {
                throw new ArgumentException("Debe seleccionar una venta válida.");
            }

            if (string.IsNullOrWhiteSpace(envio.Direccion_Envio))
            {
                throw new ArgumentException("Debe ingresar la dirección de envío.");
            }

            if (envio.Costo_Envio < 0)
            {
                throw new ArgumentException("El costo de envío no puede ser negativo.");
            }

            return true;
        }

        /// <summary>
        /// Lista todos los envíos
        /// </summary>
        public System.Data.DataTable Listar()
        {
            try
            {
                return cdEnvio.Listar();
            }
            catch (Exception ex)
            {
                throw new Exception("Error en la capa de negocio al listar envíos: " + ex.Message);
            }
        }

        /// <summary>
        /// Inserta un nuevo envío con validaciones
        /// </summary>
        public bool Insertar(EEnvio envio)
        {
            try
            {
                ValidarDatos(envio);
                return cdEnvio.Insertar(envio);
            }
            catch (Exception ex)
            {
                throw new Exception("Error en la capa de negocio al insertar envío: " + ex.Message);
            }
        }

        /// <summary>
        /// Actualiza un envío con validaciones
        /// </summary>
        public bool Actualizar(EEnvio envio)
        {
            try
            {
                ValidarDatos(envio);
                return cdEnvio.Actualizar(envio);
            }
            catch (Exception ex)
            {
                throw new Exception("Error en la capa de negocio al actualizar envío: " + ex.Message);
            }
        }

        /// <summary>
        /// Elimina un envío
        /// </summary>
        public bool Eliminar(int codEnvio)
        {
            try
            {
                return cdEnvio.Eliminar(codEnvio);
            }
            catch (Exception ex)
            {
                throw new Exception("Error en la capa de negocio al eliminar envío: " + ex.Message);
            }
        }

        /// <summary>
        /// Busca un envío por su código
        /// </summary>
        public EEnvio BuscarPorId(int codEnvio)
        {
            try
            {
                return cdEnvio.BuscarPorId(codEnvio);
            }
            catch (Exception ex)
            {
                throw new Exception("Error en la capa de negocio al buscar envío: " + ex.Message);
            }
        }
    }
}

