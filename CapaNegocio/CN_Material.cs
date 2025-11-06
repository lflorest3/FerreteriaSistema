using System;
using CapaDatos;
using CapaEntidades;

namespace CapaNegocio
{
    /// <summary>
    /// Clase de lógica de negocio para Materiales
    /// Implementa validaciones de precios y stock
    /// </summary>
    public class CN_Material
    {
        private CD_Material cdMaterial = new CD_Material();

        /// <summary>
        /// Lista todos los materiales
        /// </summary>
        public System.Data.DataTable Listar()
        {
            try
            {
                return cdMaterial.Listar();
            }
            catch (Exception ex)
            {
                throw new Exception("Error en la capa de negocio al listar materiales: " + ex.Message);
            }
        }

        /// <summary>
        /// Valida que el precio no sea negativo
        /// </summary>
        public bool ValidarPrecio(decimal precio)
        {
            if (precio < 0)
            {
                throw new ArgumentException("El precio no puede ser negativo.");
            }

            return true;
        }

        /// <summary>
        /// Valida que el stock no sea negativo
        /// </summary>
        public bool ValidarStock(int stock)
        {
            if (stock < 0)
            {
                throw new ArgumentException("El stock no puede ser negativo.");
            }

            return true;
        }

        /// <summary>
        /// Valida los datos antes de insertar
        /// </summary>
        public bool ValidarDatos(EMaterial material)
        {
            if (material.Cod_Distribuidor <= 0)
            {
                throw new ArgumentException("Debe seleccionar un distribuidor válido.");
            }

            if (string.IsNullOrWhiteSpace(material.Nombre))
            {
                throw new ArgumentException("Debe ingresar el nombre del material.");
            }

            ValidarPrecio(material.Precio);
            ValidarStock(material.Stock);

            return true;
        }

        /// <summary>
        /// Inserta un material con validaciones
        /// </summary>
        public bool Insertar(EMaterial material)
        {
            try
            {
                ValidarDatos(material);
                return cdMaterial.Insertar(material);
            }
            catch (Exception ex)
            {
                throw new Exception("Error en la capa de negocio al insertar material: " + ex.Message);
            }
        }

        /// <summary>
        /// Actualiza un material con validaciones
        /// </summary>
        public bool Actualizar(EMaterial material)
        {
            try
            {
                ValidarDatos(material);
                return cdMaterial.Actualizar(material);
            }
            catch (Exception ex)
            {
                throw new Exception("Error en la capa de negocio al actualizar material: " + ex.Message);
            }
        }

        /// <summary>
        /// Elimina un material
        /// </summary>
        public bool Eliminar(int codMaterial)
        {
            try
            {
                return cdMaterial.Eliminar(codMaterial);
            }
            catch (Exception ex)
            {
                throw new Exception("Error en la capa de negocio al eliminar material: " + ex.Message);
            }
        }
    }
}

