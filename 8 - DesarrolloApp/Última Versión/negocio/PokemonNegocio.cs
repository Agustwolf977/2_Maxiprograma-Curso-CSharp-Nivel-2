using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Data;
using dominio;

namespace negocio
{
    public class PokemonNegocio
    {

        public List<Pokemon> listar()
        {
            List<Pokemon> lista = new List<Pokemon>();
            AccesoDatos datos = new AccesoDatos();

            try
            {
                datos.setearConsulta(
                    "SELECT Numero, Nombre, P.Descripcion, UrlImagen, " +
                    "E.Descripcion AS Tipo, D.Descripcion AS Debilidad, " +
                    "P.IdTipo, P.IdDebilidad, P.Id " +
                    "FROM POKEMONS P, ELEMENTOS E, ELEMENTOS D " +
                    "WHERE E.Id = P.IdTipo " +
                    "AND D.Id = P.IdDebilidad AND P.Activo = 1");

                datos.ejecutarLectura();

                while (datos.Lector.Read())
                {
                    Pokemon aux = new Pokemon();

                    aux.Id = (int)datos.Lector["Id"];
                    aux.Numero = datos.Lector.GetInt32(0);
                    aux.Nombre = (string)datos.Lector["Nombre"];
                    aux.Descripcion = (string)datos.Lector["Descripcion"];

                    if (!(datos.Lector["UrlImagen"] is DBNull))
                    {
                        aux.UrlImagen = (string)datos.Lector["UrlImagen"];
                    }

                    aux.Tipo = new Elemento();
                    aux.Tipo.Id = (int)datos.Lector["IdTipo"];
                    aux.Tipo.Descripcion = (string)datos.Lector["Tipo"];
                    aux.Debilidad = new Elemento();
                    aux.Debilidad.Id = (int)datos.Lector["IdDebilidad"];
                    aux.Debilidad.Descripcion = (string)datos.Lector["Debilidad"];

                    lista.Add(aux);
                }

                return lista;
            }
            finally
            {
                datos.cerrarConexion();
            }
        }


        public void agregar(Pokemon nuevo)
        {
            AccesoDatos datos = new AccesoDatos();

            try
            {
                datos.setearConsulta(
                    "INSERT INTO POKEMONS (Numero, Nombre, Descripcion," +
                    "Activo, IdTipo, IdDebilidad, UrlImagen) VALUES (@numero," +
                    "@nombre, @descripcion, 1, @idTipo, @idDebilidad, @urlImagen)");

                datos.setearParametro("@numero", nuevo.Numero);
                datos.setearParametro("@nombre", nuevo.Nombre);
                datos.setearParametro("@descripcion", nuevo.Descripcion);
                datos.setearParametro("@idTipo", nuevo.Tipo.Id);
                datos.setearParametro("@idDebilidad", nuevo.Debilidad.Id);
                datos.setearParametro("@urlImagen", nuevo.UrlImagen);
                datos.ejecutarAccion();
            }
            catch (Exception ex)
            {
                throw;
            }
            finally
            {
                datos.cerrarConexion();
            }
        }

        public void modificar(Pokemon modificar)
        {
            AccesoDatos datos = new AccesoDatos();

            try
            {
                datos.setearConsulta(
                    "UPDATE POKEMONS SET Numero = @numero, Nombre = @nombre, " +
                    "Descripcion = @descripcion, UrlImagen = @urlImagen, " +
                    "IdTipo = @idTipo, IdDebilidad = @idDebilidad " +
                    "WHERE Id = @Id");

                datos.setearParametro("@numero", modificar.Numero);
                datos.setearParametro("@nombre", modificar.Nombre);
                datos.setearParametro("@descripcion", modificar.Descripcion);
                datos.setearParametro("@idTipo", modificar.Tipo.Id);
                datos.setearParametro("@idDebilidad", modificar.Debilidad.Id);
                datos.setearParametro("@urlImagen", modificar.UrlImagen);
                datos.setearParametro("@Id", modificar.Id);

                datos.ejecutarAccion();
            }
            finally
            {
                datos.cerrarConexion();
            }
        }

