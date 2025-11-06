-- =============================================
-- Script de Base de Datos - Sistema Ferretería
-- SQL Server Azure
-- =============================================

-- Crear Base de Datos
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'FerreteriaDB')
BEGIN
    CREATE DATABASE FerreteriaDB;
END
GO

USE FerreteriaDB;
GO

-- =============================================
-- TABLA: Roles
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Roles]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Roles] (
        [Cod_Rol] INT IDENTITY(1,1) PRIMARY KEY,
        [Nombre_Rol] NVARCHAR(100) NOT NULL,
        [Descripcion] NVARCHAR(255) NULL,
        [Pantalla] NVARCHAR(100) NULL,
        [Tipo_Permiso] NVARCHAR(50) NULL,
        [Estado_Rol] BIT DEFAULT 1,
        [Usuario_Auditoria] NVARCHAR(100) NULL,
        [Fecha_Auditoria] DATETIME DEFAULT GETDATE()
    );
END
GO

-- =============================================
-- TABLA: Sucursales
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Sucursales]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Sucursales] (
        [Cod_Sucursal] INT IDENTITY(1,1) PRIMARY KEY,
        [Nombre_Sucursal] NVARCHAR(100) NOT NULL,
        [Direccion] NVARCHAR(255) NULL,
        [Telefono] NVARCHAR(20) NULL,
        [Correo] NVARCHAR(100) NULL,
        [Codigo_Postal] NVARCHAR(10) NULL,
        [Estado] BIT DEFAULT 1,
        [Usuario_Auditoria] NVARCHAR(100) NULL,
        [Fecha_Auditoria] DATETIME DEFAULT GETDATE()
    );
END
GO

-- =============================================
-- TABLA: Distribuidores
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Distribuidores]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Distribuidores] (
        [Cod_Distribuidor] INT IDENTITY(1,1) PRIMARY KEY,
        [Nombre_Distribuidor] NVARCHAR(100) NOT NULL,
        [Telefono] NVARCHAR(20) NULL,
        [Correo] NVARCHAR(100) NULL,
        [Direccion] NVARCHAR(255) NULL,
        [Estado] BIT DEFAULT 1,
        [Usuario_Auditoria] NVARCHAR(100) NULL,
        [Fecha_Auditoria] DATETIME DEFAULT GETDATE()
    );
END
GO

-- =============================================
-- TABLA: Clientes
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Clientes]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Clientes] (
        [Cod_Cliente] INT IDENTITY(1,1) PRIMARY KEY,
        [Nombres] NVARCHAR(100) NOT NULL,
        [Nit] NVARCHAR(20) NULL,
        [Telefono] NVARCHAR(20) NULL,
        [Direccion] NVARCHAR(255) NULL,
        [Departamento] NVARCHAR(100) NULL,
        [Tipo_Cliente] NVARCHAR(50) NULL,
        [Estado] BIT DEFAULT 1,
        [Usuario_Auditoria] NVARCHAR(100) NULL,
        [Fecha_Auditoria] DATETIME DEFAULT GETDATE()
    );
END
GO

-- =============================================
-- TABLA: Empleados
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Empleados]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Empleados] (
        [Cod_Empleado] INT IDENTITY(1,1) PRIMARY KEY,
        [Nombres] NVARCHAR(100) NOT NULL,
        [Telefono] NVARCHAR(20) NULL,
        [Correo] NVARCHAR(100) NULL,
        [Cargo] NVARCHAR(50) NOT NULL,
        [Salario_Base] DECIMAL(18,2) NOT NULL DEFAULT 0,
        [Fecha_Ingreso] DATE NOT NULL,
        [Estado] BIT DEFAULT 1,
        [Usuario_Auditoria] NVARCHAR(100) NULL,
        [Fecha_Auditoria] DATETIME DEFAULT GETDATE()
    );
END
GO

-- =============================================
-- TABLA: Usuarios
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Usuarios]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Usuarios] (
        [Cod_Usuario] INT IDENTITY(1,1) PRIMARY KEY,
        [Cod_Empleado] INT NOT NULL,
        [Cod_Rol] INT NOT NULL,
        [Nombre_Usuario] NVARCHAR(50) NOT NULL UNIQUE,
        [Clave] NVARCHAR(255) NOT NULL,
        [Estado] BIT DEFAULT 1,
        [Usuario_Auditoria] NVARCHAR(100) NULL,
        [Fecha_Auditoria] DATETIME DEFAULT GETDATE(),
        CONSTRAINT [FK_Usuarios_Empleados] FOREIGN KEY ([Cod_Empleado]) REFERENCES [dbo].[Empleados]([Cod_Empleado]),
        CONSTRAINT [FK_Usuarios_Roles] FOREIGN KEY ([Cod_Rol]) REFERENCES [dbo].[Roles]([Cod_Rol])
    );
