-- =============================================
-- Stored Procedures para Reportes SSRS
-- =============================================

USE FerreteriaDB;
GO

-- =============================================
-- REPORTE OPERATIVO: Control de Ventas
-- Parámetros: @FechaInicio, @FechaFin, @CodSucursal
-- =============================================
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SP_Reporte_ControlVentas]') AND type in (N'P', N'PC'))
    DROP PROCEDURE [dbo].[SP_Reporte_ControlVentas]
GO

CREATE PROCEDURE [dbo].[SP_Reporte_ControlVentas]
    @FechaInicio DATETIME,
    @FechaFin DATETIME,
    @CodSucursal INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        v.Cod_Venta,
        v.Fecha_Venta,
        c.Nombres AS Nombre_Cliente,
        c.Nit,
        s.Nombre_Sucursal,
        v.Total_Venta,
        v.Metodo_Pago,
        v.Estado
    FROM Ventas v
    INNER JOIN Clientes c ON v.Cod_Cliente = c.Cod_Cliente
    INNER JOIN Sucursales s ON v.Cod_Sucursal = s.Cod_Sucursal
    WHERE v.Fecha_Venta BETWEEN @FechaInicio AND @FechaFin
        AND (@CodSucursal IS NULL OR v.Cod_Sucursal = @CodSucursal)
        AND v.Estado = 1
    ORDER BY v.Fecha_Venta DESC;
END
GO

-- =============================================
-- REPORTE OPERATIVO: Control de Envíos
-- Parámetros: @FechaInicio, @FechaFin, @Estado
-- =============================================
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SP_Reporte_ControlEnvios]') AND type in (N'P', N'PC'))
    DROP PROCEDURE [dbo].[SP_Reporte_ControlEnvios]
GO

CREATE PROCEDURE [dbo].[SP_Reporte_ControlEnvios]
    @FechaInicio DATETIME,
    @FechaFin DATETIME,
    @Estado NVARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        e.Cod_Envio,
        e.Fecha_Envio,
        v.Cod_Venta,
        c.Nombres AS Nombre_Cliente,
        e.Direccion_Envio,
        e.Vehiculo_Asignado,
        e.Costo_Envio,
        e.Estado
    FROM Envios e
    INNER JOIN Ventas v ON e.Cod_Venta = v.Cod_Venta
    INNER JOIN Clientes c ON v.Cod_Cliente = c.Cod_Cliente
    WHERE e.Fecha_Envio BETWEEN @FechaInicio AND @FechaFin
        AND (@Estado IS NULL OR e.Estado = @Estado)
    ORDER BY e.Fecha_Envio DESC;
END
GO

-- =============================================
-- REPORTE OPERATIVO: Control de Inventario
-- Parámetros: @CodSucursal, @Categoria, @StockMinimo
-- =============================================
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SP_Reporte_ControlInventario]') AND type in (N'P', N'PC'))
    DROP PROCEDURE [dbo].[SP_Reporte_ControlInventario]
GO

CREATE PROCEDURE [dbo].[SP_Reporte_ControlInventario]
    @CodSucursal INT = NULL,
    @Categoria NVARCHAR(50) = NULL,
    @StockMinimo INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        i.Cod_Inventario,
        s.Nombre_Sucursal,
        m.Nombre AS Nombre_Material,
        m.Categoria,
        i.Cantidad,
        i.Stock_Minimo,
        (i.Cantidad - i.Stock_Minimo) AS Diferencia,
        CASE 
            WHEN i.Cantidad <= i.Stock_Minimo THEN 'STOCK BAJO'
            ELSE 'OK'
        END AS Estado_Stock,
        i.Fecha_Ultima_Actualizacion
    FROM Inventarios i
    INNER JOIN Sucursales s ON i.Cod_Sucursal = s.Cod_Sucursal
    INNER JOIN Materiales m ON i.Cod_Material = m.Cod_Material
    WHERE (@CodSucursal IS NULL OR i.Cod_Sucursal = @CodSucursal)
        AND (@Categoria IS NULL OR m.Categoria = @Categoria)
        AND (@StockMinimo IS NULL OR i.Cantidad <= @StockMinimo)
        AND i.Estado = 1
    ORDER BY s.Nombre_Sucursal, m.Nombre;
END
GO

-- =============================================
-- REPORTE GERENCIAL: Dashboard Ventas
-- Parámetros: @Periodo (meses), @CodSucursal, @TipoCliente
-- =============================================
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SP_Reporte_DashboardVentas]') AND type in (N'P', N'PC'))
    DROP PROCEDURE [dbo].[SP_Reporte_DashboardVentas]
