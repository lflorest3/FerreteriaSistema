using System;
using CapaDatos;
using CapaEntidades;

namespace CapaNegocio
{
    /// <summary>
    /// Clase de lógica de negocio para Pagos_Distribuidores
    /// </summary>
    public class CN_PagoDistribuidor
    {
        private CD_PagoDistribuidor cdPagoDistribuidor = new CD_PagoDistribuidor();

        /// <summary>
        /// Valida los datos antes de insertar
        /// </summary>
        public bool ValidarDatos(EPagoDistribuidor pago)
        {
            if (pago.Cod_Distribuidor <= 0)
            {
                throw new ArgumentException("Debe seleccionar un distribuidor válido.");
            }

            if (pago.Monto <= 0)
            {
                throw new ArgumentException("El monto debe ser mayor a cero.");
            }

            if (string.IsNullOrWhiteSpace(pago.Metodo_Pago))
            {
                throw new ArgumentException("Debe especificar el método de pago.");
            }

            return true;
        }

        /// <summary>
        /// Lista todos los pagos de distribuidores
        /// </summary>
        public System.Data.DataTable Listar()
        {
            try
            {
                return cdPagoDistribuidor.Listar();
            }
            catch (Exception ex)
            {
                throw new Exception("Error en la capa de negocio al listar pagos de distribuidores: " + ex.Message);
            }
        }

        /// <summary>
        /// Inserta un pago de distribuidor con validaciones
        /// </summary>
        public bool Insertar(EPagoDistribuidor pago)
        {
            try
            {
                ValidarDatos(pago);
                return cdPagoDistribuidor.Insertar(pago);
            }
            catch (Exception ex)
            {
                throw new Exception("Error en la capa de negocio al insertar pago de distribuidor: " + ex.Message);
            }
        }

        /// <summary>
        /// Actualiza un pago de distribuidor con validaciones
        /// </summary>
        public bool Actualizar(EPagoDistribuidor pago)
        {
            try
            {
                ValidarDatos(pago);
                return cdPagoDistribuidor.Actualizar(pago);
            }
            catch (Exception ex)
            {
                throw new Exception("Error en la capa de negocio al actualizar pago de distribuidor: " + ex.Message);
            }
        }

        /// <summary>
        /// Elimina un pago de distribuidor
        /// </summary>
        public bool Eliminar(int codPagoDistribuidor)
        {
            try
            {
                return cdPagoDistribuidor.Eliminar(codPagoDistribuidor);
            }
            catch (Exception ex)
            {
                throw new Exception("Error en la capa de negocio al eliminar pago de distribuidor: " + ex.Message);
            }
        }

        /// <summary>
        /// Busca un pago de distribuidor por su código
        /// </summary>
        public EPagoDistribuidor BuscarPorId(int codPagoDistribuidor)
        {
            try
            {
                return cdPagoDistribuidor.BuscarPorId(codPagoDistribuidor);
            }
            catch (Exception ex)
            {
                throw new Exception("Error en la capa de negocio al buscar pago de distribuidor: " + ex.Message);
            }
        }
    }
}

