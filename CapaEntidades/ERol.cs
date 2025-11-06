using System;

namespace CapaEntidades
{
    /// <summary>
    /// Clase entidad para la tabla Roles
    /// </summary>
    public class ERol
    {
        // Propiedades
        public int Cod_Rol { get; set; }
        public string Nombre_Rol { get; set; }
        public string Descripcion { get; set; }
        public string Pantalla { get; set; }
        public string Tipo_Permiso { get; set; }
        public bool Estado_Rol { get; set; }
        public string Usuario_Auditoria { get; set; }
        public DateTime Fecha_Auditoria { get; set; }

        // Constructor vacío
        public ERol()
        {
            Cod_Rol = 0;
            Nombre_Rol = string.Empty;
            Descripcion = string.Empty;
            Pantalla = string.Empty;
            Tipo_Permiso = string.Empty;
            Estado_Rol = true;
            Usuario_Auditoria = string.Empty;
            Fecha_Auditoria = DateTime.Now;
        }

        // Constructor con parámetros
        public ERol(int codRol, string nombreRol, string descripcion, string pantalla, 
                   string tipoPermiso, bool estadoRol, string usuarioAuditoria, DateTime fechaAuditoria)
        {
            Cod_Rol = codRol;
            Nombre_Rol = nombreRol;
            Descripcion = descripcion;
            Pantalla = pantalla;
            Tipo_Permiso = tipoPermiso;
            Estado_Rol = estadoRol;
            Usuario_Auditoria = usuarioAuditoria;
            Fecha_Auditoria = fechaAuditoria;
        }
    }
}

