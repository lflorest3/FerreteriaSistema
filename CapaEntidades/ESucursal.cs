using System;

namespace CapaEntidades
{
    /// <summary>
    /// Clase entidad para la tabla Sucursales
    /// </summary>
    public class ESucursal
    {
        // Propiedades
        public int Cod_Sucursal { get; set; }
        public string Nombre_Sucursal { get; set; }
        public string Direccion { get; set; }
        public string Telefono { get; set; }
        public string Correo { get; set; }
        public string Codigo_Postal { get; set; }
        public bool Estado { get; set; }
        public string Usuario_Auditoria { get; set; }
        public DateTime Fecha_Auditoria { get; set; }

        // Constructor vacío
        public ESucursal()
        {
            Cod_Sucursal = 0;
            Nombre_Sucursal = string.Empty;
            Direccion = string.Empty;
            Telefono = string.Empty;
            Correo = string.Empty;
            Codigo_Postal = string.Empty;
            Estado = true;
            Usuario_Auditoria = string.Empty;
            Fecha_Auditoria = DateTime.Now;
        }

        // Constructor con parámetros
        public ESucursal(int codSucursal, string nombreSucursal, string direccion, string telefono,
                        string correo, string codigoPostal, bool estado, string usuarioAuditoria, DateTime fechaAuditoria)
        {
            Cod_Sucursal = codSucursal;
            Nombre_Sucursal = nombreSucursal;
            Direccion = direccion;
            Telefono = telefono;
            Correo = correo;
            Codigo_Postal = codigoPostal;
            Estado = estado;
            Usuario_Auditoria = usuarioAuditoria;
            Fecha_Auditoria = fechaAuditoria;
        }
    }
}

