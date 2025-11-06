using System;

namespace CapaEntidades
{
    /// <summary>
    /// Clase entidad para la tabla Pagos_Empleados
    /// </summary>
    public class EPagoEmpleado
    {
        // Propiedades
        public int Cod_Pago_Empleado { get; set; }
        public int Cod_Empleado { get; set; }
        public int Año { get; set; }
        public int Mes { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Salario_Base { get; set; }
        public decimal Horas_Extras { get; set; }
        public decimal Bonos { get; set; }
        public decimal Descuentos { get; set; }
        public decimal Pago_Total { get; set; }
        public bool Estado { get; set; }
        public string Usuario_Auditoria { get; set; }
        public DateTime Fecha_Auditoria { get; set; }

        // Propiedades de navegación
        public string Nombre_Empleado { get; set; }
        public int Cantidad_Horas { get; set; } // Para cálculo de horas extras

        // Constructor vacío
        public EPagoEmpleado()
        {
            Cod_Pago_Empleado = 0;
            Cod_Empleado = 0;
            Año = DateTime.Now.Year;
            Mes = DateTime.Now.Month;
            Fecha = DateTime.Now;
            Salario_Base = 0;
            Horas_Extras = 0;
            Bonos = 0;
            Descuentos = 0;
            Pago_Total = 0;
            Estado = true;
            Usuario_Auditoria = string.Empty;
            Fecha_Auditoria = DateTime.Now;
            Nombre_Empleado = string.Empty;
            Cantidad_Horas = 0;
        }

        // Constructor con parámetros
        public EPagoEmpleado(int codPagoEmpleado, int codEmpleado, int año, int mes, DateTime fecha,
                            decimal salarioBase, decimal horasExtras, decimal bonos, decimal descuentos,
                            decimal pagoTotal, bool estado, string usuarioAuditoria, DateTime fechaAuditoria)
        {
            Cod_Pago_Empleado = codPagoEmpleado;
            Cod_Empleado = codEmpleado;
            Año = año;
            Mes = mes;
            Fecha = fecha;
            Salario_Base = salarioBase;
            Horas_Extras = horasExtras;
            Bonos = bonos;
            Descuentos = descuentos;
            Pago_Total = pagoTotal;
            Estado = estado;
            Usuario_Auditoria = usuarioAuditoria;
            Fecha_Auditoria = fechaAuditoria;
        }
    }
}

