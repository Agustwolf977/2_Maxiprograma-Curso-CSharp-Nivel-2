using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using dominio;
using negocio;
using System.Configuration;

namespace winform_app
{
    public partial class frmAltaPokemon : Form
    {
        private Pokemon pokemon = null;
        private string rutaImagenLocal = null;


        public frmAltaPokemon()
        {
            InitializeComponent();
        }

        public frmAltaPokemon(Pokemon pokemon)
        {
            InitializeComponent();
            this.pokemon = pokemon;
            Text = "Modificar Pokemon";
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            PokemonNegocio negocio = new PokemonNegocio();

            string imagenCopiada = null;
            bool guardadoEnDB = false;
            bool operacionDBIniciada = false;

            try
            {
                if (validarPokemon())
                {
                    return;
                }

                int numero = int.Parse(txbNumero.Text);

                Pokemon guardar = new Pokemon();

                if (pokemon != null)
                {
                    guardar.Id = pokemon.Id;
                }

                guardar.Numero = numero;
                guardar.Nombre = txbNombre.Text;
                guardar.Descripcion = txbDescripcion.Text;
                guardar.UrlImagen = tbxUrlImagen.Text;
                guardar.Tipo = (Elemento)cbxTipo.SelectedItem;
                guardar.Debilidad = (Elemento)cbxDebilidad.SelectedItem;

                if (rutaImagenLocal != null &&
                    tbxUrlImagen.Text == rutaImagenLocal)
                {
                    imagenCopiada = guardarImagenLocal();
                    guardar.UrlImagen = imagenCopiada;
                }

                operacionDBIniciada = true;

                if (guardar.Id != 0)
                {
                    negocio.modificar(guardar);
                }
                else
                {
                    negocio.agregar(guardar);
                }

                guardadoEnDB = true;

                MessageBox.Show(
                    guardar.Id != 0
                        ? "Modificado exitosamente."
                        : "Agregado exitosamente."
                );

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                string aviso = "";

                if (imagenCopiada != null && !guardadoEnDB)
                {
                    if (!operacionDBIniciada)
                    {
                        try
                        {
                            File.Delete(imagenCopiada);
                        }
                        catch (Exception)
                        {
                            aviso = "\n\nNo se pudo eliminar la copia de la imagen.";
                        }
                    }
                    else
                    {
                        aviso = "\n\nVerifique el registro y la imagen antes de reintentar.";
                    }
                }

                MessageBox.Show(
                    "No se pudo completar la operación.\n\n" +
                    "Detalle: " + ex.Message + aviso
                );
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void frmAltaPokemon_Load(object sender, EventArgs e)
        {
            ElementoNegocio elementoNegocio = new ElementoNegocio();
            try
            {
                cbxTipo.DataSource = elementoNegocio.listar();
                cbxTipo.ValueMember = "Id";
                cbxTipo.DisplayMember = "Descripcion";
                cbxDebilidad.DataSource = elementoNegocio.listar();
                cbxDebilidad.ValueMember = "Id";
                cbxDebilidad.DisplayMember = "Descripcion";

                if (pokemon != null)
                {
                    txbNumero.Text = pokemon.Numero.ToString();
                    txbNombre.Text = pokemon.Nombre;
                    txbDescripcion.Text = pokemon.Descripcion;
                    tbxUrlImagen.Text = pokemon.UrlImagen;
                    cargarImagen(pokemon.UrlImagen);
                    cbxTipo.SelectedValue = pokemon.Tipo.Id;
                    cbxDebilidad.SelectedValue = pokemon.Debilidad.Id;
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.ToString());
            }
        }

        private void tbxUrlImagen_Leave(object sender, EventArgs e)
        {
            cargarImagen(tbxUrlImagen.Text);
        }
        private void cargarImagen(string imagen)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(imagen))
                {
                    pbxPokemon.Image = null;
                    return;
                }

                pbxPokemon.Load(imagen);
            }
            catch (Exception)
            {
                pbxPokemon.Image = null;
            }
        }

        private void btnAgregarImagen_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog archivo = new OpenFileDialog())
            {
                archivo.Filter = "Imágenes|*.jpg;*.jpeg;*.png";

                if (archivo.ShowDialog() == DialogResult.OK)
                {
                    rutaImagenLocal = archivo.FileName;
                    tbxUrlImagen.Text = rutaImagenLocal;
                    cargarImagen(rutaImagenLocal);
                }
            }
        }

        private string guardarImagenLocal()
        {
            string carpeta =
                ConfigurationManager.AppSettings["images-folder"];

            Directory.CreateDirectory(carpeta);

            string nombreArchivo =
                Guid.NewGuid().ToString() +
                Path.GetExtension(rutaImagenLocal);

            string destino = Path.Combine(carpeta, nombreArchivo);

            File.Copy(rutaImagenLocal, destino);

            return destino;
        }

        private bool validarPokemon()
        {
            if (!int.TryParse(txbNumero.Text, out int numero) ||
                numero <= 0)
            {
                MessageBox.Show("Ingresá un número entero mayor a cero.");
                return true;
            }

            if (string.IsNullOrWhiteSpace(txbNombre.Text))
            {
                MessageBox.Show("Ingresá el nombre del Pokémon.");
                return true;
            }

            if (!(cbxTipo.SelectedItem is Elemento))
            {
                MessageBox.Show("Seleccioná el tipo del Pokémon.");
                return true;
            }

            if (!(cbxDebilidad.SelectedItem is Elemento))
            {
                MessageBox.Show("Seleccioná la debilidad del Pokémon.");
                return true;
            }

            return false;
        }
    }
}
