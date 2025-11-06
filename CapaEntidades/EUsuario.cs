using System;

namespace CapaEntidades
{
    /// <summary>
    /// Clase entidad para la tabla Usuarios
    /// </summary>
    public class EUsuario
    {
        // Propiedades
        public int Cod_Usuario { get; set; }
        public int Cod_Empleado { get; set; }
        public int Cod_Rol { get; set; }
        public string Nombre_Usuario { get; set; }
        public string Clave { get; set; }
        public bool Estado { get; set; }
        public string Usuario_Auditoria { get; set; }
        public DateTime Fecha_Auditoria { get; set; }

        // Propiedades de navegación (opcionales)
        public string Nombre_Empleado { get; set; }
        public string Nombre_Rol { get; set; }

        // Constructor vacío
        public EUsuario()
        {
            Cod_Usuario = 0;
            Cod_Empleado = 0;
            Cod_Rol = 0;
            Nombre_Usuario = string.Empty;
            Clave = string.Empty;
            Estado = true;
            Usuario_Auditoria = string.Empty;
            Fecha_Auditoria = DateTime.Now;
            Nombre_Empleado = string.Empty;
            Nombre_Rol = string.Empty;
        }

        // Constructor con parámetros
        public EUsuario(int codUsuario, int codEmpleado, int codRol, string nombreUsuario,
                       string clave, bool estado, string usuarioAuditoria, DateTime fechaAuditoria)
        {
            Cod_Usuario = codUsuario;
            Cod_Empleado = codEmpleado;
            Cod_Rol = codRol;
            Nombre_Usuario = nombreUsuario;
            Clave = clave;
            Estado = estado;
            Usuario_Auditoria = usuarioAuditoria;
            Fecha_Auditoria = fechaAuditoria;
        }
    }
}

