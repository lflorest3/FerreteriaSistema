using System;
using CapaDatos;
using CapaEntidades;

namespace CapaNegocio
{
    /// <summary>
    /// Clase de lógica de negocio para Detalle_Ventas
    /// Implementa cálculos de descuentos, impuestos y totales
    /// </summary>
    public class CN_DetalleVenta
    {
        private CD_DetalleVenta cdDetalleVenta = new CD_DetalleVenta();

        /// <summary>
        /// Calcula el descuento según el porcentaje seleccionado
        /// Opciones: 5%, 10%, 15%
        /// </summary>
        public decimal CalcularDescuento(decimal precioUnitario, int cantidad, decimal porcentajeDescuento)
        {
            if (precioUnitario < 0 || cantidad < 0)
            {
                throw new ArgumentException("El precio y la cantidad no pueden ser negativos.");
            }

            if (porcentajeDescuento < 0 || porcentajeDescuento > 100)
            {
                throw new ArgumentException("El porcentaje de descuento debe estar entre 0 y 100.");
            }

            decimal subtotal = precioUnitario * cantidad;
            decimal descuento = subtotal * (porcentajeDescuento / 100m);
            return Math.Round(descuento, 2);
        }

        /// <summary>
        /// Calcula el impuesto del 12% sobre el subtotal
        /// </summary>
        public decimal CalcularImpuesto(decimal precioUnitario, int cantidad)
        {
            if (precioUnitario < 0 || cantidad < 0)
            {
                throw new ArgumentException("El precio y la cantidad no pueden ser negativos.");
            }

            decimal subtotal = precioUnitario * cantidad;
            decimal impuesto = subtotal * 0.12m; // 12% de impuesto
            return Math.Round(impuesto, 2);
        }

        /// <summary>
        /// Calcula el total del detalle: (Precio * Cantidad) - Descuento + Impuesto
        /// </summary>
        public decimal CalcularTotal(decimal precioUnitario, int cantidad, decimal descuento, decimal impuesto)
        {
            if (precioUnitario < 0 || cantidad < 0 || descuento < 0 || impuesto < 0)
            {
                throw new ArgumentException("Los valores no pueden ser negativos.");
            }

            decimal subtotal = precioUnitario * cantidad;
            decimal total = subtotal - descuento + impuesto;
            return Math.Round(total, 2);
        }

        /// <summary>
        /// Calcula todos los valores del detalle de venta
        /// </summary>
        public EDetalleVenta CalcularDetalleCompleto(decimal precioUnitario, int cantidad, decimal porcentajeDescuento)
        {
            EDetalleVenta detalle = new EDetalleVenta();
            
            detalle.Precio_Unitario = precioUnitario;
            detalle.Cantidad = cantidad;
            detalle.Descuento = CalcularDescuento(precioUnitario, cantidad, porcentajeDescuento);
            detalle.Impuesto = CalcularImpuesto(precioUnitario, cantidad);
            detalle.Total = CalcularTotal(precioUnitario, cantidad, detalle.Descuento, detalle.Impuesto);

            return detalle;
        }

        /// <summary>
        /// Valida los datos antes de insertar
        /// </summary>
        public bool ValidarDatos(EDetalleVenta detalle)
        {
            if (detalle.Cod_Venta <= 0)
            {
                throw new ArgumentException("Debe seleccionar una venta válida.");
            }

            if (detalle.Cod_Material <= 0)
            {
                throw new ArgumentException("Debe seleccionar un material válido.");
            }

            if (detalle.Cantidad <= 0)
            {
                throw new ArgumentException("La cantidad debe ser mayor a cero.");
            }

            if (detalle.Precio_Unitario <= 0)
            {
                throw new ArgumentException("El precio unitario debe ser mayor a cero.");
            }

            if (detalle.Total < 0)
            {
                throw new ArgumentException("El total no puede ser negativo.");
            }

            return true;
        }

        /// <summary>
        /// Inserta un detalle de venta con validaciones
        /// </summary>
        public bool Insertar(EDetalleVenta detalle)
        {
            try
            {
                ValidarDatos(detalle);
                return cdDetalleVenta.Insertar(detalle);
            }
            catch (Exception ex)
            {
                throw new Exception("Error en la capa de negocio al insertar detalle de venta: " + ex.Message);
            }
        }

        /// <summary>
        /// Actualiza un detalle de venta con validaciones
        /// </summary>
        public bool Actualizar(EDetalleVenta detalle)
        {
            try
            {
                ValidarDatos(detalle);
                return cdDetalleVenta.Actualizar(detalle);
            }
            catch (Exception ex)
            {
                throw new Exception("Error en la capa de negocio al actualizar detalle de venta: " + ex.Message);
            }
        }

        /// <summary>
        /// Elimina un detalle de venta
        /// </summary>
        public bool Eliminar(int codDetalleVenta, int codVenta)
        {
            try
            {
                return cdDetalleVenta.Eliminar(codDetalleVenta, codVenta);
            }
            catch (Exception ex)
            {
                throw new Exception("Error en la capa de negocio al eliminar detalle de venta: " + ex.Message);
            }
        }

        /// <summary>
        /// Lista todos los detalles de venta de una venta específica
        /// </summary>
        public System.Data.DataTable ListarPorVenta(int codVenta)
        {
            try
            {
                return cdDetalleVenta.ListarPorVenta(codVenta);
            }
            catch (Exception ex)
            {
                throw new Exception("Error en la capa de negocio al listar detalles de venta: " + ex.Message);
            }
        }
    }
}