END
GO

-- =============================================
-- TABLA: Materiales
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Materiales]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Materiales] (
        [Cod_Material] INT IDENTITY(1,1) PRIMARY KEY,
        [Cod_Distribuidor] INT NOT NULL,
        [Codigo_Barra] NVARCHAR(50) NULL,
        [Nombre] NVARCHAR(100) NOT NULL,
        [Precio] DECIMAL(18,2) NOT NULL DEFAULT 0 CHECK ([Precio] >= 0),
        [Stock] INT NOT NULL DEFAULT 0 CHECK ([Stock] >= 0),
        [Categoria] NVARCHAR(50) NULL,
        [Estado] BIT DEFAULT 1,
        [Usuario_Auditoria] NVARCHAR(100) NULL,
        [Fecha_Auditoria] DATETIME DEFAULT GETDATE(),
        CONSTRAINT [FK_Materiales_Distribuidores] FOREIGN KEY ([Cod_Distribuidor]) REFERENCES [dbo].[Distribuidores]([Cod_Distribuidor])
    );
END
GO

-- =============================================
-- TABLA: Inventarios
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Inventarios]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Inventarios] (
        [Cod_Inventario] INT IDENTITY(1,1) PRIMARY KEY,
        [Cod_Sucursal] INT NOT NULL,
        [Cod_Material] INT NOT NULL,
        [Cantidad] INT NOT NULL DEFAULT 0 CHECK ([Cantidad] >= 0),
        [Fecha_Ultima_Actualizacion] DATETIME NOT NULL DEFAULT GETDATE(),
        [Stock_Minimo] INT NOT NULL DEFAULT 0 CHECK ([Stock_Minimo] >= 0),
        [Estado] BIT DEFAULT 1,
        [Usuario_Auditoria] NVARCHAR(100) NULL,
        [Fecha_Auditoria] DATETIME DEFAULT GETDATE(),
        CONSTRAINT [FK_Inventarios_Sucursales] FOREIGN KEY ([Cod_Sucursal]) REFERENCES [dbo].[Sucursales]([Cod_Sucursal]),
        CONSTRAINT [FK_Inventarios_Materiales] FOREIGN KEY ([Cod_Material]) REFERENCES [dbo].[Materiales]([Cod_Material])
    );
END
GO

-- =============================================
-- TABLA: Ventas
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Ventas]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Ventas] (
        [Cod_Venta] INT IDENTITY(1,1) PRIMARY KEY,
        [Cod_Cliente] INT NOT NULL,
        [Cod_Sucursal] INT NOT NULL,
        [Fecha_Venta] DATETIME NOT NULL DEFAULT GETDATE(),
        [Total_Venta] DECIMAL(18,2) NOT NULL DEFAULT 0,
        [Metodo_Pago] NVARCHAR(50) NULL,
        [Estado] BIT DEFAULT 1,
        [Usuario_Auditoria] NVARCHAR(100) NULL,
        [Fecha_Auditoria] DATETIME DEFAULT GETDATE(),
        CONSTRAINT [FK_Ventas_Clientes] FOREIGN KEY ([Cod_Cliente]) REFERENCES [dbo].[Clientes]([Cod_Cliente]),
        CONSTRAINT [FK_Ventas_Sucursales] FOREIGN KEY ([Cod_Sucursal]) REFERENCES [dbo].[Sucursales]([Cod_Sucursal])
    );
END
GO

-- =============================================
-- TABLA: Detalle_Ventas
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Detalle_Ventas]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Detalle_Ventas] (
        [Cod_Detalle_Venta] INT IDENTITY(1,1) PRIMARY KEY,
        [Cod_Venta] INT NOT NULL,
        [Cod_Material] INT NOT NULL,
        [Cantidad] INT NOT NULL DEFAULT 1,
        [Precio_Unitario] DECIMAL(18,2) NOT NULL,
        [Descuento] DECIMAL(18,2) NOT NULL DEFAULT 0,
        [Impuesto] DECIMAL(18,2) NOT NULL DEFAULT 0,
        [Total] DECIMAL(18,2) NOT NULL,
        [Estado] BIT DEFAULT 1,
        [Usuario_Auditoria] NVARCHAR(100) NULL,
        [Fecha_Auditoria] DATETIME DEFAULT GETDATE(),
        CONSTRAINT [FK_Detalle_Ventas_Ventas] FOREIGN KEY ([Cod_Venta]) REFERENCES [dbo].[Ventas]([Cod_Venta]) ON DELETE CASCADE,
        CONSTRAINT [FK_Detalle_Ventas_Materiales] FOREIGN KEY ([Cod_Material]) REFERENCES [dbo].[Materiales]([Cod_Material])
    );
