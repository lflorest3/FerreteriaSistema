using System;
using CapaDatos;
using CapaEntidades;

namespace CapaNegocio
{
    /// <summary>
    /// Clase de lógica de negocio para Pagos_Empleados
    /// Implementa cálculos de salarios, horas extras y totales
    /// </summary>
    public class CN_PagoEmpleado
    {
        private CD_PagoEmpleado cdPagoEmpleado = new CD_PagoEmpleado();

        /// <summary>
        /// Lista todos los pagos de empleados
        /// </summary>
        public System.Data.DataTable Listar()
        {
            try
            {
                return cdPagoEmpleado.Listar();
            }
            catch (Exception ex)
            {
                throw new Exception("Error en la capa de negocio al listar pagos de empleados: " + ex.Message);
            }
        }

        /// <summary>
        /// Calcula las horas extras según la cantidad de horas
        /// Fórmula: Cantidad_Horas * 15
        /// </summary>
        public decimal CalcularHorasExtras(int cantidadHoras)
        {
            if (cantidadHoras < 0)
            {
                throw new ArgumentException("La cantidad de horas no puede ser negativa.");
            }

            decimal horasExtras = cantidadHoras * 15m;
            return Math.Round(horasExtras, 2);
        }

        /// <summary>
        /// Calcula el pago total: Salario_Base + Horas_Extras + Bonos - Descuentos
        /// </summary>
        public decimal CalcularPagoTotal(decimal salarioBase, decimal horasExtras, decimal bonos, decimal descuentos)
        {
            if (salarioBase < 0 || horasExtras < 0 || bonos < 0 || descuentos < 0)
            {
                throw new ArgumentException("Los valores no pueden ser negativos.");
            }

            decimal pagoTotal = salarioBase + horasExtras + bonos - descuentos;
            
            if (pagoTotal < 0)
            {
                throw new ArgumentException("El pago total no puede ser negativo.");
            }

            return Math.Round(pagoTotal, 2);
        }

        /// <summary>
        /// Obtiene el salario base de un empleado desde la base de datos
        /// </summary>
        public decimal ObtenerSalarioBase(int codEmpleado)
        {
            try
            {
                if (codEmpleado <= 0)
                {
                    throw new ArgumentException("Debe seleccionar un empleado válido.");
                }

                return cdPagoEmpleado.ObtenerSalarioBase(codEmpleado);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener salario base: " + ex.Message);
            }
        }

        /// <summary>
        /// Calcula el salario base según el cargo seleccionado
        /// </summary>
        public decimal AsignarSalarioPorCargo(string cargo)
        {
            if (string.IsNullOrWhiteSpace(cargo))
            {
                throw new ArgumentException("Debe especificar un cargo.");
            }

            // Tabla de salarios según cargo
            switch (cargo.ToUpper())
            {
                case "GERENTE":
                    return 15000.00m;
                case "VENDEDOR":
                    return 8000.00m;
                case "INVENTARISTA":
                    return 7500.00m;
                case "CAJERO":
                    return 7000.00m;
                case "SUPERVISOR":
                    return 10000.00m;
                case "ALMACENISTA":
                    return 6500.00m;
                default:
                    return 7000.00m; // Salario base por defecto
            }
        }

        /// <summary>
        /// Calcula todos los valores del pago de empleado
        /// </summary>
        public EPagoEmpleado CalcularPagoCompleto(int codEmpleado, int cantidadHoras, decimal bonos, decimal descuentos)
        {
            EPagoEmpleado pago = new EPagoEmpleado();
            
            pago.Cod_Empleado = codEmpleado;
            pago.Salario_Base = ObtenerSalarioBase(codEmpleado);
            pago.Horas_Extras = CalcularHorasExtras(cantidadHoras);
            pago.Bonos = bonos;
            pago.Descuentos = descuentos;
            pago.Pago_Total = CalcularPagoTotal(pago.Salario_Base, pago.Horas_Extras, pago.Bonos, pago.Descuentos);
            pago.Año = DateTime.Now.Year;
            pago.Mes = DateTime.Now.Month;
            pago.Fecha = DateTime.Now;

            return pago;
        }

        /// <summary>
        /// Valida los datos antes de insertar
        /// </summary>
        public bool ValidarDatos(EPagoEmpleado pago)
        {
            if (pago.Cod_Empleado <= 0)
            {
                throw new ArgumentException("Debe seleccionar un empleado válido.");
            }

            if (pago.Año < 2000 || pago.Año > 2100)
            {
                throw new ArgumentException("El año debe ser válido.");
            }

            if (pago.Mes < 1 || pago.Mes > 12)
            {
                throw new ArgumentException("El mes debe estar entre 1 y 12.");
            }

            if (pago.Salario_Base < 0)
            {
                throw new ArgumentException("El salario base no puede ser negativo.");
            }

            if (pago.Horas_Extras < 0)
            {
                throw new ArgumentException("Las horas extras no pueden ser negativas.");
            }

            if (pago.Bonos < 0)
            {
                throw new ArgumentException("Los bonos no pueden ser negativos.");
            }

            if (pago.Descuentos < 0)
            {
                throw new ArgumentException("Los descuentos no pueden ser negativos.");
            }

            if (pago.Pago_Total < 0)
            {
                throw new ArgumentException("El pago total no puede ser negativo.");
            }

            return true;
        }

        /// <summary>
        /// Inserta un pago de empleado con validaciones
        /// </summary>
        public bool Insertar(EPagoEmpleado pago)
        {
            try
            {
                ValidarDatos(pago);
                return cdPagoEmpleado.Insertar(pago);
            }
            catch (Exception ex)
            {
                throw new Exception("Error en la capa de negocio al insertar pago de empleado: " + ex.Message);
            }
        }

        /// <summary>
        /// Actualiza un pago de empleado con validaciones
        /// </summary>
        public bool Actualizar(EPagoEmpleado pago)
        {
            try
            {
                ValidarDatos(pago);
                return cdPagoEmpleado.Actualizar(pago);
            }
            catch (Exception ex)
            {
                throw new Exception("Error en la capa de negocio al actualizar pago de empleado: " + ex.Message);
            }
        }

        /// <summary>
        /// Elimina un pago de empleado
        /// </summary>
        public bool Eliminar(int codPagoEmpleado)
        {
            try
            {
                return cdPagoEmpleado.Eliminar(codPagoEmpleado);
            }
            catch (Exception ex)
            {
                throw new Exception("Error en la capa de negocio al eliminar pago de empleado: " + ex.Message);
            }
        }
    }
}

