using System;

namespace CapaEntidades
{
    /// <summary>
    /// Clase entidad para la tabla Distribuidores
    /// </summary>
    public class EDistribuidor
    {
        // Propiedades
        public int Cod_Distribuidor { get; set; }
        public string Nombre_Distribuidor { get; set; }
        public string Telefono { get; set; }
        public string Correo { get; set; }
        public string Direccion { get; set; }
        public bool Estado { get; set; }
        public string Usuario_Auditoria { get; set; }
        public DateTime Fecha_Auditoria { get; set; }

        // Constructor vacío
        public EDistribuidor()
        {
            Cod_Distribuidor = 0;
            Nombre_Distribuidor = string.Empty;
            Telefono = string.Empty;
            Correo = string.Empty;
            Direccion = string.Empty;
            Estado = true;
            Usuario_Auditoria = string.Empty;
            Fecha_Auditoria = DateTime.Now;
        }

        // Constructor con parámetros
        public EDistribuidor(int codDistribuidor, string nombreDistribuidor, string telefono,
                           string correo, string direccion, bool estado, string usuarioAuditoria, DateTime fechaAuditoria)
        {
            Cod_Distribuidor = codDistribuidor;
            Nombre_Distribuidor = nombreDistribuidor;
            Telefono = telefono;
            Correo = correo;
            Direccion = direccion;
            Estado = estado;
            Usuario_Auditoria = usuarioAuditoria;
            Fecha_Auditoria = fechaAuditoria;
        }
    }
}

