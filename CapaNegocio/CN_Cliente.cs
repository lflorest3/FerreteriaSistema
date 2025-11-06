using System;
using CapaDatos;
using CapaEntidades;

namespace CapaNegocio
{
    /// <summary>
    /// Clase de lógica de negocio para Clientes
    /// </summary>
    public class CN_Cliente
    {
        private CD_Cliente cdCliente = new CD_Cliente();

        /// <summary>
        /// Lista todos los clientes
        /// </summary>
        public System.Data.DataTable Listar()
        {
            try
            {
                return cdCliente.Listar();
            }
            catch (Exception ex)
            {
                throw new Exception("Error en la capa de negocio al listar clientes: " + ex.Message);
            }
        }

        /// <summary>
        /// Inserta un nuevo cliente con validaciones
        /// </summary>
        public bool Insertar(ECliente cliente)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(cliente.Nombres))
                {
                    throw new ArgumentException("Debe ingresar el nombre del cliente.");
                }

                return cdCliente.Insertar(cliente);
            }
            catch (Exception ex)
            {
                throw new Exception("Error en la capa de negocio al insertar cliente: " + ex.Message);
            }
        }

        /// <summary>
        /// Actualiza un cliente con validaciones
        /// </summary>
        public bool Actualizar(ECliente cliente)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(cliente.Nombres))
                {
                    throw new ArgumentException("Debe ingresar el nombre del cliente.");
                }

                return cdCliente.Actualizar(cliente);
            }
            catch (Exception ex)
            {
                throw new Exception("Error en la capa de negocio al actualizar cliente: " + ex.Message);
            }
        }

        /// <summary>
        /// Elimina un cliente
        /// </summary>
        public bool Eliminar(int codCliente)
        {
            try
            {
                return cdCliente.Eliminar(codCliente);
            }
            catch (Exception ex)
            {
                throw new Exception("Error en la capa de negocio al eliminar cliente: " + ex.Message);
            }
        }

        /// <summary>
        /// Busca un cliente por su código
        /// </summary>
        public ECliente BuscarPorId(int codCliente)
        {
            try
            {
                return cdCliente.BuscarPorId(codCliente);
            }
            catch (Exception ex)
            {
                throw new Exception("Error en la capa de negocio al buscar cliente: " + ex.Message);
            }
        }
    }
}