        public void eliminar(int id)
        {
            AccesoDatos datos = new AccesoDatos();

            try
            {
                datos.setearConsulta("DELETE FROM POKEMONS WHERE Id = @id");
                datos.setearParametro("@id", id);
                datos.ejecutarAccion();
            }
            finally
            {
                datos.cerrarConexion();
            }
        }

        public void EliminarLogico(int id)
        {
            AccesoDatos datos = new AccesoDatos();

            try
            {
                datos.setearConsulta("UPDATE POKEMONS SET Activo = 0 WHERE Id = @id");
                datos.setearParametro("@id", id);
                datos.ejecutarAccion();
            }
            finally
            {
                datos.cerrarConexion();
            }
        }

        public List<Pokemon> filtrar(string campo, string criterio, string filtro)
        {
            List<Pokemon> lista = new List<Pokemon>();
            AccesoDatos datos = new AccesoDatos();
            try
            {
                string consulta = "SELECT Numero, Nombre, P.Descripcion, UrlImagen, " +
                    "E.Descripcion AS Tipo, D.Descripcion AS Debilidad, " +
                    "P.IdTipo, P.IdDebilidad, P.Id " +
                    "FROM POKEMONS P, ELEMENTOS E, ELEMENTOS D " +
                    "WHERE E.Id = P.IdTipo " +
                    "AND D.Id = P.IdDebilidad AND P.Activo = 1 AND ";

                if (campo == "Número")
                {
                    switch (criterio)
                    {
                        case "Mayor a":
                            consulta += "Numero > @filtro";
                            break;

                        case "Menor a":
                            consulta += "Numero < @filtro";
                            break;

                        default:
                            consulta += "Numero = @filtro";
                            break;
                    }

                    datos.setearParametro("@filtro", int.Parse(filtro));
                }
                else if (campo == "Nombre")
                {
                    consulta += "Nombre LIKE @filtro";

                    switch (criterio)
                    {
                        case "Comienza Con":
                            datos.setearParametro("@filtro", filtro + "%");
                            break;

                        case "Termina Con":
                            datos.setearParametro("@filtro", "%" + filtro);
                            break;

                        default:
                            datos.setearParametro("@filtro", "%" + filtro + "%");
                            break;
                    }
                }
                else
                {
                    consulta += "P.Descripcion LIKE @filtro";

                    switch (criterio)
                    {
                        case "Comienza Con":
                            datos.setearParametro("@filtro", filtro + "%");
                            break;

                        case "Termina Con":
                            datos.setearParametro("@filtro", "%" + filtro);
                            break;

                        default:
                            datos.setearParametro("@filtro", "%" + filtro + "%");
                            break;
                    }
                }

                datos.setearConsulta(consulta);
                datos.ejecutarLectura();

                while (datos.Lector.Read())
                {
                    Pokemon aux = new Pokemon();

                    aux.Id = (int)datos.Lector["Id"];
                    aux.Numero = datos.Lector.GetInt32(0);
                    aux.Nombre = (string)datos.Lector["Nombre"];
                    aux.Descripcion = (string)datos.Lector["Descripcion"];

                    if (!(datos.Lector["UrlImagen"] is DBNull))
                    {
                        aux.UrlImagen = (string)datos.Lector["UrlImagen"];
                    }

                    aux.Tipo = new Elemento();
                    aux.Tipo.Id = (int)datos.Lector["IdTipo"];
                    aux.Tipo.Descripcion = (string)datos.Lector["Tipo"];
                    aux.Debilidad = new Elemento();
                    aux.Debilidad.Id = (int)datos.Lector["IdDebilidad"];
                    aux.Debilidad.Descripcion = (string)datos.Lector["Debilidad"];

                    lista.Add(aux);
                }

                return lista;
            }
            finally
            {
                datos.cerrarConexion();
            }
        }
    }
}
