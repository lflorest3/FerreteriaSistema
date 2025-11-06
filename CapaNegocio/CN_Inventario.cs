using System;
using CapaDatos;
using CapaEntidades;

namespace CapaNegocio
{
    /// <summary>
    /// Clase de lógica de negocio para Inventarios
    /// Implementa validaciones de cantidades y fechas
    /// </summary>
    public class CN_Inventario
    {
        private CD_Inventario cdInventario = new CD_Inventario();

        /// <summary>
        /// Lista todos los inventarios
        /// </summary>
        public System.Data.DataTable Listar()
        {
            try
            {
                return cdInventario.Listar();
            }
            catch (Exception ex)
            {
                throw new Exception("Error en la capa de negocio al listar inventarios: " + ex.Message);
            }
        }

        /// <summary>
        /// Valida que la cantidad no sea negativa
        /// </summary>
        public bool ValidarCantidad(int cantidad)
        {
            if (cantidad < 0)
            {
                throw new ArgumentException("La cantidad no puede ser negativa.");
            }

            return true;
        }

        /// <summary>
        /// Valida que el stock mínimo no sea negativo
        /// </summary>
        public bool ValidarStockMinimo(int stockMinimo)
        {
            if (stockMinimo < 0)
            {
                throw new ArgumentException("El stock mínimo no puede ser negativo.");
            }

            return true;
        }

        /// <summary>
        /// Valida que la fecha de última actualización no sea anterior a hoy
        /// </summary>
        public bool ValidarFechaActualizacion(DateTime fechaActualizacion)
        {
            if (fechaActualizacion < DateTime.Now.Date)
            {
                throw new ArgumentException("La fecha de última actualización no puede ser anterior a hoy.");
            }

            return true;
        }

        /// <summary>
        /// Valida los datos antes de insertar
        /// </summary>
        public bool ValidarDatos(EInventario inventario)
        {
            if (inventario.Cod_Sucursal <= 0)
            {
                throw new ArgumentException("Debe seleccionar una sucursal válida.");
            }

            if (inventario.Cod_Material <= 0)
            {
                throw new ArgumentException("Debe seleccionar un material válido.");
            }

            ValidarCantidad(inventario.Cantidad);
            ValidarStockMinimo(inventario.Stock_Minimo);
            ValidarFechaActualizacion(inventario.Fecha_Ultima_Actualizacion);

            return true;
        }

        /// <summary>
        /// Inserta un inventario con validaciones
        /// </summary>
        public bool Insertar(EInventario inventario)
        {
            try
            {
                // Si no se especifica fecha, usar la fecha actual
                if (inventario.Fecha_Ultima_Actualizacion == DateTime.MinValue)
                {
                    inventario.Fecha_Ultima_Actualizacion = DateTime.Now;
                }

                ValidarDatos(inventario);
                return cdInventario.Insertar(inventario);
            }
            catch (Exception ex)
            {
                throw new Exception("Error en la capa de negocio al insertar inventario: " + ex.Message);
            }
        }

        /// <summary>
        /// Actualiza un inventario con validaciones
        /// </summary>
        public bool Actualizar(EInventario inventario)
        {
            try
            {
                // Actualizar fecha automáticamente
                inventario.Fecha_Ultima_Actualizacion = DateTime.Now;

                ValidarDatos(inventario);
                return cdInventario.Actualizar(inventario);
            }
            catch (Exception ex)
            {
                throw new Exception("Error en la capa de negocio al actualizar inventario: " + ex.Message);
            }
        }

        /// <summary>
        /// Elimina un inventario
        /// </summary>
        public bool Eliminar(int codInventario)
        {
            try
            {
                return cdInventario.Eliminar(codInventario);
            }
            catch (Exception ex)
            {
                throw new Exception("Error en la capa de negocio al eliminar inventario: " + ex.Message);
            }
        }
    }
}

