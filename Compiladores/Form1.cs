using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace Compiladores
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dataGridView1.Columns.Clear();

            dataGridView1.Columns.Add("Edo", "Edo");
            dataGridView1.Columns.Add("", "");
            dataGridView1.Columns.Add("", "");
            dataGridView1.Columns.Add("", "");

            dataGridView1.Rows.Add("0");
            dataGridView1.Rows.Add("1");
            dataGridView1.Rows.Add("2");
            dataGridView1.Rows.Add(":");
            dataGridView1.Rows.Add("n");

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string expRegular = txtExpresionRegular.Text;

            // Eliminamos los espacios en blanco si es que llega a tener la ER
            expRegular = Regex.Replace(expRegular, @"\s+", "");

            if (string.IsNullOrEmpty(expRegular))
            {
                MessageBox.Show("No debe haber cadena vacia", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                ConversionPosfija conversion = new ConversionPosfija();
                string posfija = conversion.procesarExpRegular(expRegular);
                txtPosfija.Text = posfija; 
            }

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
