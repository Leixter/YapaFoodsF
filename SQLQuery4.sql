USE YapaFoodsDB;
GO

-- 1. Insertamos un usuario con RolID = 2 (Local)
INSERT INTO Usuarios (Nombre, Email, PasswordHash, RolID)
VALUES ('Dueño Delipapas', 'local@udla.edu.ec', 'local123', 2);

-- 2. (Opcional por ahora) Anota el ID de este usuario para luego 
-- vincularlo a su local en tu lógica de programación.
GO