END
GO

-- =============================================
-- TABLA: Envios
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Envios]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Envios] (
        [Cod_Envio] INT IDENTITY(1,1) PRIMARY KEY,
        [Cod_Venta] INT NOT NULL,
        [Fecha_Envio] DATETIME NOT NULL DEFAULT GETDATE(),
        [Direccion_Envio] NVARCHAR(255) NOT NULL,
        [Vehiculo_Asignado] NVARCHAR(100) NULL,
        [Costo_Envio] DECIMAL(18,2) NOT NULL DEFAULT 0,
        [Estado] NVARCHAR(50) DEFAULT 'Pendiente',
        [Usuario_Auditoria] NVARCHAR(100) NULL,
        [Fecha_Auditoria] DATETIME DEFAULT GETDATE(),
        CONSTRAINT [FK_Envios_Ventas] FOREIGN KEY ([Cod_Venta]) REFERENCES [dbo].[Ventas]([Cod_Venta])
    );
END
GO

-- =============================================
-- TABLA: Detalle_Envios
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Detalle_Envios]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Detalle_Envios] (
        [Cod_Detalle_Envio] INT IDENTITY(1,1) PRIMARY KEY,
        [Cod_Envio] INT NOT NULL,
        [Cod_Material] INT NOT NULL,
        [Cantidad] INT NOT NULL DEFAULT 1,
        [Costo_Unitario] DECIMAL(18,2) NOT NULL,
        [Costo_Total] DECIMAL(18,2) NOT NULL,
        [Estado] BIT DEFAULT 1,
        [Usuario_Auditoria] NVARCHAR(100) NULL,
        [Fecha_Auditoria] DATETIME DEFAULT GETDATE(),
        CONSTRAINT [FK_Detalle_Envios_Envios] FOREIGN KEY ([Cod_Envio]) REFERENCES [dbo].[Envios]([Cod_Envio]) ON DELETE CASCADE,
        CONSTRAINT [FK_Detalle_Envios_Materiales] FOREIGN KEY ([Cod_Material]) REFERENCES [dbo].[Materiales]([Cod_Material])
    );
END
GO

-- =============================================
-- TABLA: Pagos_Clientes
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Pagos_Clientes]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Pagos_Clientes] (
        [Cod_Pago_Cliente] INT IDENTITY(1,1) PRIMARY KEY,
        [Cod_Venta] INT NOT NULL,
        [Fecha] DATETIME NOT NULL DEFAULT GETDATE(),
        [Monto] DECIMAL(18,2) NOT NULL,
        [Metodo_Pago] NVARCHAR(50) NULL,
        [Referencia_Pago] NVARCHAR(100) NULL,
        [Estado] BIT DEFAULT 1,
        [Usuario_Auditoria] NVARCHAR(100) NULL,
        [Fecha_Auditoria] DATETIME DEFAULT GETDATE(),
        CONSTRAINT [FK_Pagos_Clientes_Ventas] FOREIGN KEY ([Cod_Venta]) REFERENCES [dbo].[Ventas]([Cod_Venta])
    );
END
GO

-- =============================================
-- TABLA: Pagos_Distribuidores
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Pagos_Distribuidores]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Pagos_Distribuidores] (
        [Cod_Pago_Distribuidor] INT IDENTITY(1,1) PRIMARY KEY,
        [Cod_Distribuidor] INT NOT NULL,
        [Fecha] DATETIME NOT NULL DEFAULT GETDATE(),
        [Monto] DECIMAL(18,2) NOT NULL,
        [Metodo_Pago] NVARCHAR(50) NULL,
        [Referencia_Pago] NVARCHAR(100) NULL,
        [Estado] BIT DEFAULT 1,
        [Usuario_Auditoria] NVARCHAR(100) NULL,
        [Fecha_Auditoria] DATETIME DEFAULT GETDATE(),
        CONSTRAINT [FK_Pagos_Distribuidores_Distribuidores] FOREIGN KEY ([Cod_Distribuidor]) REFERENCES [dbo].[Distribuidores]([Cod_Distribuidor])
    );
