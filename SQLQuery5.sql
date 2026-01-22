USE YapaFoodsDB; 
GO

-- Ahora sí, actualizamos el stock de la hamburguesa
UPDATE Ofertas 
SET CantidadDisponible = 10 
WHERE OfertaID = 2;
GO