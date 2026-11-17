using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Compiladores
{
    public partial class Form1 : Form
    {
        private ConstruccionAFN afnActual;
        private ConstruccionAFD afdActual;
        private AutomataLR0 lr0Actual;

        public Form1()
        {
            InitializeComponent();
            button2.Click += button2_Click;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Escala fija para la ventana 
            this.Width = 1442; 
            this.Height = 770; 
            this.AutoScaleMode = AutoScaleMode.None;

            dataGridView1.Columns.Clear();
            dataGridView1.Rows.Clear();

            dataGridView1.Columns.Add("Edo", "Edo");
            dataGridView1.Columns.Add("", "");
            dataGridView1.Columns.Add("", "");
            dataGridView1.Columns.Add("", "");

            dataGridView1.Rows.Add("0");
            dataGridView1.Rows.Add("1");
            dataGridView1.Rows.Add("2");
            dataGridView1.Rows.Add(":");
            dataGridView1.Rows.Add("n");

            dataGridView2.Columns.Clear();
            dataGridView2.Rows.Clear();

            dataGridView2.Columns.Add("Edo", "Edo");
            dataGridView2.Columns.Add("", "");
            dataGridView2.Columns.Add("", "");
            dataGridView2.Columns.Add("", "");

            dataGridView2.Rows.Add("0");
            dataGridView2.Rows.Add("1");
            dataGridView2.Rows.Add("2");
            dataGridView2.Rows.Add(":");
            dataGridView2.Rows.Add("n");

            dataGridView3.Columns.Add("Lexema", "Lexema");
            dataGridView3.Columns.Add("Token", "Nombre del token");

            dataGridView4.Columns.Add("Edo", "Edo");
            dataGridView4.Columns.Add("", "");
            dataGridView4.Columns.Add("", "");
            dataGridView4.Columns.Add("", "");

            dataGridView4.Rows.Add("I0");
            dataGridView4.Rows.Add("I1");
            dataGridView4.Rows.Add("I2");
            dataGridView4.Rows.Add(":");
            dataGridView4.Rows.Add("In");

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView3.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView4.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        // Convertir expresión regular a posfija
        private void button1_Click(object sender, EventArgs e)
        {
            string expRegular = txtExpresionRegular.Text;

            expRegular = Regex.Replace(expRegular, @"\s+", "");

            if (string.IsNullOrEmpty(expRegular))
            {
                MessageBox.Show(
                    "No debe haber cadena vacía",
                    "Advertencia",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            ConversionPosfija conversion = new ConversionPosfija();
            string posfija = conversion.procesarExpRegular(expRegular);

            txtPosfija.Text = posfija;
        }

        // Construir AFN desde la expresión posfija
        private void button1_Click_1(object sender, EventArgs e)
        {
            afnActual = new ConstruccionAFN();

            if (afnActual.ConstruirDesdePosfija(txtPosfija.Text))
            {
                llenarTablaTransiciones(afnActual);

                numEstados.Text = afnActual.NumeroDeEstados().ToString();
                numTransEp.Text = afnActual.ContarTransicionesEpsilon().ToString();

                // Invalidar el AFD anterior
                afdActual = null;
            }
            else
            {
                MessageBox.Show(
                    "No fue posible construir el AFN",
                    "Advertencia",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        // Llenar tabla del AFN
        private void llenarTablaTransiciones(ConstruccionAFN construccion)
        {
            dataGridView1.Columns.Clear();
            dataGridView1.Rows.Clear();

            List<char> alfabeto = construccion.Transiciones
                .Where(t => t.Simbolo != 'ε')
                .Select(t => t.Simbolo)
                .Distinct()
                .ToList();

            dataGridView1.Columns.Add("Edo", "Edo");

            foreach (char simbolo in alfabeto)
            {
                dataGridView1.Columns.Add(
                    simbolo.ToString(),
                    simbolo.ToString()
                );
            }

            dataGridView1.Columns.Add("epsilon", "ε");

            for (int estado = 0;
                 estado < construccion.NumeroDeEstados();
                 estado++)
            {
                List<string> fila = new List<string>
                {
                    estado.ToString()
                };

                foreach (char simbolo in alfabeto)
                {
                    fila.Add(
                        celdaTransiciones(construccion, estado, simbolo)
                    );
                }

                fila.Add(
                    celdaTransiciones(construccion, estado, 'ε')
                );

                dataGridView1.Rows.Add(fila.ToArray());
            }
        }

        // Obtener destinos de una transición del AFN
        private string celdaTransiciones(
            ConstruccionAFN construccion,
            int estado,
            char simbolo)
        {
            var destinos = construccion.Transiciones
                .Where(t =>
                    t.Origen == estado &&
                    t.Simbolo == simbolo)
                .Select(t => t.Destino.ToString())
                .ToList();

            if (destinos.Count == 0)
            {
                return "∅";
            }

            return "{" + string.Join(",", destinos) + "}";
        }

        // Convertir AFN a AFD
        private void button1_Click_2(object sender, EventArgs e)
        {
            if (afnActual == null)
            {
                MessageBox.Show(
                    "Primero debes construir el AFN",
                    "Advertencia",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            afdActual = new ConstruccionAFD();

            afdActual.ConstruirDesdeAFN(afnActual);

            llenarTablaAFD(afdActual);

            numEdosAFD.Text =
                afdActual.NumeroDeEstados().ToString();
        }

        // Llenar tabla del AFD
        private void llenarTablaAFD(ConstruccionAFD afd)
        {
            dataGridView2.Columns.Clear();
            dataGridView2.Rows.Clear();

            dataGridView2.Columns.Add("Edo", "Edo");

            foreach (char simbolo in afd.Alfabeto)
            {
                dataGridView2.Columns.Add(
                    simbolo.ToString(),
                    simbolo.ToString()
                );
            }

            foreach (EstadoAFD estado in afd.Estados)
            {
                List<string> fila = new List<string>();

                // Los estados se muestran con letras: A, B, C...
                fila.Add(afd.NombreEstado(estado.Id));

                foreach (char simbolo in afd.Alfabeto)
                {
                    TransicionAFD transicion = afd.Transiciones
                        .FirstOrDefault(t =>
                            t.Origen == estado.Id &&
                            t.Simbolo == simbolo
                        );

                    if (transicion != null)
                    {
                        fila.Add(
                            afd.NombreEstado(transicion.Destino)
                        );
                    }
                    else
                    {
                        fila.Add("∅");
                    }
                }

                dataGridView2.Rows.Add(fila.ToArray());
            }
        }

        // Eventos de la interfaz
        private void label5_Click(object sender, EventArgs e)
        {
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
        }

        private void dataGridView2_CellContentClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {
        }

        private void dataGridView1_CellContentClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
        }

        private void numEstados_TextChanged(object sender, EventArgs e)
        {
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void Lexema_Text_TextChanged(object sender, EventArgs e)
        {
        }

        private void label6_Click(object sender, EventArgs e)
        {
        }

        private void val_Lexema_Click(object sender, EventArgs e)
        {
            if (afdActual == null)
            {
                MessageBox.Show(
                    "Primero construir el AFD",
                    "Advertencia",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            string lexema = Lexema_Text.Text;

            validaLexema validador = new validaLexema();

            // Validar el lexema 
            bool resultado = validador.validar(lexema, afdActual);
           
            if (resultado)
            {
                val_Lex.Text = "Sí pertenece al lenguaje de la ER";
                val_Lex.ForeColor = System.Drawing.Color.Green;
            }
            else
            {
                val_Lex.Text = "No pertenece al lenguaje de la ER";
                val_Lex.ForeColor = System.Drawing.Color.Red;
            }
        }

        private void button1_Click_3(object sender, EventArgs e)
        {
            string erId = Regex.Replace(textBox3.Text, @"\s+", "");
            string erNum = Regex.Replace(textBox4.Text, @"\s+", "");
            if (erId == "" || erNum == "")
            {
                MessageBox.Show("Captura las ER de identificador y número", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var analizador = new AnalizadorLexico();
            if (!analizador.Configurar(erId, erNum))
            {
                MessageBox.Show("Alguna ER no es válida", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            dataGridView3.Columns.Clear();
            dataGridView3.Columns.Add("Lexema", "Lexema");
            dataGridView3.Columns.Add("Token", "Nombre del token");
            dataGridView3.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
           
            foreach (TokenLexico t in analizador.Clasificar(textBox2.Text))
            {
                int fila = dataGridView3.Rows.Add(t.Lexema, t.Nombre);
                if (t.EsError)
                    dataGridView3.Rows[fila].DefaultCellStyle.ForeColor = System.Drawing.Color.Red;
                else 
                    dataGridView3.Rows[fila].Cells["Token"].Style.ForeColor = System.Drawing.Color.Green;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            lr0Actual = new AutomataLR0();
            lr0Actual.Construir();

            llenarTablaLR0(lr0Actual);
            mostrarEstadosLR0(lr0Actual);
        }


        private void llenarTablaLR0(AutomataLR0 automata)
        {
            dataGridView4.Columns.Clear();
            dataGridView4.Rows.Clear();

            dataGridView4.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

            dataGridView4.Columns.Add("Edo", "Edo");

            foreach (string simbolo in automata.Simbolos)
            {
                dataGridView4.Columns.Add(simbolo, simbolo);
            }

            for (int i = 0; i < automata.Estados.Count; i++)
            {
                List<string> fila = new List<string>();
                fila.Add("I" + i);

                foreach (string simbolo in automata.Simbolos)
                {
                    int destino;

                    if (automata.Transiciones[i].TryGetValue(simbolo, out destino))
                        fila.Add("I" + destino);
                    else
                        fila.Add(" ");
                }

                dataGridView4.Rows.Add(fila.ToArray());
            }
            dataGridView4.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
        }

        private void mostrarEstadosLR0(AutomataLR0 automata)
        {
            List<string> contenido = new List<string>();

            for (int i = 0; i < automata.Estados.Count; i++)
            {
                List<string> elementos = automata.Estados[i]
                    .OrderBy(e => e.Produccion.Numero)
                    .ThenBy(e => e.Punto)
                    .Select(e => e.ToString())
                    .ToList();

                string estado = "I" + i + " = {\n    " + string.Join(",\n    ", elementos) + "\n}";

                contenido.Add(estado);
            }

            label9.AutoSize = true;
            label9.MaximumSize = new Size(1600, 0);
            label9.Text = string.Join("\n\n", contenido);

            label10.Visible = false;
            label11.Visible = false;
            label12.Visible = false;

            tabPage5.AutoScroll = true;
        }

    }
}