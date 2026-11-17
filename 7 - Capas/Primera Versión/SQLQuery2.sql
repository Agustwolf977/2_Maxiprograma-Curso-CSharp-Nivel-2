
SELECT Id, Descripcion FROM ELEMENTOS

SELECT * FROM POKEMONS

INSERT INTO POKEMONS (Numero, Nombre, Descripcion, Activo)VALUES(1, '', '', 1)

UPDATE POKEMONS SET IdTipo = 1 , IdDebilidad = 2, UrlImagen = '' WHERE id = 6

UPDATE POKEMONS SET UrlImagen = '' WHERE id = 7

UPDATE POKEMONS SET UrlImagen = null WHERE id = 7
