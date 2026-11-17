using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using dominio;

namespace negocio
{
    public class PokemonNegocio
    {
        public List<Pokemon> listar()
        {
            List<Pokemon> lista = new List<Pokemon>();

            string connectionString =
                "Server=.\\SQLEXPRESS; database=POKEDEX_DB; integrated security=true";

            using (SqlConnection conexion = new SqlConnection(connectionString))
            using (SqlCommand comando = new SqlCommand())
            {
                comando.CommandText =
                    "SELECT Numero, Nombre, P.Descripcion, UrlImagen, " +
                    "E.Descripcion AS Tipo, D.Descripcion AS Debilidad " +
                    "FROM POKEMONS P, ELEMENTOS E, ELEMENTOS D " +
                    "WHERE E.Id = P.IdTipo " +
                    "AND D.Id = P.IdDebilidad";

                comando.CommandType = System.Data.CommandType.Text;
                comando.Connection = conexion;

                conexion.Open();

                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        Pokemon aux = new Pokemon();

                        aux.Numero = lector.GetInt32(0);
                        aux.Nombre = (string)lector["Nombre"];
                        aux.Descripcion = (string)lector["Descripcion"];

                        /*if(!(lector.IsDBNull(lector.GetOrdinal("UrlImagen"))))
                        {
                            aux.UrlImagen = (string)lector["UrlImagen"];
                        }*/

                        if(!(lector["UrlImagen"] is DBNull))
                        {
                            aux.UrlImagen = (string)lector["UrlImagen"];
                        }

                        aux.Tipo = new Elemento();
                        aux.Tipo.Descripcion = (string)lector["Tipo"];

                        aux.Debilidad = new Elemento();
                        aux.Debilidad.Descripcion = (string)lector["Debilidad"];

                        lista.Add(aux);
                    }
                }
            }

            return lista;
        }

        public void agregar(Pokemon nuevo)
        {
            AccesoDatos datos = new AccesoDatos();

            try
            {
                datos.setearConsulta("INSERT INTO POKEMONS (Numero, Nombre, Descripcion, Activo, IdTipo, IdDebilidad, UrlImagen) " +
                    "VALUES (@numero, @nombre, @descripcion, 1, @idTipo, @idDebilidad, @urlImagen)");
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

        }
    }
}
