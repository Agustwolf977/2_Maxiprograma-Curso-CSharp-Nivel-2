using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows.Forms;
using dominio;
using negocio;

namespace winform_app
{
    public partial class frmPokemon : Form
    {
        private List<Pokemon> listaPokemon;

        public frmPokemon()
        {
            InitializeComponent();
        }

        private void frmPokemon_Load(object sender, EventArgs e)
        {
            cargar();
            cbxCampo.Items.Add("Número");
            cbxCampo.Items.Add("Nombre");
            cbxCampo.Items.Add("Descripción");
        }

        private void dgvPokemons_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvPokemons.CurrentRow == null)
            {
                pbxPokemon.Image = null;
                return;
            }

            Pokemon seleccionado = dgvPokemons.CurrentRow.DataBoundItem as Pokemon;

            if (seleccionado != null)
            {
                cargarImagen(seleccionado.UrlImagen);
            }
            else
            {
                pbxPokemon.Image = null;
            }
        }

        private void cargar()
        {
            try
            {
                PokemonNegocio negocio = new PokemonNegocio();
                listaPokemon = negocio.listar();
                dgvPokemons.DataSource = listaPokemon;
                ocultarColumnas();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudieron cargar los Pokémon.\n\n" +
                    "Detalle: " + ex.Message
                );
            }
        }

        private void ocultarColumnas()
        {
            dgvPokemons.Columns["Id"].Visible = false;
            dgvPokemons.Columns["UrlImagen"].Visible = false;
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

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            frmAltaPokemon alta = new frmAltaPokemon();

            if (alta.ShowDialog() == DialogResult.OK)
            {
                cargar();
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (dgvPokemons.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un Pokémon para modificar.");
                return;
            }

            Pokemon seleccionado =
                dgvPokemons.CurrentRow.DataBoundItem as Pokemon;

            if (seleccionado == null)
            {
                MessageBox.Show("Seleccione un Pokémon válido.");
                return;
            }

            frmAltaPokemon modificar = new frmAltaPokemon(seleccionado);

            if (modificar.ShowDialog() == DialogResult.OK)
            {
                cargar();
            }
        }

        private void btnEliminarFisico_Click(object sender, EventArgs e)
        {
            eliminar();
        }

        private void btnEliminarLogico_Click(object sender, EventArgs e)
        {
            eliminar(true);
        }

        private void eliminar(bool logico = false)
        {
            if (dgvPokemons.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un Pokémon para eliminar.");
                return;
            }

            Pokemon seleccionado =
                dgvPokemons.CurrentRow.DataBoundItem as Pokemon;

            if (seleccionado == null)
            {
                MessageBox.Show("Seleccione un Pokémon válido.");
                return;
            }

            PokemonNegocio negocio = new PokemonNegocio();

            try
            {
                DialogResult respuesta = MessageBox.Show(
                    "¿De verdad quieres eliminarlo?",
                    "Eliminando",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (respuesta == DialogResult.Yes)
                {
                    if (logico)
                    {
                        negocio.EliminarLogico(seleccionado.Id);
                    }
                    else
                    {
                        negocio.eliminar(seleccionado.Id);
                    }

                    cargar();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private bool validarFiltro()
        {
            if (cbxCampo.SelectedIndex < 0)
            {
                MessageBox.Show("Por favor, seleccione el campo para filtrar.");
                return true;
            }

            if (cbxCriterio.SelectedIndex < 0)
            {
                MessageBox.Show("Por favor, seleccione el criterio para filtrar.");
                return true;
            }

            if (cbxCampo.SelectedItem.ToString() == "Número")
            {
                if (string.IsNullOrWhiteSpace(txtFiltroAvanzado.Text))
                {
                    MessageBox.Show("Ingrese un valor para el filtro numérico.");
                    return true;
                }

                if (!soloNumeros(txtFiltroAvanzado.Text))
                {
                    MessageBox.Show("Ingrese un número entero no negativo válido.");
                    return true;
                }
            }

            return false;
        }

        private bool soloNumeros(string cadena)
        {
            if (!int.TryParse(cadena, out int numero))
            {
                return false;
            }

            return numero >= 0;
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            PokemonNegocio negocio = new PokemonNegocio();

            try
            {
                if (validarFiltro())
                {
                    return;
                }

                string campo = cbxCampo.SelectedItem.ToString();
                string criterio = cbxCriterio.SelectedItem.ToString();
                string filtro = txtFiltroAvanzado.Text;

                dgvPokemons.DataSource = negocio.filtrar(campo, criterio, filtro);

                ocultarColumnas();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo realizar la búsqueda.\n\n" +
                    "Detalle: " + ex.Message
                );
            }
        }

        private void txbFiltro_TextChanged(object sender, EventArgs e)
        {
            if (listaPokemon == null)
            {
                return;
            }

            List<Pokemon> listaFiltrada;
            string filtro = txbFiltro.Text;

            if (filtro.Length >= 1)
            {
                listaFiltrada = listaPokemon.FindAll(
                    x => x.Nombre.ToUpper().Contains(filtro.ToUpper()) ||
                         x.Tipo.Descripcion.ToUpper().Contains(filtro.ToUpper())
                );
            }
            else
            {
                listaFiltrada = listaPokemon;
            }

            dgvPokemons.DataSource = null;
            dgvPokemons.DataSource = listaFiltrada;
            ocultarColumnas();
        }

        private void cbxCampo_SelectedIndexChanged(object sender, EventArgs e)
        {
            string opcion = cbxCampo.SelectedItem.ToString();
            if(opcion == "Número")
            {
                cbxCriterio.Items.Clear();
                cbxCriterio.Items.Add("Mayor a");
                cbxCriterio.Items.Add("Menor a");
                cbxCriterio.Items.Add("Igual a");
            }
            else
            {
                cbxCriterio.Items.Clear();
                cbxCriterio.Items.Add("Comienza Con");
                cbxCriterio.Items.Add("Termina Con");
                cbxCriterio.Items.Add("Contiene");
            }
        }
    }
}
