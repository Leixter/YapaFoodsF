USE YapaFoodsDB;
GO

-- 1. Este bloque busca y elimina TODAS las llaves foráneas de la base de datos de un solo golpe
DECLARE @sql NVARCHAR(MAX) = N'';
SELECT @sql += 'ALTER TABLE ' + QUOTENAME(OBJECT_SCHEMA_NAME(parent_object_id))
    + '.' + QUOTENAME(OBJECT_NAME(parent_object_id)) 
    + ' DROP CONSTRAINT ' + QUOTENAME(name) + ';'
FROM sys.foreign_keys;

EXEC sp_executesql @sql;
GO

-- 2. Ahora que ya no hay "candados", borramos todas las tablas involucradas
DROP TABLE IF EXISTS Ofertas;
DROP TABLE IF EXISTS Usuarios;
DROP TABLE IF EXISTS Locales;
DROP TABLE IF EXISTS [__EFMigrationsHistory];
GO