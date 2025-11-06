using System;
using CapaDatos;
using CapaEntidades;

namespace CapaNegocio
{
    /// <summary>
    /// Clase de lógica de negocio para Roles
    /// </summary>
    public class CN_Rol
    {
        private CD_Rol cdRol = new CD_Rol();

        /// <summary>
        /// Lista todos los roles
        /// </summary>
        public System.Data.DataTable Listar()
        {
            try
            {
                return cdRol.Listar();
            }
            catch (Exception ex)
            {
                throw new Exception("Error en la capa de negocio al listar roles: " + ex.Message);
            }
        }

        /// <summary>
        /// Inserta un nuevo rol con validaciones
        /// </summary>
        public bool Insertar(ERol rol)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(rol.Nombre_Rol))
                {
                    throw new ArgumentException("Debe ingresar el nombre del rol.");
                }

                return cdRol.Insertar(rol);
            }
            catch (Exception ex)
            {
                throw new Exception("Error en la capa de negocio al insertar rol: " + ex.Message);
            }
        }

        /// <summary>
        /// Actualiza un rol con validaciones
        /// </summary>
        public bool Actualizar(ERol rol)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(rol.Nombre_Rol))
                {
                    throw new ArgumentException("Debe ingresar el nombre del rol.");
                }

                return cdRol.Actualizar(rol);
            }
            catch (Exception ex)
            {
                throw new Exception("Error en la capa de negocio al actualizar rol: " + ex.Message);
            }
        }

        /// <summary>
        /// Elimina un rol
        /// </summary>
        public bool Eliminar(int codRol)
        {
            try
            {
                return cdRol.Eliminar(codRol);
            }
            catch (Exception ex)
            {
                throw new Exception("Error en la capa de negocio al eliminar rol: " + ex.Message);
            }
        }

        /// <summary>
        /// Busca un rol por su código
        /// </summary>
        public ERol BuscarPorId(int codRol)
        {
            try
            {
                return cdRol.BuscarPorId(codRol);
            }
            catch (Exception ex)
            {
                throw new Exception("Error en la capa de negocio al buscar rol: " + ex.Message);
            }
        }
    }
}

