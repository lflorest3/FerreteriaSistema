using System;

namespace CapaEntidades
{
    /// <summary>
    /// Clase entidad para la tabla Clientes
    /// </summary>
    public class ECliente
    {
        // Propiedades
        public int Cod_Cliente { get; set; }
        public string Nombres { get; set; }
        public string Nit { get; set; }
        public string Telefono { get; set; }
        public string Direccion { get; set; }
        public string Departamento { get; set; }
        public string Tipo_Cliente { get; set; }
        public bool Estado { get; set; }
        public string Usuario_Auditoria { get; set; }
        public DateTime Fecha_Auditoria { get; set; }

        // Constructor vacío
        public ECliente()
        {
            Cod_Cliente = 0;
            Nombres = string.Empty;
            Nit = string.Empty;
            Telefono = string.Empty;
            Direccion = string.Empty;
            Departamento = string.Empty;
            Tipo_Cliente = string.Empty;
            Estado = true;
            Usuario_Auditoria = string.Empty;
            Fecha_Auditoria = DateTime.Now;
        }

        // Constructor con parámetros
        public ECliente(int codCliente, string nombres, string nit, string telefono,
                       string direccion, string departamento, string tipoCliente, bool estado,
                       string usuarioAuditoria, DateTime fechaAuditoria)
        {
            Cod_Cliente = codCliente;
            Nombres = nombres;
            Nit = nit;
            Telefono = telefono;
            Direccion = direccion;
            Departamento = departamento;
            Tipo_Cliente = tipoCliente;
            Estado = estado;
            Usuario_Auditoria = usuarioAuditoria;
            Fecha_Auditoria = fechaAuditoria;
        }
    }
}

