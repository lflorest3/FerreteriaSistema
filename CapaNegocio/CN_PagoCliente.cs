using System;
using CapaDatos;
using CapaEntidades;

namespace CapaNegocio
{
    /// <summary>
    /// Clase de lógica de negocio para Pagos_Clientes
    /// Recupera automáticamente el monto de la venta
    /// </summary>
    public class CN_PagoCliente
    {
        private CD_PagoCliente cdPagoCliente = new CD_PagoCliente();
        private CD_Venta cdVenta = new CD_Venta();

        /// <summary>
        /// Lista todos los pagos de clientes
        /// </summary>
        public System.Data.DataTable Listar()
        {
            try
            {
                return cdPagoCliente.Listar();
            }
            catch (Exception ex)
            {
                throw new Exception("Error en la capa de negocio al listar pagos de clientes: " + ex.Message);
            }
        }

        /// <summary>
        /// Obtiene el monto total de la venta desde la base de datos
        /// </summary>
        public decimal ObtenerMontoVenta(int codVenta)
        {
            try
            {
                if (codVenta <= 0)
                {
                    throw new ArgumentException("Debe seleccionar una venta válida.");
                }

                EVenta venta = cdVenta.BuscarPorId(codVenta);
                if (venta == null)
                {
                    throw new ArgumentException("La venta no existe.");
                }

                return venta.Total_Venta;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener monto de venta: " + ex.Message);
            }
        }

        /// <summary>
        /// Valida los datos antes de insertar
        /// </summary>
        public bool ValidarDatos(EPagoCliente pago)
        {
            if (pago.Cod_Venta <= 0)
            {
                throw new ArgumentException("Debe seleccionar una venta válida.");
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
        /// Inserta un pago de cliente con validaciones
        /// </summary>
        public bool Insertar(EPagoCliente pago)
        {
            try
            {
                // Obtener monto automáticamente si no se especificó
                if (pago.Monto == 0)
                {
                    pago.Monto = ObtenerMontoVenta(pago.Cod_Venta);
                }

                ValidarDatos(pago);
                return cdPagoCliente.Insertar(pago);
            }
            catch (Exception ex)
            {
                throw new Exception("Error en la capa de negocio al insertar pago de cliente: " + ex.Message);
            }
        }

        /// <summary>
        /// Actualiza un pago de cliente con validaciones
        /// </summary>
        public bool Actualizar(EPagoCliente pago)
        {
            try
            {
                ValidarDatos(pago);
                return cdPagoCliente.Actualizar(pago);
            }
            catch (Exception ex)
            {
                throw new Exception("Error en la capa de negocio al actualizar pago de cliente: " + ex.Message);
            }
        }

        /// <summary>
        /// Elimina un pago de cliente
        /// </summary>
        public bool Eliminar(int codPagoCliente)
        {
            try
            {
                return cdPagoCliente.Eliminar(codPagoCliente);
            }
            catch (Exception ex)
            {
                throw new Exception("Error en la capa de negocio al eliminar pago de cliente: " + ex.Message);
            }
        }
    }
}

