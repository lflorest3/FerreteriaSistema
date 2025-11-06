using System;

namespace CapaEntidades
{
    /// <summary>
    /// Clase entidad para la tabla Ventas
    /// </summary>
    public class EVenta
    {
        // Propiedades
        public int Cod_Venta { get; set; }
        public int Cod_Cliente { get; set; }
        public int Cod_Sucursal { get; set; }
        public DateTime Fecha_Venta { get; set; }
        public decimal Total_Venta { get; set; }
        public string Metodo_Pago { get; set; }
        public bool Estado { get; set; }
        public string Usuario_Auditoria { get; set; }
        public DateTime Fecha_Auditoria { get; set; }

        // Propiedades de navegación
        public string Nombre_Cliente { get; set; }
        public string Nombre_Sucursal { get; set; }

        // Constructor vacío
        public EVenta()
        {
            Cod_Venta = 0;
            Cod_Cliente = 0;
            Cod_Sucursal = 0;
            Fecha_Venta = DateTime.Now;
            Total_Venta = 0;
            Metodo_Pago = string.Empty;
            Estado = true;
            Usuario_Auditoria = string.Empty;
            Fecha_Auditoria = DateTime.Now;
            Nombre_Cliente = string.Empty;
            Nombre_Sucursal = string.Empty;
        }

        // Constructor con parámetros
        public EVenta(int codVenta, int codCliente, int codSucursal, DateTime fechaVenta,
                     decimal totalVenta, string metodoPago, bool estado, string usuarioAuditoria, DateTime fechaAuditoria)
        {
            Cod_Venta = codVenta;
            Cod_Cliente = codCliente;
            Cod_Sucursal = codSucursal;
            Fecha_Venta = fechaVenta;
            Total_Venta = totalVenta;
            Metodo_Pago = metodoPago;
            Estado = estado;
            Usuario_Auditoria = usuarioAuditoria;
            Fecha_Auditoria = fechaAuditoria;
        }
    }
}

