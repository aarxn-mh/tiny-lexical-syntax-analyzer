using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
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

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string expRegular = txtExpresionRegular.Text;
            if (string.IsNullOrEmpty(expRegular))
            {
                MessageBox.Show("No debe haber Cadena Vacia");
            }
            else
            {
                var convertir = new ConversioPosfija();
                string postfix = convertir.infijaPosfija(expRegular);
                txtPosfija.Text = postfix; 
            }

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
