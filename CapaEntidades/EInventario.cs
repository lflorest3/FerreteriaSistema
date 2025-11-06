using System;

namespace CapaEntidades
{
    /// <summary>
    /// Clase entidad para la tabla Inventarios
    /// </summary>
    public class EInventario
    {
        // Propiedades
        public int Cod_Inventario { get; set; }
        public int Cod_Sucursal { get; set; }
        public int Cod_Material { get; set; }
        public int Cantidad { get; set; }
        public DateTime Fecha_Ultima_Actualizacion { get; set; }
        public int Stock_Minimo { get; set; }
        public bool Estado { get; set; }
        public string Usuario_Auditoria { get; set; }
        public DateTime Fecha_Auditoria { get; set; }

        // Propiedades de navegación
        public string Nombre_Sucursal { get; set; }
        public string Nombre_Material { get; set; }

        // Constructor vacío
        public EInventario()
        {
            Cod_Inventario = 0;
            Cod_Sucursal = 0;
            Cod_Material = 0;
            Cantidad = 0;
            Fecha_Ultima_Actualizacion = DateTime.Now;
            Stock_Minimo = 0;
            Estado = true;
            Usuario_Auditoria = string.Empty;
            Fecha_Auditoria = DateTime.Now;
            Nombre_Sucursal = string.Empty;
            Nombre_Material = string.Empty;
        }

        // Constructor con parámetros
        public EInventario(int codInventario, int codSucursal, int codMaterial, int cantidad,
                          DateTime fechaUltimaActualizacion, int stockMinimo, bool estado,
                          string usuarioAuditoria, DateTime fechaAuditoria)
        {
            Cod_Inventario = codInventario;
            Cod_Sucursal = codSucursal;
            Cod_Material = codMaterial;
            Cantidad = cantidad;
            Fecha_Ultima_Actualizacion = fechaUltimaActualizacion;
            Stock_Minimo = stockMinimo;
            Estado = estado;
            Usuario_Auditoria = usuarioAuditoria;
            Fecha_Auditoria = fechaAuditoria;
        }
    }
}