END
GO

-- =============================================
-- TABLA: Pagos_Empleados
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Pagos_Empleados]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Pagos_Empleados] (
        [Cod_Pago_Empleado] INT IDENTITY(1,1) PRIMARY KEY,
        [Cod_Empleado] INT NOT NULL,
        [Año] INT NOT NULL,
        [Mes] INT NOT NULL CHECK ([Mes] >= 1 AND [Mes] <= 12),
        [Fecha] DATETIME NOT NULL DEFAULT GETDATE(),
        [Salario_Base] DECIMAL(18,2) NOT NULL,
        [Horas_Extras] DECIMAL(18,2) NOT NULL DEFAULT 0,
        [Bonos] DECIMAL(18,2) NOT NULL DEFAULT 0,
        [Descuentos] DECIMAL(18,2) NOT NULL DEFAULT 0,
        [Pago_Total] DECIMAL(18,2) NOT NULL,
        [Estado] BIT DEFAULT 1,
        [Usuario_Auditoria] NVARCHAR(100) NULL,
        [Fecha_Auditoria] DATETIME DEFAULT GETDATE(),
        CONSTRAINT [FK_Pagos_Empleados_Empleados] FOREIGN KEY ([Cod_Empleado]) REFERENCES [dbo].[Empleados]([Cod_Empleado]),
        CONSTRAINT [UQ_Pagos_Empleados_Unico] UNIQUE ([Cod_Empleado], [Año], [Mes])
    );
END
GO

-- =============================================
-- ÍNDICES PARA OPTIMIZACIÓN
-- =============================================

-- Índices en tablas principales (eliminar si existen antes de crear)
IF EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Usuarios_NombreUsuario' AND object_id = OBJECT_ID('[dbo].[Usuarios]'))
    DROP INDEX [IX_Usuarios_NombreUsuario] ON [dbo].[Usuarios];
CREATE NONCLUSTERED INDEX [IX_Usuarios_NombreUsuario] ON [dbo].[Usuarios]([Nombre_Usuario]);

IF EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Materiales_CodigoBarra' AND object_id = OBJECT_ID('[dbo].[Materiales]'))
    DROP INDEX [IX_Materiales_CodigoBarra] ON [dbo].[Materiales];
CREATE NONCLUSTERED INDEX [IX_Materiales_CodigoBarra] ON [dbo].[Materiales]([Codigo_Barra]);

IF EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Ventas_FechaVenta' AND object_id = OBJECT_ID('[dbo].[Ventas]'))
    DROP INDEX [IX_Ventas_FechaVenta] ON [dbo].[Ventas];
CREATE NONCLUSTERED INDEX [IX_Ventas_FechaVenta] ON [dbo].[Ventas]([Fecha_Venta]);

IF EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Ventas_CodCliente' AND object_id = OBJECT_ID('[dbo].[Ventas]'))
    DROP INDEX [IX_Ventas_CodCliente] ON [dbo].[Ventas];
CREATE NONCLUSTERED INDEX [IX_Ventas_CodCliente] ON [dbo].[Ventas]([Cod_Cliente]);

IF EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Inventarios_CodSucursal' AND object_id = OBJECT_ID('[dbo].[Inventarios]'))
    DROP INDEX [IX_Inventarios_CodSucursal] ON [dbo].[Inventarios];
CREATE NONCLUSTERED INDEX [IX_Inventarios_CodSucursal] ON [dbo].[Inventarios]([Cod_Sucursal]);

IF EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Inventarios_CodMaterial' AND object_id = OBJECT_ID('[dbo].[Inventarios]'))
    DROP INDEX [IX_Inventarios_CodMaterial] ON [dbo].[Inventarios];
CREATE NONCLUSTERED INDEX [IX_Inventarios_CodMaterial] ON [dbo].[Inventarios]([Cod_Material]);

IF EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Detalle_Ventas_CodVenta' AND object_id = OBJECT_ID('[dbo].[Detalle_Ventas]'))
    DROP INDEX [IX_Detalle_Ventas_CodVenta] ON [dbo].[Detalle_Ventas];
CREATE NONCLUSTERED INDEX [IX_Detalle_Ventas_CodVenta] ON [dbo].[Detalle_Ventas]([Cod_Venta]);
GO

