USE YapaFoodsDB;
GO
-- Desactivamos las restricciones un momento para limpiar todo
DROP TABLE IF EXISTS Ofertas;
DROP TABLE IF EXISTS Usuarios;
DROP TABLE IF EXISTS Locales;
-- Borramos el historial para que no intente buscar 'EstructuraCompleta'
DROP TABLE IF EXISTS [__EFMigrationsHistory];
GO