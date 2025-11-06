-- =============================================
-- Script para Generar Documentación del Modelo ER
-- Base de Datos: FerreteriaDB
-- =============================================

USE FerreteriaDB;
GO

-- =============================================
-- 1. LISTAR TODAS LAS TABLAS Y SUS COLUMNAS
-- =============================================
PRINT '=========================================';
PRINT '1. ESTRUCTURA DE TABLAS Y COLUMNAS';
PRINT '=========================================';
PRINT '';

SELECT 
    t.name AS Tabla,
    c.name AS Columna,
    ty.name AS TipoDatos,
    CASE 
        WHEN ty.name IN ('varchar', 'nvarchar', 'char', 'nchar') 
        THEN CAST(c.max_length AS VARCHAR) + ' caracteres'
        WHEN ty.name IN ('decimal', 'numeric')
        THEN CAST(c.precision AS VARCHAR) + ',' + CAST(c.scale AS VARCHAR)
        ELSE 'N/A'
    END AS Detalles,
    CASE WHEN c.is_nullable = 1 THEN 'SI' ELSE 'NO' END AS PermiteNulos,
    CASE WHEN c.is_identity = 1 THEN 'SI' ELSE 'NO' END AS EsIdentity,
    CASE 
        WHEN pk.name IS NOT NULL THEN 'PK'
        WHEN fk.name IS NOT NULL THEN 'FK -> ' + OBJECT_NAME(fkc.referenced_object_id) + '.' + COL_NAME(fkc.referenced_object_id, fkc.referenced_column_id)
        ELSE ''
    END AS Restricciones
FROM 
    sys.tables t
    INNER JOIN sys.columns c ON t.object_id = c.object_id
    INNER JOIN sys.types ty ON c.user_type_id = ty.user_type_id
    LEFT JOIN (
        SELECT 
            kc.parent_object_id,
            kc.parent_column_id,
            k.name
        FROM 
            sys.key_constraints k
            INNER JOIN sys.index_columns kc ON k.parent_object_id = kc.object_id AND k.unique_index_id = kc.index_id
        WHERE 
            k.type = 'PK'
    ) pk ON t.object_id = pk.parent_object_id AND c.column_id = pk.parent_column_id
    LEFT JOIN sys.foreign_key_columns fkc ON c.object_id = fkc.parent_object_id AND c.column_id = fkc.parent_column_id
    LEFT JOIN sys.foreign_keys fk ON fkc.constraint_object_id = fk.object_id
WHERE 
    t.is_ms_shipped = 0
    AND t.name NOT LIKE 'sys%'
ORDER BY 
    t.name, c.column_id;
GO

-- =============================================
-- 2. LISTAR TODAS LAS RELACIONES (FOREIGN KEYS)
-- =============================================
PRINT '';
PRINT '=========================================';
PRINT '2. RELACIONES ENTRE TABLAS (FOREIGN KEYS)';
PRINT '=========================================';
PRINT '';

SELECT 
    fk.name AS NombreFK,
    OBJECT_SCHEMA_NAME(fk.parent_object_id) AS Esquema,
    OBJECT_NAME(fk.parent_object_id) AS TablaOrigen,
    STRING_AGG(COL_NAME(fkc.parent_object_id, fkc.parent_column_id), ', ') AS ColumnasOrigen,
    OBJECT_NAME(fk.referenced_object_id) AS TablaDestino,
    STRING_AGG(COL_NAME(fkc.referenced_object_id, fkc.referenced_column_id), ', ') AS ColumnasDestino,
    CASE 
        WHEN fk.delete_referential_action = 0 THEN 'NO ACTION'
        WHEN fk.delete_referential_action = 1 THEN 'CASCADE'
        WHEN fk.delete_referential_action = 2 THEN 'SET NULL'
        WHEN fk.delete_referential_action = 3 THEN 'SET DEFAULT'
    END AS AccionOnDelete,
    CASE 
        WHEN fk.update_referential_action = 0 THEN 'NO ACTION'
        WHEN fk.update_referential_action = 1 THEN 'CASCADE'
        WHEN fk.update_referential_action = 2 THEN 'SET NULL'
        WHEN fk.update_referential_action = 3 THEN 'SET DEFAULT'
    END AS AccionOnUpdate
FROM 
    sys.foreign_keys fk
    INNER JOIN sys.foreign_key_columns fkc ON fk.object_id = fkc.constraint_object_id
GROUP BY
    fk.name,
    fk.parent_object_id,
    fk.referenced_object_id,
    fk.delete_referential_action,
    fk.update_referential_action
ORDER BY 
    OBJECT_NAME(fk.parent_object_id), fk.name;
GO