-- =============================================
-- TRIGGERS PARA AUDITORÍA AUTOMÁTICA
-- =============================================

-- Trigger para actualizar Fecha_Auditoria en Roles
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[TR_Roles_Auditoria]') AND type = 'TR')
    DROP TRIGGER [dbo].[TR_Roles_Auditoria];
GO

CREATE TRIGGER [TR_Roles_Auditoria] ON [dbo].[Roles]
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE [dbo].[Roles]
    SET [Fecha_Auditoria] = GETDATE()
    WHERE [Cod_Rol] IN (SELECT [Cod_Rol] FROM inserted);
END
GO

-- Trigger similar para otras tablas (se puede crear uno genérico o individual)
-- Por simplicidad, se crean triggers básicos para las tablas principales

-- =============================================
-- STORED PROCEDURES
-- =============================================

-- SP para calcular Total_Venta automáticamente
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SP_CalcularTotalVenta]') AND type = 'P')
    DROP PROCEDURE [dbo].[SP_CalcularTotalVenta];
GO

CREATE PROCEDURE [dbo].[SP_CalcularTotalVenta]
    @Cod_Venta INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE [dbo].[Ventas]
    SET [Total_Venta] = (
        SELECT SUM([Total])
        FROM [dbo].[Detalle_Ventas]
        WHERE [Cod_Venta] = @Cod_Venta AND [Estado] = 1
    )
    WHERE [Cod_Venta] = @Cod_Venta;
END
GO

-- =============================================
-- DATOS DE PRUEBA
-- =============================================

-- Limpiar datos de prueba existentes (en orden inverso a dependencias)
DELETE FROM [dbo].[Detalle_Envios];
DELETE FROM [dbo].[Envios];
DELETE FROM [dbo].[Detalle_Ventas];
DELETE FROM [dbo].[Pagos_Clientes];
DELETE FROM [dbo].[Pagos_Distribuidores];
DELETE FROM [dbo].[Pagos_Empleados];
DELETE FROM [dbo].[Ventas];
DELETE FROM [dbo].[Inventarios];
DELETE FROM [dbo].[Materiales];
DELETE FROM [dbo].[Usuarios];
DELETE FROM [dbo].[Empleados];
DELETE FROM [dbo].[Clientes];
DELETE FROM [dbo].[Distribuidores];
DELETE FROM [dbo].[Sucursales];
DELETE FROM [dbo].[Roles];
-- Reiniciar contadores de identidad
DBCC CHECKIDENT ('[dbo].[Detalle_Envios]', RESEED, 0);
DBCC CHECKIDENT ('[dbo].[Envios]', RESEED, 0);
DBCC CHECKIDENT ('[dbo].[Detalle_Ventas]', RESEED, 0);
DBCC CHECKIDENT ('[dbo].[Pagos_Clientes]', RESEED, 0);
DBCC CHECKIDENT ('[dbo].[Pagos_Distribuidores]', RESEED, 0);
DBCC CHECKIDENT ('[dbo].[Pagos_Empleados]', RESEED, 0);
DBCC CHECKIDENT ('[dbo].[Ventas]', RESEED, 0);
DBCC CHECKIDENT ('[dbo].[Inventarios]', RESEED, 0);
DBCC CHECKIDENT ('[dbo].[Materiales]', RESEED, 0);
DBCC CHECKIDENT ('[dbo].[Usuarios]', RESEED, 0);
DBCC CHECKIDENT ('[dbo].[Empleados]', RESEED, 0);
DBCC CHECKIDENT ('[dbo].[Clientes]', RESEED, 0);
DBCC CHECKIDENT ('[dbo].[Distribuidores]', RESEED, 0);
DBCC CHECKIDENT ('[dbo].[Sucursales]', RESEED, 0);
DBCC CHECKIDENT ('[dbo].[Roles]', RESEED, 0);
GO

-- Insertar Roles
INSERT INTO [dbo].[Roles] ([Nombre_Rol], [Descripcion], [Pantalla], [Tipo_Permiso], [Estado_Rol], [Usuario_Auditoria])
VALUES
('Administrador', 'Acceso total al sistema', 'Todas', 'Completo', 1, 'Sistema'),
('Vendedor', 'Gestión de ventas y clientes', 'Ventas, Clientes', 'Lectura/Escritura', 1, 'Sistema'),
('Inventarista', 'Gestión de inventarios', 'Inventarios, Materiales', 'Lectura/Escritura', 1, 'Sistema'),
('Gerente', 'Acceso a reportes y administración', 'Reportes, Administración', 'Lectura', 1, 'Sistema'),
('Cajero', 'Procesamiento de pagos', 'Pagos', 'Lectura/Escritura', 1, 'Sistema');

