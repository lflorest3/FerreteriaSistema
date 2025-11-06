using System;
using CapaDatos;
using CapaEntidades;

namespace CapaNegocio
{
    /// <summary>
    /// Clase de lógica de negocio para Empleados
    /// Implementa validaciones de fechas y asignación de salarios
    /// </summary>
    public class CN_Empleado
    {
        private CD_Empleado cdEmpleado = new CD_Empleado();

        /// <summary>
        /// Lista todos los empleados
        /// </summary>
        public System.Data.DataTable Listar()
        {
            try
            {
                return cdEmpleado.Listar();
            }
            catch (Exception ex)
            {
                throw new Exception("Error en la capa de negocio al listar empleados: " + ex.Message);
            }
        }

        /// <summary>
        /// Asigna el salario base según el cargo seleccionado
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
        /// Valida que la fecha de ingreso no sea menor a la fecha actual
        /// </summary>
        public bool ValidarFechaIngreso(DateTime fechaIngreso)
        {
            if (fechaIngreso > DateTime.Now)
            {
                throw new ArgumentException("La fecha de ingreso no puede ser mayor a la fecha actual.");
            }

            return true;
        }

        /// <summary>
        /// Valida los datos antes de insertar
        /// </summary>
        public bool ValidarDatos(EEmpleado empleado)
        {
            if (string.IsNullOrWhiteSpace(empleado.Nombres))
            {
                throw new ArgumentException("Debe ingresar el nombre del empleado.");
            }

            if (string.IsNullOrWhiteSpace(empleado.Cargo))
            {
                throw new ArgumentException("Debe especificar el cargo del empleado.");
            }

            if (empleado.Salario_Base < 0)
            {
                throw new ArgumentException("El salario base no puede ser negativo.");
            }

            ValidarFechaIngreso(empleado.Fecha_Ingreso);

            return true;
        }

        /// <summary>
        /// Inserta un empleado con validaciones
        /// </summary>
        public bool Insertar(EEmpleado empleado)
        {
            try
            {
                // Asignar salario automáticamente si no se especificó
                if (empleado.Salario_Base == 0)
                {
                    empleado.Salario_Base = AsignarSalarioPorCargo(empleado.Cargo);
                }

                ValidarDatos(empleado);
                return cdEmpleado.Insertar(empleado);
            }
            catch (Exception ex)
            {
                throw new Exception("Error en la capa de negocio al insertar empleado: " + ex.Message);
            }
        }

        /// <summary>
        /// Actualiza un empleado con validaciones
        /// </summary>
        public bool Actualizar(EEmpleado empleado)
        {
            try
            {
                ValidarDatos(empleado);
                return cdEmpleado.Actualizar(empleado);
            }
            catch (Exception ex)
            {
                throw new Exception("Error en la capa de negocio al actualizar empleado: " + ex.Message);
            }
        }

        /// <summary>
        /// Elimina un empleado
        /// </summary>
        public bool Eliminar(int codEmpleado)
        {
            try
            {
                return cdEmpleado.Eliminar(codEmpleado);
            }
            catch (Exception ex)
            {
                throw new Exception("Error en la capa de negocio al eliminar empleado: " + ex.Message);
            }
        }
    }
}

