using System;

namespace CapaEntidades
{
    /// <summary>
    /// Clase entidad para la tabla Pagos_Distribuidores
    /// </summary>
    public class EPagoDistribuidor
    {
        // Propiedades
        public int Cod_Pago_Distribuidor { get; set; }
        public int Cod_Distribuidor { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Monto { get; set; }
        public string Metodo_Pago { get; set; }
        public string Referencia_Pago { get; set; }
        public bool Estado { get; set; }
        public string Usuario_Auditoria { get; set; }
        public DateTime Fecha_Auditoria { get; set; }

        // Propiedades de navegación
        public string Nombre_Distribuidor { get; set; }

        // Constructor vacío
        public EPagoDistribuidor()
        {
            Cod_Pago_Distribuidor = 0;
            Cod_Distribuidor = 0;
            Fecha = DateTime.Now;
            Monto = 0;
            Metodo_Pago = string.Empty;
            Referencia_Pago = string.Empty;
            Estado = true;
            Usuario_Auditoria = string.Empty;
            Fecha_Auditoria = DateTime.Now;
            Nombre_Distribuidor = string.Empty;
        }

        // Constructor con parámetros
        public EPagoDistribuidor(int codPagoDistribuidor, int codDistribuidor, DateTime fecha,
                                decimal monto, string metodoPago, string referenciaPago, bool estado,
                                string usuarioAuditoria, DateTime fechaAuditoria)
        {
            Cod_Pago_Distribuidor = codPagoDistribuidor;
            Cod_Distribuidor = codDistribuidor;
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

