using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace GestionIndexadaApp
{
    public partial class Form1 : Form
    {
        // El Diccionario mantiene el índice ordenado en memoria
        SortedDictionary<string, string> indice = new SortedDictionary<string, string>();
        string rutaArchivo = "maestro_datos.dat";

        public Form1() { InitializeComponent(); }

        private void Form1_Load(object sender, EventArgs e) { CargarDesdeDisco(); }

        private void CargarDesdeDisco()
        {
            indice.Clear();
            if (File.Exists(rutaArchivo))
            {
                var lineas = File.ReadAllLines(rutaArchivo);
                foreach (var l in lineas)
                {
                    var partes = l.Split('|');
                    if (partes.Length >= 2) indice[partes[0]] = partes[1];
                }
            }
            ActualizarLista();
        }

        private void GuardarEnDisco()
        {
            // Escribe de forma secuencial ordenada por clave
            var lineas = indice.Select(x => $"{x.Key}|{x.Value}");
            File.WriteAllLines(rutaArchivo, lineas);
        }

        private void ActualizarLista()
        {
            lstIndice.Items.Clear();
            foreach (var clave in indice.Keys) lstIndice.Items.Add(clave);
        }

        private void lstIndice_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstIndice.SelectedItem != null)
            {
                string clave = lstIndice.SelectedItem.ToString();
                txtClave.Text = clave;
                txtContenido.Text = indice[clave];
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtClave.Text)) return;
            
            if (indice.ContainsKey(txtClave.Text)) {
                MessageBox.Show("Esa clave ya existe. Usa 'Guardar Cambios' para actualizar.");
                return;
            }

            indice.Add(txtClave.Text, txtContenido.Text);
            GuardarEnDisco();
            ActualizarLista();
            MessageBox.Show("Registro indexado agregado.");
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (lstIndice.SelectedItem == null) {
                MessageBox.Show("Selecciona una clave de la lista.");
                return;
            }

            string claveVieja = lstIndice.SelectedItem.ToString();
            string claveNueva = txtClave.Text;

            if (claveVieja != claveNueva) {
                string contenido = indice[claveVieja];
                indice.Remove(claveVieja);
                indice[claveNueva] = contenido;
                GuardarEnDisco();
                ActualizarLista();
                MessageBox.Show("Índice actualizado.");
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (indice.ContainsKey(txtClave.Text)) {
                indice[txtClave.Text] = txtContenido.Text;
                GuardarEnDisco();
                MessageBox.Show("Contenido actualizado para la clave: " + txtClave.Text);
            }
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            if (indice.Remove(txtClave.Text)) {
                GuardarEnDisco();
                ActualizarLista();
                txtClave.Clear();
                txtContenido.Clear();
                MessageBox.Show("Registro eliminado.");
            }
        }

        private void btnCopiar_Click(object sender, EventArgs e)
        {
            string nuevaClave = txtClave.Text + "_copia";
            if (!indice.ContainsKey(nuevaClave)) {
                indice.Add(nuevaClave, txtContenido.Text);
                GuardarEnDisco();
                ActualizarLista();
                MessageBox.Show("Copia creada con nueva clave.");
            }
        }
    }
}