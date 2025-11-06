using System;

namespace CapaEntidades
{
    /// <summary>
    /// Clase entidad para la tabla Pagos_Clientes
    /// </summary>
    public class EPagoCliente
    {
        // Propiedades
        public int Cod_Pago_Cliente { get; set; }
        public int Cod_Venta { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Monto { get; set; }
        public string Metodo_Pago { get; set; }
        public string Referencia_Pago { get; set; }
        public bool Estado { get; set; }
        public string Usuario_Auditoria { get; set; }
        public DateTime Fecha_Auditoria { get; set; }

        // Propiedades de navegación
        public string Nombre_Cliente { get; set; }
        public decimal Total_Venta { get; set; }

        // Constructor vacío
        public EPagoCliente()
        {
            Cod_Pago_Cliente = 0;
            Cod_Venta = 0;
            Fecha = DateTime.Now;
            Monto = 0;
            Metodo_Pago = string.Empty;
            Referencia_Pago = string.Empty;
            Estado = true;
            Usuario_Auditoria = string.Empty;
            Fecha_Auditoria = DateTime.Now;
            Nombre_Cliente = string.Empty;
            Total_Venta = 0;
        }

        // Constructor con parámetros
        public EPagoCliente(int codPagoCliente, int codVenta, DateTime fecha, decimal monto,
                           string metodoPago, string referenciaPago, bool estado,
                           string usuarioAuditoria, DateTime fechaAuditoria)
        {
            Cod_Pago_Cliente = codPagoCliente;
            Cod_Venta = codVenta;
            Fecha = fecha;
            Monto = monto;
            Metodo_Pago = metodoPago;
            Referencia_Pago = referenciaPago;
            Estado = estado;
            Usuario_Auditoria = usuarioAuditoria;
            Fecha_Auditoria = fechaAuditoria;
        }
    }
}

