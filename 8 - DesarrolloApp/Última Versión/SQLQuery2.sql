
-- Consultas de lectura

SELECT Id, Descripcion FROM ELEMENTOS

SELECT * FROM POKEMONS


-- Consultas de práctica (comentadas para evitar ejecuciones accidentales)

-- INSERT INTO POKEMONS (Numero, Nombre, Descripcion, Activo)
-- VALUES (1, '', '', 1)

-- UPDATE POKEMONS SET IdTipo = 1, IdDebilidad = 2, UrlImagen = '' WHERE Id = 6

-- UPDATE POKEMONS SET UrlImagen = '' WHERE Id = 7

-- UPDATE POKEMONS SET UrlImagen = NULL WHERE Id = 7

SELECT Numero, Nombre, P.Descripcion, UrlImagen,
E.Descripcion AS Tipo, D.Descripcion AS Debilidad,
P.IdTipo, P.IdDebilidad
FROM POKEMONS P, ELEMENTOS E, ELEMENTOS D
WHERE E.Id = P.IdTipo AND D.Id = P.IdDebilidad

-- UNIDAD 8 - DESARROLLO APP

-- Listar Pokémon activos
SELECT * FROM POKEMONS
WHERE Activo = 1

-- Listar Pokémon eliminados lógicamente
SELECT * FROM POKEMONS
WHERE Activo = 0

-- Consultar las rutas de las imágenes
SELECT Id, Nombre, UrlImagen
FROM POKEMONS

-- Filtro numérico
SELECT * FROM POKEMONS
WHERE Activo = 1 AND Numero > 25

-- Filtro textual: comienza con
SELECT * FROM POKEMONS
WHERE Activo = 1 AND Nombre LIKE 'P%'

-- Filtro textual: termina con
SELECT * FROM POKEMONS
WHERE Activo = 1 AND Nombre LIKE '%chu'

-- Filtro textual: contiene
SELECT * FROM POKEMONS
WHERE Activo = 1 AND Nombre LIKE '%ika%'


-- OPERACIONES DE PRÁCTICA
-- Comentadas para evitar ejecuciones accidentales

-- Modificación
-- UPDATE POKEMONS SET Nombre = 'Nuevo nombre' WHERE Id = 1

-- Eliminación lógica
-- UPDATE POKEMONS SET Activo = 0 WHERE Id = 1

-- Restauración de un Pokémon eliminado lógicamente
-- UPDATE POKEMONS SET Activo = 1 WHERE Id = 1

-- Eliminación física
-- DELETE FROM POKEMONS WHERE Id = 1
