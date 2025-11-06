using System;

namespace CapaEntidades
{
    /// <summary>
    /// Clase entidad para la tabla Detalle_Ventas
    /// </summary>
    public class EDetalleVenta
    {
        // Propiedades
        public int Cod_Detalle_Venta { get; set; }
        public int Cod_Venta { get; set; }
        public int Cod_Material { get; set; }
        public int Cantidad { get; set; }
        public decimal Precio_Unitario { get; set; }
        public decimal Descuento { get; set; }
        public decimal Impuesto { get; set; }
        public decimal Total { get; set; }
        public bool Estado { get; set; }
        public string Usuario_Auditoria { get; set; }
        public DateTime Fecha_Auditoria { get; set; }

        // Propiedades de navegación
        public string Nombre_Material { get; set; }

        // Constructor vacío
        public EDetalleVenta()
        {
            Cod_Detalle_Venta = 0;
            Cod_Venta = 0;
            Cod_Material = 0;
            Cantidad = 1;
            Precio_Unitario = 0;
            Descuento = 0;
            Impuesto = 0;
            Total = 0;
            Estado = true;
            Usuario_Auditoria = string.Empty;
            Fecha_Auditoria = DateTime.Now;
            Nombre_Material = string.Empty;
        }

        // Constructor con parámetros
        public EDetalleVenta(int codDetalleVenta, int codVenta, int codMaterial, int cantidad,
                            decimal precioUnitario, decimal descuento, decimal impuesto, decimal total,
                            bool estado, string usuarioAuditoria, DateTime fechaAuditoria)
        {
            Cod_Detalle_Venta = codDetalleVenta;
            Cod_Venta = codVenta;
            Cod_Material = codMaterial;
            Cantidad = cantidad;
            Precio_Unitario = precioUnitario;
            Descuento = descuento;
            Impuesto = impuesto;
            Total = total;
            Estado = estado;
            Usuario_Auditoria = usuarioAuditoria;
            Fecha_Auditoria = fechaAuditoria;
        }
    }
}

