using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using QRCoder;
using System.Drawing;

namespace Validador_Carnet
{
    public partial class Form1 : Form
    {
        public string carneM = string.Empty;
        List<Historial> historial = new List<Historial>();

        public Form1()
        {
            InitializeComponent();


            btnNavAgregar.Click += (s, e) =>
            {
                tabControl1.SelectedIndex = 0;
                HighlightButton(btnNavAgregar);
            };
            btnNavListado.Click += (s, e) =>
            {
                tabControl1.SelectedIndex = 1;
                HighlightButton(btnNavListado);
            };
            Clear.Click += (s, e) =>
            {
                Nombre.Text = string.Empty;
                No.Text = string.Empty;
                Novalido.Visible = false;
            };

            HighlightButton(btnNavAgregar); // Initial state
            ActualizarGrid();
        }

        private void HighlightButton(Button activeBtn)
        {
            btnNavAgregar.BackColor = Color.FromArgb(0, 64, 0);
            btnNavListado.BackColor = Color.FromArgb(0, 64, 0);
            activeBtn.BackColor = Color.FromArgb(0, 100, 0);
        }


        private void ActualizarGrid()
        {
            historial.Clear();

            if (File.Exists("Historial.txt"))
            {

                using (StreamReader reader = new StreamReader("Historial.txt"))
                {
                    string linea;
                    while ((linea = reader.ReadLine()) != null)
                    {
                        string[] datosSeparados = linea.Split(',');

                        if (datosSeparados.Length == 2)
                        {
                            Historial hi = new Historial();
                            hi.Nombre = datosSeparados[0];
                            hi.Carnet = datosSeparados[1];

                            historial.Add(hi);
                        }
                    }
                }


                dataGridView1.DataSource = null;
                dataGridView1.DataSource = historial;
            }
        }


        public void Guardar(string texto)
        {

            using (StreamWriter writer = new StreamWriter("Historial.txt", true))
            {
                writer.WriteLine(texto);
            }
        }

        public void correcto()
        {
            if (string.IsNullOrEmpty(No.Text))
            {
                Novalido.Visible = true;
                Novalido.Text = "Debe rellenar este espacio.";
                No.Text = string.Empty;
                return;
            }

            if (No.Text.Length != 9)
            {
                Novalido.Visible = true;
                Novalido.Text = $"Número de carné no valido. Debe contener 9 dígitos.";
                No.Text = string.Empty;
                return;
            }

            if (!No.Text.All(char.IsDigit))
            {
                Novalido.Visible = true;
                Novalido.Text = $"El carné solo debe contener números.";
                No.Text = string.Empty;
                return;
            }

            int AnioC = int.Parse(No.Text.Substring(0, 4));
            int AnioC_Max = DateTime.Now.Year + 1;

            if (AnioC > AnioC_Max || AnioC < 1950)
            {
                Novalido.Visible = true;
                Novalido.Text = $"Carné no valido por el año.";
                No.Text = string.Empty;
                No.Focus();
                return;
            }

            Novalido.Visible = false;
            calculo();
        }

        public void calculo()
        {
            string num = No.Text;
            int[] numint = new int[num.Length];
            int[] vectorC = { 1, 2, 1, 2, 1, 2, 1, 2, 1 };
            int suma = 0;
            int d = 0;

            for (int i = 0; i < num.Length; i++)
            {
                numint[i] = int.Parse(num[i].ToString());
            }

            for (int i = 0; i < num.Length; i++)
            {
                suma = suma + numint[i] * vectorC[i];
            }


            d = 10 - (suma % 10) % 10;
            string nuevoCarnet = No.Text + d.ToString();

            MessageBox.Show($"El dígito verificador es: " + d + "\n\nEl nuevo Carné es: " + nuevoCarnet);


            string datosParaArchivo = $"{Nombre.Text},{nuevoCarnet}";
            Guardar(datosParaArchivo);
            ActualizarGrid();
        }

        private void Generar_Click(object sender, EventArgs e)
        {

            correcto();
        }


        private void NoCarne_TextChanged(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void tabPage1_Click(object sender, EventArgs e) { }
        private void pictureBox1_Click(object sender, EventArgs e) { }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void button1_Click(object sender, EventArgs e) { }

        private void btnNavListado_Click(object sender, EventArgs e)
        {

        }
    }
}