-- Insertar Sucursales
INSERT INTO [dbo].[Sucursales] ([Nombre_Sucursal], [Direccion], [Telefono], [Correo], [Codigo_Postal], [Estado], [Usuario_Auditoria])
VALUES
('Sucursal Central', 'Av. Principal 123', '2222-1234', 'central@ferreteria.com', '01001', 1, 'Sistema'),
('Sucursal Norte', 'Boulevard Norte 456', '2222-5678', 'norte@ferreteria.com', '01002', 1, 'Sistema'),
('Sucursal Sur', 'Calle Sur 789', '2222-9012', 'sur@ferreteria.com', '01003', 1, 'Sistema'),
('Sucursal Este', 'Avenida Este 321', '2222-3456', 'este@ferreteria.com', '01004', 1, 'Sistema'),
('Sucursal Oeste', 'Carretera Oeste 654', '2222-7890', 'oeste@ferreteria.com', '01005', 1, 'Sistema');

-- Insertar Distribuidores
INSERT INTO [dbo].[Distribuidores] ([Nombre_Distribuidor], [Telefono], [Correo], [Direccion], [Estado], [Usuario_Auditoria])
VALUES
('Distribuidora ABC', '3333-1111', 'abc@distribuidora.com', 'Zona Industrial 1', 1, 'Sistema'),
('Materiales XYZ', '3333-2222', 'xyz@materiales.com', 'Zona Industrial 2', 1, 'Sistema'),
('Suministros 123', '3333-3333', 'suministros@123.com', 'Zona Industrial 3', 1, 'Sistema'),
('Ferretería Mayorista', '3333-4444', 'mayorista@ferre.com', 'Zona Industrial 4', 1, 'Sistema'),
('Distribuidora Global', '3333-5555', 'global@dist.com', 'Zona Industrial 5', 1, 'Sistema');

-- Insertar Clientes
INSERT INTO [dbo].[Clientes] ([Nombres], [Nit], [Telefono], [Direccion], [Departamento], [Tipo_Cliente], [Estado], [Usuario_Auditoria])
VALUES
('Juan Pérez', '12345678-9', '4444-1111', 'Colonia Centro', 'Guatemala', 'Regular', 1, 'Sistema'),
('María González', '23456789-0', '4444-2222', 'Zona 10', 'Guatemala', 'VIP', 1, 'Sistema'),
('Carlos Rodríguez', '34567890-1', '4444-3333', 'Zona 15', 'Guatemala', 'Regular', 1, 'Sistema'),
('Ana Martínez', '45678901-2', '4444-4444', 'Mixco', 'Guatemala', 'VIP', 1, 'Sistema'),
('Luis Hernández', '56789012-3', '4444-5555', 'Villa Nueva', 'Guatemala', 'Regular', 1, 'Sistema');

-- Insertar Empleados
INSERT INTO [dbo].[Empleados] ([Nombres], [Telefono], [Correo], [Cargo], [Salario_Base], [Fecha_Ingreso], [Estado], [Usuario_Auditoria])
VALUES
('Pedro Sánchez', '5555-1111', 'pedro@ferreteria.com', 'Gerente', 15000.00, '2020-01-15', 1, 'Sistema'),
('Laura Morales', '5555-2222', 'laura@ferreteria.com', 'Vendedor', 8000.00, '2021-03-20', 1, 'Sistema'),
('Roberto Díaz', '5555-3333', 'roberto@ferreteria.com', 'Inventarista', 7500.00, '2021-06-10', 1, 'Sistema'),
('Sofía Ramírez', '5555-4444', 'sofia@ferreteria.com', 'Cajero', 7000.00, '2022-01-05', 1, 'Sistema'),
('Miguel Torres', '5555-5555', 'miguel@ferreteria.com', 'Vendedor', 8000.00, '2022-05-15', 1, 'Sistema');

