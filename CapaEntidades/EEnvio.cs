using System;

namespace CapaEntidades
{
    /// <summary>
    /// Clase entidad para la tabla Envios
    /// </summary>
    public class EEnvio
    {
        // Propiedades
        public int Cod_Envio { get; set; }
        public int Cod_Venta { get; set; }
        public DateTime Fecha_Envio { get; set; }
        public string Direccion_Envio { get; set; }
        public string Vehiculo_Asignado { get; set; }
        public decimal Costo_Envio { get; set; }
        public string Estado { get; set; }
        public string Usuario_Auditoria { get; set; }
        public DateTime Fecha_Auditoria { get; set; }

        // Propiedades de navegación
        public string Nombre_Cliente { get; set; }

        // Constructor vacío
        public EEnvio()
        {
            Cod_Envio = 0;
            Cod_Venta = 0;
            Fecha_Envio = DateTime.Now;
            Direccion_Envio = string.Empty;
            Vehiculo_Asignado = string.Empty;
            Costo_Envio = 0;
            Estado = "Pendiente";
            Usuario_Auditoria = string.Empty;
            Fecha_Auditoria = DateTime.Now;
            Nombre_Cliente = string.Empty;
        }

        // Constructor con parámetros
        public EEnvio(int codEnvio, int codVenta, DateTime fechaEnvio, string direccionEnvio,
                     string vehiculoAsignado, decimal costoEnvio, string estado,
                     string usuarioAuditoria, DateTime fechaAuditoria)
        {
            Cod_Envio = codEnvio;
            Cod_Venta = codVenta;
            Fecha_Envio = fechaEnvio;
            Direccion_Envio = direccionEnvio;
            Vehiculo_Asignado = vehiculoAsignado;
            Costo_Envio = costoEnvio;
            Estado = estado;
            Usuario_Auditoria = usuarioAuditoria;
            Fecha_Auditoria = fechaAuditoria;
        }
    }
}