-- =============================================
-- 3. LISTAR TODAS LAS PRIMARY KEYS
-- =============================================
PRINT '';
PRINT '=========================================';
PRINT '3. PRIMARY KEYS';
PRINT '=========================================';
PRINT '';

SELECT 
    k.name AS NombrePK,
    OBJECT_SCHEMA_NAME(k.parent_object_id) AS Esquema,
    OBJECT_NAME(k.parent_object_id) AS Tabla,
    STRING_AGG(COL_NAME(kc.object_id, kc.column_id), ', ') AS ColumnasPK
FROM 
    sys.key_constraints k
    INNER JOIN sys.index_columns kc ON k.parent_object_id = kc.object_id AND k.unique_index_id = kc.index_id
WHERE 
    k.type = 'PK'
GROUP BY
    k.name,
    k.parent_object_id
ORDER BY 
    OBJECT_NAME(k.parent_object_id);
GO

-- =============================================
-- 4. LISTAR TODOS LOS ÍNDICES
-- =============================================
PRINT '';
PRINT '=========================================';
PRINT '4. ÍNDICES';
PRINT '=========================================';
PRINT '';

SELECT 
    OBJECT_SCHEMA_NAME(i.object_id) AS Esquema,
    OBJECT_NAME(i.object_id) AS Tabla,
    i.name AS NombreIndice,
    CASE 
        WHEN i.is_unique = 1 THEN 'UNIQUE'
        WHEN i.is_primary_key = 1 THEN 'PRIMARY KEY'
        ELSE 'NON-UNIQUE'
    END AS Tipo,
    STRING_AGG(COL_NAME(ic.object_id, ic.column_id) + 
        CASE WHEN ic.is_descending_key = 1 THEN ' DESC' ELSE ' ASC' END, 
        ', ') AS Columnas
FROM 
    sys.indexes i
    INNER JOIN sys.index_columns ic ON i.object_id = ic.object_id AND i.index_id = ic.index_id
WHERE 
    i.is_ms_shipped = 0
    AND OBJECT_NAME(i.object_id) NOT LIKE 'sys%'
GROUP BY
    i.object_id,
    i.name,
    i.is_unique,
    i.is_primary_key
ORDER BY 
    OBJECT_NAME(i.object_id), i.name;
GO

-- =============================================
-- 5. RESUMEN DE TABLAS Y REGISTROS
-- =============================================
PRINT '';
PRINT '=========================================';
PRINT '5. RESUMEN DE TABLAS';
PRINT '=========================================';
PRINT '';

SELECT 
    t.name AS Tabla,
    (SELECT COUNT(*) FROM sys.columns WHERE object_id = t.object_id) AS NumColumnas,
    (SELECT COUNT(*) FROM sys.foreign_keys WHERE parent_object_id = t.object_id) AS NumFK,
    (SELECT COUNT(*) FROM sys.foreign_keys WHERE referenced_object_id = t.object_id) AS NumReferencias,
    p.rows AS NumRegistros
FROM 
    sys.tables t
    INNER JOIN sys.partitions p ON t.object_id = p.object_id
WHERE 
    t.is_ms_shipped = 0
    AND t.name NOT LIKE 'sys%'
    AND p.index_id IN (0, 1)
ORDER BY 
    t.name;
GO

-- =============================================
-- 6. ESTRUCTURA DE RELACIONES EN FORMATO LEGIBLE
-- =============================================
PRINT '';
PRINT '=========================================';
PRINT '6. DIAGRAMA DE RELACIONES (TEXTO)';
PRINT '=========================================';
PRINT '';

-- Tablas Principales (Sin dependencias)
PRINT 'TABLAS PRINCIPALES (Sin Foreign Keys):';
SELECT DISTINCT OBJECT_NAME(fk.parent_object_id) AS Tabla
FROM sys.foreign_keys fk
WHERE OBJECT_NAME(fk.parent_object_id) NOT IN (
    SELECT DISTINCT OBJECT_NAME(referenced_object_id) 
    FROM sys.foreign_keys
)
ORDER BY Tabla;

PRINT '';
PRINT 'RELACIONES:';
SELECT 
    '[' + OBJECT_NAME(fk.parent_object_id) + ']' + 
    ' --(' + STRING_AGG(COL_NAME(fkc.parent_object_id, fkc.parent_column_id), ', ') + ')--> ' +
    '[' + OBJECT_NAME(fk.referenced_object_id) + ']' AS Relacion
FROM 
    sys.foreign_keys fk
    INNER JOIN sys.foreign_key_columns fkc ON fk.object_id = fkc.constraint_object_id
GROUP BY
    fk.parent_object_id,
    fk.referenced_object_id
ORDER BY 
    OBJECT_NAME(fk.parent_object_id);
GO

PRINT '';
PRINT '=========================================';
PRINT 'Documentación generada exitosamente';
PRINT '=========================================';

