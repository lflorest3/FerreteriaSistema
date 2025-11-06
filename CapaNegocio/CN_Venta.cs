using System;
using CapaDatos;
using CapaEntidades;

namespace CapaNegocio
{
    /// <summary>
    /// Clase de lógica de negocio para Ventas
    /// El Total_Venta se calcula automáticamente desde Detalle_Ventas
    /// </summary>
    public class CN_Venta
    {
        private CD_Venta cdVenta = new CD_Venta();

        /// <summary>
        /// Valida los datos antes de insertar
        /// </summary>
        public bool ValidarDatos(EVenta venta)
        {
            if (venta.Cod_Cliente <= 0)
            {
                throw new ArgumentException("Debe seleccionar un cliente válido.");
            }

            if (venta.Cod_Sucursal <= 0)
            {
                throw new ArgumentException("Debe seleccionar una sucursal válida.");
            }

            if (venta.Fecha_Venta > DateTime.Now)
            {
                throw new ArgumentException("La fecha de venta no puede ser mayor a la fecha actual.");
            }

            return true;
        }

        /// <summary>
        /// Lista todas las ventas
        /// </summary>
        public System.Data.DataTable Listar()
        {
            try
            {
                return cdVenta.Listar();
            }
            catch (Exception ex)
            {
                throw new Exception("Error en la capa de negocio al listar ventas: " + ex.Message);
            }
        }

        /// <summary>
        /// Inserta una nueva venta con validaciones
        /// </summary>
        public bool Insertar(EVenta venta)
        {
            try
            {
                ValidarDatos(venta);
                
                // El Total_Venta se inicializa en 0 y se actualiza automáticamente al agregar detalles
                venta.Total_Venta = 0;

                return cdVenta.Insertar(venta);
            }
            catch (Exception ex)
            {
                throw new Exception("Error en la capa de negocio al insertar venta: " + ex.Message);
            }
        }

        /// <summary>
        /// Actualiza una venta con validaciones
        /// </summary>
        public bool Actualizar(EVenta venta)
        {
            try
            {
                ValidarDatos(venta);
                return cdVenta.Actualizar(venta);
            }
            catch (Exception ex)
            {
                throw new Exception("Error en la capa de negocio al actualizar venta: " + ex.Message);
            }
        }

        /// <summary>
        /// Elimina una venta
        /// </summary>
        public bool Eliminar(int codVenta)
        {
            try
            {
                return cdVenta.Eliminar(codVenta);
            }
            catch (Exception ex)
            {
                throw new Exception("Error en la capa de negocio al eliminar venta: " + ex.Message);
            }
        }

        /// <summary>
        /// Busca una venta por su código
        /// </summary>
        public EVenta BuscarPorId(int codVenta)
        {
            try
            {
                return cdVenta.BuscarPorId(codVenta);
            }
            catch (Exception ex)
            {
                throw new Exception("Error en la capa de negocio al buscar venta: " + ex.Message);
            }
        }
    }
}

