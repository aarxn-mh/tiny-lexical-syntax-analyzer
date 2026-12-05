using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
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

        private TablaAnalisisLR tablaLRActual;

        private int ultimaColumnaAccion = 4;
        private int primeraColumnaIrA = 5;
        private int ultimaColumnaIrA = 8;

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


            dataGridView5.Rows.Clear();
            dataGridView5.Columns.Clear();

            // Agregar columnas
            dataGridView5.Columns.Add("Edo", "Edo");
            dataGridView5.Columns.Add("a0", "a0");
            dataGridView5.Columns.Add("a1", "a1");
            dataGridView5.Columns.Add("puntos1", "...");
            dataGridView5.Columns.Add("an", "an");

            dataGridView5.Columns.Add("A1", "A1");
            dataGridView5.Columns.Add("A2", "A2");
            dataGridView5.Columns.Add("puntos2", "...");
            dataGridView5.Columns.Add("An", "An");

            // Agregar filas
            dataGridView5.Rows.Add("0");
            dataGridView5.Rows.Add("1");
            dataGridView5.Rows.Add("2");
            dataGridView5.Rows.Add(".");
            dataGridView5.Rows.Add(".");
            dataGridView5.Rows.Add(".");
            dataGridView5.Rows.Add("n");

            // Configuración visual
            dataGridView5.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dataGridView5.RowHeadersVisible = false;
            dataGridView5.AllowUserToAddRows = false;
            dataGridView5.AllowUserToResizeRows = false;
            dataGridView5.AllowUserToOrderColumns = false;
            dataGridView5.ReadOnly = true;

            dataGridView5.BackgroundColor = Color.White;
            dataGridView5.GridColor = Color.Black;
            dataGridView5.BorderStyle = BorderStyle.None;

            dataGridView5.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            dataGridView5.ColumnHeadersHeight = 60;
            dataGridView5.RowTemplate.Height = 45;

            dataGridView5.EnableHeadersVisualStyles = false;

            dataGridView5.ColumnHeadersDefaultCellStyle.BackColor = Color.White;
            dataGridView5.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;

            dataGridView5.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dataGridView5.CellPainting -= DataGridView5_CellPainting;
            dataGridView5.CellPainting += DataGridView5_CellPainting;

            // Evitar que Paint vuelva a dibujar encima de CellPainting.
            dataGridView5.Paint -= DataGridView5_Paint;

            dataGridView5.Scroll -= DataGridView5_ActualizarEncabezado;
            dataGridView5.Scroll += DataGridView5_ActualizarEncabezado;
            dataGridView5.ColumnWidthChanged -= DataGridView5_ActualizarEncabezado;
            dataGridView5.ColumnWidthChanged += DataGridView5_ActualizarEncabezado;
            dataGridView5.SizeChanged -= DataGridView5_ActualizarEncabezado;
            dataGridView5.SizeChanged += DataGridView5_ActualizarEncabezado;
            dataGridView5.ColumnHeadersHeightChanged -= DataGridView5_ActualizarEncabezado;
            dataGridView5.ColumnHeadersHeightChanged += DataGridView5_ActualizarEncabezado;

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

        // Dibujar ambos niveles de encabezado en un solo evento.
        private void DataGridView5_CellPainting(
            object sender,
            DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex != -1 || e.ColumnIndex < 0)
                return;

            Rectangle rect = e.CellBounds;
            Rectangle visible = dataGridView5.GetCellDisplayRectangle(
                e.ColumnIndex, -1, true);

            if (rect.Width <= 0 || rect.Height <= 0 ||
                visible.Width <= 0 || visible.Height <= 0)
                return;

            Graphics g = e.Graphics;
            GraphicsState estado = g.Save();

            try
            {
                // No sobrescribir el recorte original del repintado.
                g.SetClip(e.ClipBounds, CombineMode.Intersect);
                g.SetClip(visible, CombineMode.Intersect);

                Font fuente = e.CellStyle.Font ?? dataGridView5.Font;

                using (Pen pen = new Pen(Color.Black, 1))
                using (StringFormat sf = new StringFormat())
                {
                    sf.Alignment = StringAlignment.Center;
                    sf.LineAlignment = StringAlignment.Center;
                    sf.FormatFlags = StringFormatFlags.NoWrap;
                    sf.Trimming = StringTrimming.EllipsisCharacter;

                    g.FillRectangle(Brushes.White, rect);

                    if (e.ColumnIndex == 0)
                    {
                        g.DrawRectangle(pen, rect.Left, rect.Top,
                            rect.Width - 1, rect.Height - 1);
                        g.DrawString("Edo", fuente, Brushes.Black, rect, sf);
                    }
                    else
                    {
                        int mitad = rect.Top + rect.Height / 2;
                        Rectangle inferior = new Rectangle(rect.Left, mitad,
                            rect.Width, rect.Bottom - mitad);

                        g.DrawRectangle(pen, inferior.Left, inferior.Top,
                            inferior.Width - 1, inferior.Height - 1);

                        g.DrawString(dataGridView5.Columns[e.ColumnIndex].HeaderText,
                            fuente, Brushes.Black, inferior, sf);

                        // Todas las celdas de un grupo comparten el mismo
                        // rectangulo de titulo, pero solo pintan su parte visible.
                        bool esAccion = e.ColumnIndex <= ultimaColumnaAccion;
                        int inicio = esAccion ? 1 : primeraColumnaIrA;
                        int fin = esAccion ? ultimaColumnaAccion : ultimaColumnaIrA;
                        Rectangle grupo = ObtenerRectanguloGrupo(inicio, fin);

                        if (grupo.Width > 0 && grupo.Height > 0)
                        {
                            g.DrawRectangle(pen, grupo.Left, grupo.Top,
                                grupo.Width - 1, grupo.Height - 1);
                            g.DrawString(esAccion ? "ACCIÓN" : "Ir_A",
                                fuente, Brushes.Black, grupo, sf);
                        }
                    }
                }
            }
            finally
            {
                g.Restore(estado);
            }

            e.Handled = true;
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


        // Se conserva por compatibilidad si el Designer lo referencia.
        // Ya no se usa para dibujar: todo el encabezado se pinta en CellPainting.
        private void DataGridView5_Paint(object sender, PaintEventArgs e)
        {
        }

        private Rectangle ObtenerRectanguloGrupo(int inicio, int fin)
        {
            Rectangle grupo = Rectangle.Empty;
            fin = Math.Min(fin, dataGridView5.Columns.Count - 1);

            for (int i = Math.Max(1, inicio); i <= fin; i++)
            {
                if (!dataGridView5.Columns[i].Displayed)
                    continue;

                Rectangle r = dataGridView5.GetCellDisplayRectangle(i, -1, true);

                if (r.Width <= 0 || r.Height <= 0)
                    continue;

                r.Height /= 2;

                grupo = grupo.IsEmpty ? r : Rectangle.Union(grupo, r);
            }

            return grupo;
        }

        // Al cambiar la zona visible, volver a pintar el encabezado completo.
        private void DataGridView5_ActualizarEncabezado(object sender, EventArgs e)
        {
            dataGridView5.Invalidate();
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

            tablaLRActual = new TablaAnalisisLR();
            tablaLRActual.Construir(lr0Actual);

            llenarTablaAnalisisLR(tablaLRActual);

            // Comprobaciones
            if (lr0Actual.Estados.Count != 51)
            {
                MessageBox.Show("La colección LR(0) generó " + lr0Actual.Estados.Count + " estados; se esperaban 51.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (tablaLRActual.TieneConflictos)
            {
                MessageBox.Show("Se encontraron conflictos:\n\n" + string.Join("\n", tablaLRActual.Conflictos), "Conflictos LR", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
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

        private void llenarTablaAnalisisLR(TablaAnalisisLR tabla)
        {
            // Evitar el recalculo de anchos mientras se agregan las columnas.
            dataGridView5.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dataGridView5.Columns.Clear();
            dataGridView5.Rows.Clear();

            dataGridView5.Columns.Add("Edo", "Edo");

            // ACCIÓN
            for (int i = 0; i < tabla.Terminales.Count; i++)
            {
                dataGridView5.Columns.Add("accion_" + i, tabla.Terminales[i]);
            }

            ultimaColumnaAccion = tabla.Terminales.Count;

            // Ir_A
            primeraColumnaIrA = ultimaColumnaAccion + 1;

            for (int i = 0; i < tabla.NoTerminales.Count; i++)
            {
                dataGridView5.Columns.Add("ira_" + i, tabla.NoTerminales[i]);
            }

            ultimaColumnaIrA = primeraColumnaIrA + tabla.NoTerminales.Count - 1;

            // Estados 0 ... 50
            for (int estado = 0; estado < lr0Actual.Estados.Count; estado++)
            {
                List<string> fila = new List<string>();

                fila.Add(estado.ToString());

                foreach (string terminal in tabla.Terminales)
                {
                    string accion = tabla.Accion[estado][terminal];

                    // Error se representa vacío
                    fila.Add(accion == "error" ? "" : accion);
                }

                foreach (string noTerminal in tabla.NoTerminales)
                {
                    int destino;

                    if (tabla.IrA[estado].TryGetValue(noTerminal, out destino))
                    {
                        fila.Add(destino.ToString());
                    }
                    else
                    {
                        fila.Add("");
                    }
                }
                dataGridView5.Rows.Add(fila.ToArray());
            }

            foreach (DataGridViewColumn columna in dataGridView5.Columns)
                columna.SortMode = DataGridViewColumnSortMode.NotSortable;

            dataGridView5.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dataGridView5.Invalidate();
        }
        private void dataGridView5_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView4_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
        {

        }


        private void button3_Click(object sender, EventArgs e)
        {
            textBox5.Clear();
            treeView1.Nodes.Clear();

            // Analisis lrxico (clasificación de tokens)
            string erId = Regex.Replace(textBox3.Text, @"\s+", "");
            string erNum = Regex.Replace(textBox4.Text, @"\s+", "");

            if (erId == "" || erNum == "")
            {
                MessageBox.Show("Captura las ER de identificador y número (pestaña Programa TINY)", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Captura el programa en lenguaje TINY (pestaña Programa TINY)", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            AnalizadorLexico analizador = new AnalizadorLexico();

            if (!analizador.Configurar(erId, erNum))
            {
                MessageBox.Show("Alguna ER no es válida", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            List<TokenLexico> tokens = analizador.Clasificar(textBox2.Text);
            List<TokenLexico> errores = tokens.Where(t => t.EsError).ToList();

            if (errores.Count > 0)
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("ERRORES LÉXICOS ENCONTRADOS: " + errores.Count);
                sb.AppendLine();

                foreach (TokenLexico t in errores)
                    sb.AppendLine("Línea " + t.Linea + ": lexema no válido  \"" + t.Lexema + "\"");

                textBox5.Text = sb.ToString();

                MessageBox.Show("Se encontraron " + errores.Count + " error(es) léxico(s). No se realizará el análisis sintáctico.", "Error léxico", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            textBox5.Text = "Análisis léxico correcto (" + tokens.Count + " tokens, sin errores)." + Environment.NewLine + Environment.NewLine;

            // 2. Análisis sintáctico 
            if (lr0Actual == null || tablaLRActual == null)
            {
                lr0Actual = new AutomataLR0();
                lr0Actual.Construir();

                tablaLRActual = new TablaAnalisisLR();
                tablaLRActual.Construir(lr0Actual);
            }

            if (tablaLRActual.TieneConflictos)
            {
                textBox5.AppendText("La tabla de análisis sintáctico tiene conflictos; no se puede analizar.");
                return;
            }

            string errorSintactico;
            TreeNode raiz = analisisSintacticoLR(tokens, out errorSintactico);

            if (raiz == null)
            {
                textBox5.AppendText("ERROR DE ANÁLISIS SINTÁCTICO" + Environment.NewLine + Environment.NewLine + errorSintactico);
                MessageBox.Show("Ocurrió un error de Análisis Sintáctico:\n\n" + errorSintactico, "Error sintáctico", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            textBox5.AppendText("Análisis sintáctico correcto: el programa fue aceptado.");

            treeView1.BeginUpdate();
            treeView1.Nodes.Add(raiz);
            treeView1.ExpandAll();
            treeView1.EndUpdate();
            treeView1.TopNode = raiz;
        }

        private TreeNode analisisSintacticoLR(List<TokenLexico> tokens, out string error)
        {
            error = null;

            Stack<int> pilaEstados = new Stack<int>();
            Stack<TreeNode> pilaNodos = new Stack<TreeNode>();

            pilaEstados.Push(0);
            int p = 0; // apuntador al token actual

            while (true)
            {
                int s = pilaEstados.Peek();

                // Nombre del token en la gramática
                string a = p < tokens.Count ? tokens[p].Nombre.ToLower() : "$";

                string accion;
                if (!tablaLRActual.Accion[s].TryGetValue(a, out accion))
                    accion = "error";

                if (accion.StartsWith("d"))
                {
                    // Desplazamiento: se apila el estado y una hoja con el terminal
                    int destino = int.Parse(accion.Substring(1));
                    pilaEstados.Push(destino);
                    pilaNodos.Push(new TreeNode(textoTerminal(tokens[p])));
                    p++;
                }
                else if (accion.StartsWith("r"))
                {
                    // Reducción: A -> β  (se sacan |β| elementos y se crea el nodo A con ellos como hijos)
                    int numero = int.Parse(accion.Substring(1));
                    Produccion prod = lr0Actual.Gramatica.Producciones[numero];

                    int n = prod.Derecha.Count;
                    TreeNode[] hijos = new TreeNode[n];

                    for (int k = n - 1; k >= 0; k--)
                    {
                        pilaEstados.Pop();
                        hijos[k] = pilaNodos.Pop();
                    }

                    TreeNode padre = new TreeNode(prod.Izquierda);
                    padre.Nodes.AddRange(hijos);

                    int irA;
                    if (!tablaLRActual.IrA[pilaEstados.Peek()].TryGetValue(prod.Izquierda, out irA))
                    {
                        error = "No existe Ir_A[" + pilaEstados.Peek() + ", " + prod.Izquierda + "].";
                        return null;
                    }

                    pilaEstados.Push(irA);
                    pilaNodos.Push(padre);
                }
                else if (accion == "ac")
                {
                    return pilaNodos.Peek();
                }
                else
                {
                    // Error sintáctico
                    List<string> esperados = tablaLRActual.Terminales
                        .Where(t => tablaLRActual.Accion[s][t] != "error")
                        .ToList();

                    if (p < tokens.Count)
                    {
                        error = "Línea " + tokens[p].Linea + ": token inesperado \"" + tokens[p].Lexema + "\"";
                    }
                    else
                    {
                        int linea = tokens.Count > 0 ? tokens[tokens.Count - 1].Linea : 1;
                        error = "Línea " + linea + ": fin del programa inesperado";
                    }

                    error += Environment.NewLine + "Se esperaba: " + string.Join("  ", esperados);
                    return null;
                }
            }
        }

        // texto de una hoja del árbol: para identificador y número se muestra también el lexema
        private string textoTerminal(TokenLexico token)
        {
            string simbolo = token.Nombre.ToLower();

            if (simbolo == token.Lexema)
                return simbolo;

            return simbolo + " : " + token.Lexema;
        }
    }
}