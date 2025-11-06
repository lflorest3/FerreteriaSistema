using System;

namespace CapaEntidades
{
    /// <summary>
    /// Clase entidad para la tabla Detalle_Envios
    /// </summary>
    public class EDetalleEnvio
    {
        // Propiedades
        public int Cod_Detalle_Envio { get; set; }
        public int Cod_Envio { get; set; }
        public int Cod_Material { get; set; }
        public int Cantidad { get; set; }
        public decimal Costo_Unitario { get; set; }
        public decimal Costo_Total { get; set; }
        public bool Estado { get; set; }
        public string Usuario_Auditoria { get; set; }
        public DateTime Fecha_Auditoria { get; set; }

        // Propiedades de navegación
        public string Nombre_Material { get; set; }

        // Constructor vacío
        public EDetalleEnvio()
        {
            Cod_Detalle_Envio = 0;
            Cod_Envio = 0;
            Cod_Material = 0;
            Cantidad = 1;
            Costo_Unitario = 0;
            Costo_Total = 0;
            Estado = true;
            Usuario_Auditoria = string.Empty;
            Fecha_Auditoria = DateTime.Now;
            Nombre_Material = string.Empty;
        }

        // Constructor con parámetros
        public EDetalleEnvio(int codDetalleEnvio, int codEnvio, int codMaterial, int cantidad,
                           decimal costoUnitario, decimal costoTotal, bool estado,
                           string usuarioAuditoria, DateTime fechaAuditoria)
        {
            Cod_Detalle_Envio = codDetalleEnvio;
            Cod_Envio = codEnvio;
            Cod_Material = codMaterial;
            Cantidad = cantidad;
            Costo_Unitario = costoUnitario;
            Costo_Total = costoTotal;
            Estado = estado;
            Usuario_Auditoria = usuarioAuditoria;
            Fecha_Auditoria = fechaAuditoria;
        }
    }
}