GO

CREATE PROCEDURE [dbo].[SP_Reporte_DashboardVentas]
    @Periodo INT = 1, -- Meses hacia atrás
    @CodSucursal INT = NULL,
    @TipoCliente NVARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @FechaInicio DATETIME = DATEADD(MONTH, -@Periodo, GETDATE());
    DECLARE @FechaFin DATETIME = GETDATE();
    
    -- Resumen general
    SELECT 
        COUNT(*) AS Total_Ventas,
        SUM(v.Total_Venta) AS Total_Monto,
        AVG(v.Total_Venta) AS Promedio_Venta,
        MIN(v.Total_Venta) AS Venta_Minima,
        MAX(v.Total_Venta) AS Venta_Maxima
    FROM Ventas v
    INNER JOIN Clientes c ON v.Cod_Cliente = c.Cod_Cliente
    WHERE v.Fecha_Venta BETWEEN @FechaInicio AND @FechaFin
        AND (@CodSucursal IS NULL OR v.Cod_Sucursal = @CodSucursal)
        AND (@TipoCliente IS NULL OR c.Tipo_Cliente = @TipoCliente)
        AND v.Estado = 1;
    
    -- Ventas por día
    SELECT 
        CAST(v.Fecha_Venta AS DATE) AS Fecha,
        COUNT(*) AS Cantidad_Ventas,
        SUM(v.Total_Venta) AS Total_Dia
    FROM Ventas v
    INNER JOIN Clientes c ON v.Cod_Cliente = c.Cod_Cliente
    WHERE v.Fecha_Venta BETWEEN @FechaInicio AND @FechaFin
        AND (@CodSucursal IS NULL OR v.Cod_Sucursal = @CodSucursal)
        AND (@TipoCliente IS NULL OR c.Tipo_Cliente = @TipoCliente)
        AND v.Estado = 1
    GROUP BY CAST(v.Fecha_Venta AS DATE)
    ORDER BY Fecha DESC;
    
    -- Ventas por sucursal
    SELECT 
        s.Nombre_Sucursal,
        COUNT(*) AS Cantidad_Ventas,
        SUM(v.Total_Venta) AS Total_Sucursal
    FROM Ventas v
    INNER JOIN Sucursales s ON v.Cod_Sucursal = s.Cod_Sucursal
    INNER JOIN Clientes c ON v.Cod_Cliente = c.Cod_Cliente
    WHERE v.Fecha_Venta BETWEEN @FechaInicio AND @FechaFin
        AND (@CodSucursal IS NULL OR v.Cod_Sucursal = @CodSucursal)
        AND (@TipoCliente IS NULL OR c.Tipo_Cliente = @TipoCliente)
        AND v.Estado = 1
    GROUP BY s.Nombre_Sucursal
    ORDER BY Total_Sucursal DESC;
    
    -- Top 5 clientes
    SELECT TOP 5
        c.Nombres,
        c.Tipo_Cliente,
        COUNT(*) AS Cantidad_Ventas,
        SUM(v.Total_Venta) AS Total_Cliente
    FROM Ventas v
    INNER JOIN Clientes c ON v.Cod_Cliente = c.Cod_Cliente
    WHERE v.Fecha_Venta BETWEEN @FechaInicio AND @FechaFin
        AND (@CodSucursal IS NULL OR v.Cod_Sucursal = @CodSucursal)
        AND (@TipoCliente IS NULL OR c.Tipo_Cliente = @TipoCliente)
        AND v.Estado = 1
    GROUP BY c.Nombres, c.Tipo_Cliente
    ORDER BY Total_Cliente DESC;
END
GO

-- =============================================
-- REPORTE GERENCIAL: Dashboard Envíos
-- Parámetros: @Periodo, @Estado, @Vehiculo
-- =============================================
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SP_Reporte_DashboardEnvios]') AND type in (N'P', N'PC'))
    DROP PROCEDURE [dbo].[SP_Reporte_DashboardEnvios]
GO

