using System;

namespace CapaEntidades
{
    /// <summary>
    /// Clase entidad para la tabla Materiales
    /// </summary>
    public class EMaterial
    {
        // Propiedades
        public int Cod_Material { get; set; }
        public int Cod_Distribuidor { get; set; }
        public string Codigo_Barra { get; set; }
        public string Nombre { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public string Categoria { get; set; }
        public bool Estado { get; set; }
        public string Usuario_Auditoria { get; set; }
        public DateTime Fecha_Auditoria { get; set; }

        // Propiedad de navegación
        public string Nombre_Distribuidor { get; set; }

        // Constructor vacío
        public EMaterial()
        {
            Cod_Material = 0;
            Cod_Distribuidor = 0;
            Codigo_Barra = string.Empty;
            Nombre = string.Empty;
            Precio = 0;
            Stock = 0;
            Categoria = string.Empty;
            Estado = true;
            Usuario_Auditoria = string.Empty;
            Fecha_Auditoria = DateTime.Now;
            Nombre_Distribuidor = string.Empty;
        }

        // Constructor con parámetros
        public EMaterial(int codMaterial, int codDistribuidor, string codigoBarra, string nombre,
                        decimal precio, int stock, string categoria, bool estado,
                        string usuarioAuditoria, DateTime fechaAuditoria)
        {
            Cod_Material = codMaterial;
            Cod_Distribuidor = codDistribuidor;
            Codigo_Barra = codigoBarra;
            Nombre = nombre;
            Precio = precio;
            Stock = stock;
            Categoria = categoria;
            Estado = estado;
            Usuario_Auditoria = usuarioAuditoria;
            Fecha_Auditoria = fechaAuditoria;
        }
    }
}

