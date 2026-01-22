USE YapaFoodsDB;
GO

-- Insertamos a Francisco como Administrador (RolID: 1)
INSERT INTO Usuarios (Nombre, Email, PasswordHash, RolID)
VALUES ('Francisco Mejia', 'f.mejia@udla.edu.ec', 'admin123', 1); 
GO