CREATE PROCEDURE [dbo].[SP_Reporte_DashboardEnvios]
    @Periodo INT = 1,
    @Estado NVARCHAR(50) = NULL,
    @Vehiculo NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @FechaInicio DATETIME = DATEADD(MONTH, -@Periodo, GETDATE());
    DECLARE @FechaFin DATETIME = GETDATE();
    
    -- Resumen general
    SELECT 
        COUNT(*) AS Total_Envios,
        SUM(e.Costo_Envio) AS Total_Costos,
        AVG(e.Costo_Envio) AS Promedio_Costo,
        COUNT(CASE WHEN e.Estado = 'Pendiente' THEN 1 END) AS Envios_Pendientes,
        COUNT(CASE WHEN e.Estado = 'En Tránsito' THEN 1 END) AS Envios_EnTransito,
        COUNT(CASE WHEN e.Estado = 'Entregado' THEN 1 END) AS Envios_Entregados
    FROM Envios e
    WHERE e.Fecha_Envio BETWEEN @FechaInicio AND @FechaFin
        AND (@Estado IS NULL OR e.Estado = @Estado)
        AND (@Vehiculo IS NULL OR e.Vehiculo_Asignado = @Vehiculo);
    
    -- Envíos por estado
    SELECT 
        e.Estado,
        COUNT(*) AS Cantidad,
        SUM(e.Costo_Envio) AS Total_Costo
    FROM Envios e
    WHERE e.Fecha_Envio BETWEEN @FechaInicio AND @FechaFin
        AND (@Vehiculo IS NULL OR e.Vehiculo_Asignado = @Vehiculo)
    GROUP BY e.Estado
    ORDER BY Cantidad DESC;
    
    -- Envíos por vehículo
    SELECT 
        e.Vehiculo_Asignado,
        COUNT(*) AS Cantidad_Envios,
        SUM(e.Costo_Envio) AS Total_Costo
    FROM Envios e
    WHERE e.Fecha_Envio BETWEEN @FechaInicio AND @FechaFin
        AND (@Estado IS NULL OR e.Estado = @Estado)
        AND e.Vehiculo_Asignado IS NOT NULL
    GROUP BY e.Vehiculo_Asignado
    ORDER BY Cantidad_Envios DESC;
END
GO

-- =============================================
-- REPORTE GERENCIAL: Dashboard Inventario
-- Parámetros: @CodSucursal, @Categoria, @Umbral
-- =============================================
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SP_Reporte_DashboardInventario]') AND type in (N'P', N'PC'))
    DROP PROCEDURE [dbo].[SP_Reporte_DashboardInventario]
GO

CREATE PROCEDURE [dbo].[SP_Reporte_DashboardInventario]
    @CodSucursal INT = NULL,
    @Categoria NVARCHAR(50) = NULL,
    @Umbral INT = 10 -- Porcentaje sobre stock mínimo
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Resumen general
    SELECT 
        COUNT(*) AS Total_Materiales,
        COUNT(CASE WHEN i.Cantidad <= i.Stock_Minimo THEN 1 END) AS Materiales_StockBajo,
        COUNT(CASE WHEN i.Cantidad <= (i.Stock_Minimo * (1 + @Umbral / 100.0)) THEN 1 END) AS Materiales_Alerta,
        SUM(i.Cantidad * m.Precio) AS Valor_Total_Inventario
    FROM Inventarios i
    INNER JOIN Materiales m ON i.Cod_Material = m.Cod_Material
    WHERE (@CodSucursal IS NULL OR i.Cod_Sucursal = @CodSucursal)
        AND (@Categoria IS NULL OR m.Categoria = @Categoria)
        AND i.Estado = 1;
    
    -- Materiales con stock bajo
    SELECT 
        s.Nombre_Sucursal,
        m.Nombre AS Nombre_Material,
        m.Categoria,
        i.Cantidad,
        i.Stock_Minimo,
        (i.Stock_Minimo - i.Cantidad) AS Faltante,
        i.Fecha_Ultima_Actualizacion
    FROM Inventarios i
    INNER JOIN Sucursales s ON i.Cod_Sucursal = s.Cod_Sucursal
    INNER JOIN Materiales m ON i.Cod_Material = m.Cod_Material
    WHERE i.Cantidad <= i.Stock_Minimo
        AND (@CodSucursal IS NULL OR i.Cod_Sucursal = @CodSucursal)
        AND (@Categoria IS NULL OR m.Categoria = @Categoria)
        AND i.Estado = 1
    ORDER BY Faltante DESC;
    
    -- Inventario por categoría
    SELECT 
        m.Categoria,
        COUNT(*) AS Cantidad_Materiales,
        SUM(i.Cantidad) AS Total_Stock,
        AVG(i.Cantidad) AS Promedio_Stock
    FROM Inventarios i
    INNER JOIN Materiales m ON i.Cod_Material = m.Cod_Material
    WHERE (@CodSucursal IS NULL OR i.Cod_Sucursal = @CodSucursal)
        AND (@Categoria IS NULL OR m.Categoria = @Categoria)
        AND i.Estado = 1
    GROUP BY m.Categoria
    ORDER BY Total_Stock DESC;
END
GO

PRINT 'Stored Procedures de reportes creados correctamente.';
GO