-- Insertar Usuarios (Clave: admin123 en MD5 sería necesario usar hash en la aplicación)
INSERT INTO [dbo].[Usuarios] ([Cod_Empleado], [Cod_Rol], [Nombre_Usuario], [Clave], [Estado], [Usuario_Auditoria])
VALUES
(1, 1, 'admin', 'admin123', 1, 'Sistema'), -- Admin
(2, 2, 'laura', 'laura123', 1, 'Sistema'), -- Vendedor
(3, 3, 'roberto', 'roberto123', 1, 'Sistema'), -- Inventarista
(4, 5, 'sofia', 'sofia123', 1, 'Sistema'), -- Cajero
(5, 2, 'miguel', 'miguel123', 1, 'Sistema'); -- Vendedor

-- Insertar Materiales
INSERT INTO [dbo].[Materiales] ([Cod_Distribuidor], [Codigo_Barra], [Nombre], [Precio], [Stock], [Categoria], [Estado], [Usuario_Auditoria])
VALUES
(1, 'MAT001', 'Martillo 16oz', 150.00, 50, 'Herramientas', 1, 'Sistema'),
(1, 'MAT002', 'Destornillador Phillips', 25.00, 100, 'Herramientas', 1, 'Sistema'),
(2, 'MAT003', 'Pintura Blanca 1L', 85.00, 75, 'Pinturas', 1, 'Sistema'),
(2, 'MAT004', 'Brocha 4 pulgadas', 35.00, 60, 'Pinturas', 1, 'Sistema'),
(3, 'MAT005', 'Cemento 50kg', 180.00, 40, 'Construcción', 1, 'Sistema');

-- Insertar Inventarios
INSERT INTO [dbo].[Inventarios] ([Cod_Sucursal], [Cod_Material], [Cantidad], [Fecha_Ultima_Actualizacion], [Stock_Minimo], [Estado], [Usuario_Auditoria])
VALUES
(1, 1, 20, GETDATE(), 5, 1, 'Sistema'),
(1, 2, 40, GETDATE(), 10, 1, 'Sistema'),
(1, 3, 30, GETDATE(), 8, 1, 'Sistema'),
(2, 1, 15, GETDATE(), 5, 1, 'Sistema'),
(2, 2, 35, GETDATE(), 10, 1, 'Sistema');

-- Insertar Ventas
INSERT INTO [dbo].[Ventas] ([Cod_Cliente], [Cod_Sucursal], [Fecha_Venta], [Total_Venta], [Metodo_Pago], [Estado], [Usuario_Auditoria])
VALUES
(1, 1, GETDATE(), 0, 'Efectivo', 1, 'Sistema'),
(2, 1, DATEADD(DAY, -1, GETDATE()), 0, 'Tarjeta', 1, 'Sistema'),
(3, 2, DATEADD(DAY, -2, GETDATE()), 0, 'Efectivo', 1, 'Sistema'),
(4, 1, DATEADD(DAY, -3, GETDATE()), 0, 'Transferencia', 1, 'Sistema'),
(5, 2, DATEADD(DAY, -4, GETDATE()), 0, 'Efectivo', 1, 'Sistema');

-- Insertar Detalle_Ventas
INSERT INTO [dbo].[Detalle_Ventas] ([Cod_Venta], [Cod_Material], [Cantidad], [Precio_Unitario], [Descuento], [Impuesto], [Total], [Estado], [Usuario_Auditoria])
VALUES
(1, 1, 2, 150.00, 0, 36.00, 336.00, 1, 'Sistema'),
(1, 2, 5, 25.00, 6.25, 15.00, 133.75, 1, 'Sistema'),
(2, 3, 3, 85.00, 12.75, 30.60, 272.85, 1, 'Sistema'),
(3, 1, 1, 150.00, 0, 18.00, 168.00, 1, 'Sistema'),
(4, 5, 2, 180.00, 18.00, 43.20, 385.20, 1, 'Sistema');

-- Actualizar Total_Venta en Ventas
UPDATE [dbo].[Ventas] SET [Total_Venta] = 469.75 WHERE [Cod_Venta] = 1;
UPDATE [dbo].[Ventas] SET [Total_Venta] = 272.85 WHERE [Cod_Venta] = 2;
UPDATE [dbo].[Ventas] SET [Total_Venta] = 168.00 WHERE [Cod_Venta] = 3;
UPDATE [dbo].[Ventas] SET [Total_Venta] = 385.20 WHERE [Cod_Venta] = 4;
UPDATE [dbo].[Ventas] SET [Total_Venta] = 0 WHERE [Cod_Venta] = 5;

