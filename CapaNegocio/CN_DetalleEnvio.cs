using System;
using CapaDatos;
using CapaEntidades;

namespace CapaNegocio
{
    /// <summary>
    /// Clase de lógica de negocio para Detalle_Envios
    /// Implementa cálculo de Costo_Total = Costo_Unitario * Cantidad
    /// </summary>
    public class CN_DetalleEnvio
    {
        private CD_DetalleEnvio cdDetalleEnvio = new CD_DetalleEnvio();

        /// <summary>
        /// Calcula el costo total: Costo_Unitario * Cantidad
        /// </summary>
        public decimal CalcularCostoTotal(decimal costoUnitario, int cantidad)
        {
            if (costoUnitario < 0 || cantidad < 0)
            {
                throw new ArgumentException("El costo unitario y la cantidad no pueden ser negativos.");
            }

            decimal costoTotal = costoUnitario * cantidad;
            return Math.Round(costoTotal, 2);
        }

        /// <summary>
        /// Calcula todos los valores del detalle de envío
        /// </summary>
        public EDetalleEnvio CalcularDetalleCompleto(decimal costoUnitario, int cantidad)
        {
            EDetalleEnvio detalle = new EDetalleEnvio();
            
            detalle.Costo_Unitario = costoUnitario;
            detalle.Cantidad = cantidad;
            detalle.Costo_Total = CalcularCostoTotal(costoUnitario, cantidad);

            return detalle;
        }

        /// <summary>
        /// Valida los datos antes de insertar
        /// </summary>
        public bool ValidarDatos(EDetalleEnvio detalle)
        {
            if (detalle.Cod_Envio <= 0)
            {
                throw new ArgumentException("Debe seleccionar un envío válido.");
            }

            if (detalle.Cod_Material <= 0)
            {
                throw new ArgumentException("Debe seleccionar un material válido.");
            }

            if (detalle.Cantidad <= 0)
            {
                throw new ArgumentException("La cantidad debe ser mayor a cero.");
            }

            if (detalle.Costo_Unitario <= 0)
            {
                throw new ArgumentException("El costo unitario debe ser mayor a cero.");
            }

            if (detalle.Costo_Total < 0)
            {
                throw new ArgumentException("El costo total no puede ser negativo.");
            }

            return true;
        }

        /// <summary>
        /// Lista todos los detalles de envío de un envío específico
        /// </summary>
        public System.Data.DataTable ListarPorEnvio(int codEnvio)
        {
            try
            {
                return cdDetalleEnvio.ListarPorEnvio(codEnvio);
            }
            catch (Exception ex)
            {
                throw new Exception("Error en la capa de negocio al listar detalles de envío: " + ex.Message);
            }
        }

        /// <summary>
        /// Inserta un detalle de envío con validaciones
        /// </summary>
        public bool Insertar(EDetalleEnvio detalle)
        {
            try
            {
                // Calcular costo total si no está calculado
                if (detalle.Costo_Total == 0)
                {
                    detalle.Costo_Total = CalcularCostoTotal(detalle.Costo_Unitario, detalle.Cantidad);
                }

                ValidarDatos(detalle);
                return cdDetalleEnvio.Insertar(detalle);
            }
            catch (Exception ex)
            {
                throw new Exception("Error en la capa de negocio al insertar detalle de envío: " + ex.Message);
            }
        }

        /// <summary>
        /// Actualiza un detalle de envío con validaciones
        /// </summary>
        public bool Actualizar(EDetalleEnvio detalle)
        {
            try
            {
                // Recalcular costo total
                detalle.Costo_Total = CalcularCostoTotal(detalle.Costo_Unitario, detalle.Cantidad);

                ValidarDatos(detalle);
                return cdDetalleEnvio.Actualizar(detalle);
            }
            catch (Exception ex)
            {
                throw new Exception("Error en la capa de negocio al actualizar detalle de envío: " + ex.Message);
            }
        }

        /// <summary>
        /// Elimina un detalle de envío
        /// </summary>
        public bool Eliminar(int codDetalleEnvio)
        {
            try
            {
                return cdDetalleEnvio.Eliminar(codDetalleEnvio);
            }
            catch (Exception ex)
            {
                throw new Exception("Error en la capa de negocio al eliminar detalle de envío: " + ex.Message);
            }
        }
    }
}

