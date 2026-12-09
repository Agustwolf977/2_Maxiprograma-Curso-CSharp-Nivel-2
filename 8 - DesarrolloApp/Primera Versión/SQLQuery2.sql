
-- Consultas de lectura

SELECT Id, Descripcion FROM ELEMENTOS

SELECT * FROM POKEMONS


-- Consultas de práctica (comentadas para evitar ejecuciones accidentales)

-- INSERT INTO POKEMONS (Numero, Nombre, Descripcion, Activo)
-- VALUES (1, '', '', 1)

-- UPDATE POKEMONS SET IdTipo = 1, IdDebilidad = 2, UrlImagen = '' WHERE Id = 6

-- UPDATE POKEMONS SET UrlImagen = '' WHERE Id = 7

-- UPDATE POKEMONS SET UrlImagen = NULL WHERE Id = 7

SELECT Numero, Nombre, P.Descripcion, UrlImagen, E.Descripcion AS Tipo, D.Descripcion AS Debilidad, P.IdTipo, P.IdDebilidad
FROM POKEMONS P, ELEMENTOS E, ELEMENTOS D
WHERE E.Id = P.IdTipo AND D.Id = P.IdDebilidad