-- Insertar Envíos
INSERT INTO [dbo].[Envios] ([Cod_Venta], [Fecha_Envio], [Direccion_Envio], [Vehiculo_Asignado], [Costo_Envio], [Estado], [Usuario_Auditoria])
VALUES
(1, GETDATE(), 'Colonia Centro', 'Camioneta-001', 50.00, 'En Tránsito', 'Sistema'),
(2, DATEADD(DAY, -1, GETDATE()), 'Zona 10', 'Camioneta-002', 75.00, 'Entregado', 'Sistema'),
(3, DATEADD(DAY, -2, GETDATE()), 'Zona 15', 'Camioneta-001', 60.00, 'Entregado', 'Sistema'),
(4, GETDATE(), 'Mixco', 'Camioneta-003', 80.00, 'Pendiente', 'Sistema'),
(5, DATEADD(DAY, -3, GETDATE()), 'Villa Nueva', 'Camioneta-002', 90.00, 'Entregado', 'Sistema');

-- Insertar Detalle_Envios
INSERT INTO [dbo].[Detalle_Envios] ([Cod_Envio], [Cod_Material], [Cantidad], [Costo_Unitario], [Costo_Total], [Estado], [Usuario_Auditoria])
VALUES
(1, 1, 2, 5.00, 10.00, 1, 'Sistema'),
(1, 2, 5, 2.00, 10.00, 1, 'Sistema'),
(2, 3, 3, 8.00, 24.00, 1, 'Sistema'),
(3, 1, 1, 5.00, 5.00, 1, 'Sistema'),
(4, 5, 2, 10.00, 20.00, 1, 'Sistema');

-- Insertar Pagos_Clientes
INSERT INTO [dbo].[Pagos_Clientes] ([Cod_Venta], [Fecha], [Monto], [Metodo_Pago], [Referencia_Pago], [Estado], [Usuario_Auditoria])
VALUES
(1, GETDATE(), 469.75, 'Efectivo', 'REC-001', 1, 'Sistema'),
(2, DATEADD(DAY, -1, GETDATE()), 272.85, 'Tarjeta', 'TAR-002', 1, 'Sistema'),
(3, DATEADD(DAY, -2, GETDATE()), 168.00, 'Efectivo', 'REC-003', 1, 'Sistema'),
(4, DATEADD(DAY, -3, GETDATE()), 385.20, 'Transferencia', 'TRF-004', 1, 'Sistema'),
(5, DATEADD(DAY, -4, GETDATE()), 0, 'Efectivo', 'REC-005', 1, 'Sistema');

-- Insertar Pagos_Distribuidores
INSERT INTO [dbo].[Pagos_Distribuidores] ([Cod_Distribuidor], [Fecha], [Monto], [Metodo_Pago], [Referencia_Pago], [Estado], [Usuario_Auditoria])
VALUES
(1, GETDATE(), 5000.00, 'Transferencia', 'TRF-DIST-001', 1, 'Sistema'),
(2, DATEADD(DAY, -1, GETDATE()), 3000.00, 'Cheque', 'CHQ-DIST-002', 1, 'Sistema'),
(3, DATEADD(DAY, -2, GETDATE()), 2500.00, 'Transferencia', 'TRF-DIST-003', 1, 'Sistema'),
(4, DATEADD(DAY, -3, GETDATE()), 4000.00, 'Efectivo', 'EFE-DIST-004', 1, 'Sistema'),
(5, DATEADD(DAY, -4, GETDATE()), 3500.00, 'Transferencia', 'TRF-DIST-005', 1, 'Sistema');

-- Insertar Pagos_Empleados
INSERT INTO [dbo].[Pagos_Empleados] ([Cod_Empleado], [Año], [Mes], [Fecha], [Salario_Base], [Horas_Extras], [Bonos], [Descuentos], [Pago_Total], [Estado], [Usuario_Auditoria])
VALUES
(1, 2024, 1, '2024-01-31', 15000.00, 0, 2000.00, 500.00, 16500.00, 1, 'Sistema'),
(2, 2024, 1, '2024-01-31', 8000.00, 150.00, 500.00, 0, 8650.00, 1, 'Sistema'),
(3, 2024, 1, '2024-01-31', 7500.00, 0, 300.00, 200.00, 7600.00, 1, 'Sistema'),
(4, 2024, 1, '2024-01-31', 7000.00, 225.00, 0, 0, 7225.00, 1, 'Sistema'),
(5, 2024, 1, '2024-01-31', 8000.00, 300.00, 800.00, 150.00, 8950.00, 1, 'Sistema');

PRINT 'Script de base de datos ejecutado correctamente.';
GO

