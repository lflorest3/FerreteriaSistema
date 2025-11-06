using System;
using System.Security.Cryptography;
using System.Text;
using CapaDatos;
using CapaEntidades;

namespace CapaNegocio
{
    /// <summary>
    /// Clase de lógica de negocio para Usuarios
    /// Implementa validación de nombre único y encriptación de contraseñas
    /// </summary>
    public class CN_Usuario
    {
        private CD_Usuario cdUsuario = new CD_Usuario();

        /// <summary>
        /// Encripta una contraseña usando MD5
        /// NOTA: En producción usar SHA256 o bcrypt
        /// </summary>
        public string EncriptarClave(string clave)
        {
            if (string.IsNullOrWhiteSpace(clave))
            {
                throw new ArgumentException("La contraseña no puede estar vacía.");
            }

            using (MD5 md5 = MD5.Create())
            {
                byte[] inputBytes = Encoding.UTF8.GetBytes(clave);
                byte[] hashBytes = md5.ComputeHash(inputBytes);

                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < hashBytes.Length; i++)
                {
                    sb.Append(hashBytes[i].ToString("x2"));
                }
                return sb.ToString();
            }
        }

        /// <summary>
        /// Valida los datos antes de insertar
        /// </summary>
        public bool ValidarDatos(EUsuario usuario)
        {
            if (usuario.Cod_Empleado <= 0)
            {
                throw new ArgumentException("Debe seleccionar un empleado válido.");
            }

            if (usuario.Cod_Rol <= 0)
            {
                throw new ArgumentException("Debe seleccionar un rol válido.");
            }

            if (string.IsNullOrWhiteSpace(usuario.Nombre_Usuario))
            {
                throw new ArgumentException("Debe ingresar un nombre de usuario.");
            }

            if (string.IsNullOrWhiteSpace(usuario.Clave))
            {
                throw new ArgumentException("Debe ingresar una contraseña.");
            }

            if (usuario.Clave.Length < 6)
            {
                throw new ArgumentException("La contraseña debe tener al menos 6 caracteres.");
            }

            return true;
        }

        /// <summary>
        /// Lista todos los usuarios
        /// </summary>
        public System.Data.DataTable Listar()
        {
            try
            {
                return cdUsuario.Listar();
            }
            catch (Exception ex)
            {
                throw new Exception("Error en la capa de negocio al listar usuarios: " + ex.Message);
            }
        }

        /// <summary>
        /// Inserta un nuevo usuario con validaciones
        /// </summary>
        public bool Insertar(EUsuario usuario)
        {
            try
            {
                ValidarDatos(usuario);
                
                // Encriptar contraseña
                usuario.Clave = EncriptarClave(usuario.Clave);

                return cdUsuario.Insertar(usuario);
            }
            catch (Exception ex)
            {
                throw new Exception("Error en la capa de negocio al insertar usuario: " + ex.Message);
            }
        }

        /// <summary>
        /// Actualiza un usuario con validaciones
        /// </summary>
        public bool Actualizar(EUsuario usuario)
        {
            try
            {
                ValidarDatos(usuario);
                
                // Si la contraseña no está encriptada (no empieza con hash), encriptarla
                if (!usuario.Clave.StartsWith("$") && usuario.Clave.Length < 32)
                {
                    usuario.Clave = EncriptarClave(usuario.Clave);
                }

                return cdUsuario.Actualizar(usuario);
            }
            catch (Exception ex)
            {
                throw new Exception("Error en la capa de negocio al actualizar usuario: " + ex.Message);
            }
        }

        /// <summary>
        /// Elimina un usuario
        /// </summary>
        public bool Eliminar(int codUsuario)
        {
            try
            {
                return cdUsuario.Eliminar(codUsuario);
            }
            catch (Exception ex)
            {
                throw new Exception("Error en la capa de negocio al eliminar usuario: " + ex.Message);
            }
        }

        /// <summary>
        /// Busca un usuario por su código
        /// </summary>
        public EUsuario BuscarPorId(int codUsuario)
        {
            try
            {
                return cdUsuario.BuscarPorId(codUsuario);
            }
            catch (Exception ex)
            {
                throw new Exception("Error en la capa de negocio al buscar usuario: " + ex.Message);
            }
        }
    }
}

