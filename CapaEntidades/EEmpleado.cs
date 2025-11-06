using System;

namespace CapaEntidades
{
    /// <summary>
    /// Clase entidad para la tabla Empleados
    /// </summary>
    public class EEmpleado
    {
        // Propiedades
        public int Cod_Empleado { get; set; }
        public string Nombres { get; set; }
        public string Telefono { get; set; }
        public string Correo { get; set; }
        public string Cargo { get; set; }
        public decimal Salario_Base { get; set; }
        public DateTime Fecha_Ingreso { get; set; }
        public bool Estado { get; set; }
        public string Usuario_Auditoria { get; set; }
        public DateTime Fecha_Auditoria { get; set; }

        // Constructor vacío
        public EEmpleado()
        {
            Cod_Empleado = 0;
            Nombres = string.Empty;
            Telefono = string.Empty;
            Correo = string.Empty;
            Cargo = string.Empty;
            Salario_Base = 0;
            Fecha_Ingreso = DateTime.Now;
            Estado = true;
            Usuario_Auditoria = string.Empty;
            Fecha_Auditoria = DateTime.Now;
        }

        // Constructor con parámetros
        public EEmpleado(int codEmpleado, string nombres, string telefono, string correo,
                        string cargo, decimal salarioBase, DateTime fechaIngreso, bool estado,
                        string usuarioAuditoria, DateTime fechaAuditoria)
        {
            Cod_Empleado = codEmpleado;
            Nombres = nombres;
            Telefono = telefono;
            Correo = correo;
            Cargo = cargo;
            Salario_Base = salarioBase;
            Fecha_Ingreso = fechaIngreso;
            Estado = estado;
            Usuario_Auditoria = usuarioAuditoria;
            Fecha_Auditoria = fechaAuditoria;
        }
    }
}

