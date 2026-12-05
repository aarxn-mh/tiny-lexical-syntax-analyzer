using System;

namespace Compiladores
{
    partial class Form1
    {
        
        private System.ComponentModel.IContainer components = null;

        
     
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
             
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms


        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox4 = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.dataGridView3 = new System.Windows.Forms.DataGridView();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.val_Lex = new System.Windows.Forms.Label();
            this.tabControl2 = new System.Windows.Forms.TabControl();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.numEstados = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.numTransEp = new System.Windows.Forms.TextBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.label3 = new System.Windows.Forms.Label();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.dataGridView2 = new System.Windows.Forms.DataGridView();
            this.label5 = new System.Windows.Forms.Label();
            this.numEdosAFD = new System.Windows.Forms.TextBox();
            this.val_Lexema = new System.Windows.Forms.Button();
            this.Lexema_Text = new System.Windows.Forms.TextBox();
            this.LExema = new System.Windows.Forms.Label();
            this.ConstAFD = new System.Windows.Forms.Button();
            this.construirAFN = new System.Windows.Forms.Button();
            this.txtPosfija = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btnConvertir = new System.Windows.Forms.Button();
            this.txtExpresionRegular = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.tabPage5 = new System.Windows.Forms.TabPage();
            this.dataGridView5 = new System.Windows.Forms.DataGridView();
            this.label12 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.dataGridView4 = new System.Windows.Forms.DataGridView();
            this.button2 = new System.Windows.Forms.Button();
            this.tabPage6 = new System.Windows.Forms.TabPage();
            this.textBox6 = new System.Windows.Forms.TextBox();
            this.treeView1 = new System.Windows.Forms.TreeView();
            this.button3 = new System.Windows.Forms.Button();
            this.textBox5 = new System.Windows.Forms.TextBox();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.object_eaa30f5a_03a4_4fb4_887a_de5d525fc523 = new System.Windows.Forms.TabControl();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView3)).BeginInit();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabControl2.SuspendLayout();
            this.tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.tabPage4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
            this.tabPage2.SuspendLayout();
            this.tabPage5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView4)).BeginInit();
            this.tabPage6.SuspendLayout();
            this.SuspendLayout();
            // 
            // textBox1
            // 
            this.textBox1.BackColor = System.Drawing.SystemColors.HotTrack;
            this.textBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox1.ForeColor = System.Drawing.Color.White;
            this.textBox1.Location = new System.Drawing.Point(-4, 2);
            this.textBox1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.ReadOnly = true;
            this.textBox1.Size = new System.Drawing.Size(2151, 104);
            this.textBox1.TabIndex = 0;
            this.textBox1.Text = "Fundamentos de compiladores - Los M&M\r\nMercado Rodriguez Ricardo Antonio\r\nMontalv" +
    "o Hernandez Christian Aaron\r\n\r\n\r\n\r\n\r\n";
            this.textBox1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // textBox4
            // 
            this.textBox4.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.textBox4.Location = new System.Drawing.Point(210, 141);
            this.textBox4.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox4.Multiline = true;
            this.textBox4.Name = "textBox4";
            this.textBox4.Size = new System.Drawing.Size(800, 52);
            this.textBox4.TabIndex = 28;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(817, 866);
            this.button1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(195, 48);
            this.button1.TabIndex = 27;
            this.button1.Text = "Clasifica tokens";
            this.button1.TextImageRelation = System.Windows.Forms.TextImageRelation.TextAboveImage;
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click_3);
            // 
            // dataGridView3
            // 
            this.dataGridView3.BackgroundColor = System.Drawing.SystemColors.ControlLightLight;
            this.dataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView3.Location = new System.Drawing.Point(1072, 55);
            this.dataGridView3.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dataGridView3.Name = "dataGridView3";
            this.dataGridView3.RowHeadersWidth = 51;
            this.dataGridView3.RowTemplate.Height = 24;
            this.dataGridView3.Size = new System.Drawing.Size(709, 859);
            this.dataGridView3.TabIndex = 26;
            // 
            // textBox3
            // 
            this.textBox3.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.textBox3.Location = new System.Drawing.Point(210, 55);
            this.textBox3.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox3.Multiline = true;
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(800, 52);
            this.textBox3.TabIndex = 24;
            // 
            // textBox2
            // 
            this.textBox2.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.textBox2.Location = new System.Drawing.Point(40, 295);
            this.textBox2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox2.Multiline = true;
            this.textBox2.Name = "textBox2";
            this.textBox2.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBox2.Size = new System.Drawing.Size(970, 553);
            this.textBox2.TabIndex = 23;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(36, 254);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(309, 25);
            this.label8.TabIndex = 22;
            this.label8.Text = "Programa de lenguaje TINY:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(36, 145);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(97, 25);
            this.label7.TabIndex = 21;
            this.label7.Text = "número:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(37, 71);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(149, 25);
            this.label6.TabIndex = 20;
            this.label6.Text = "identificador:";
            // 
            // tabControl1
            // 
            this.tabControl1.AccessibleDescription = "V";
            this.tabControl1.AccessibleName = "Análisis Léxico y Sintáctico";
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage5);
            this.tabControl1.Controls.Add(this.tabPage6);
            this.tabControl1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabControl1.Location = new System.Drawing.Point(14, 125);
            this.tabControl1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(2115, 962);
            this.tabControl1.TabIndex = 29;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.val_Lex);
            this.tabPage1.Controls.Add(this.tabControl2);
            this.tabPage1.Controls.Add(this.val_Lexema);
            this.tabPage1.Controls.Add(this.Lexema_Text);
            this.tabPage1.Controls.Add(this.LExema);
            this.tabPage1.Controls.Add(this.ConstAFD);
            this.tabPage1.Controls.Add(this.construirAFN);
            this.tabPage1.Controls.Add(this.txtPosfija);
            this.tabPage1.Controls.Add(this.label2);
            this.tabPage1.Controls.Add(this.btnConvertir);
            this.tabPage1.Controls.Add(this.txtExpresionRegular);
            this.tabPage1.Controls.Add(this.label1);
            this.tabPage1.Location = new System.Drawing.Point(4, 34);
            this.tabPage1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tabPage1.Size = new System.Drawing.Size(2107, 924);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Análisis Léxico";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // val_Lex
            // 
            this.val_Lex.AutoSize = true;
            this.val_Lex.ForeColor = System.Drawing.Color.Blue;
            this.val_Lex.Location = new System.Drawing.Point(266, 684);
            this.val_Lex.Name = "val_Lex";
            this.val_Lex.Size = new System.Drawing.Size(442, 25);
            this.val_Lex.TabIndex = 38;
            this.val_Lex.Text = "[Si o No] pertenece al lenguaje de la ER ";
            // 
            // tabControl2
            // 
            this.tabControl2.Controls.Add(this.tabPage3);
            this.tabControl2.Controls.Add(this.tabPage4);
            this.tabControl2.Location = new System.Drawing.Point(938, 38);
            this.tabControl2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tabControl2.Name = "tabControl2";
            this.tabControl2.SelectedIndex = 0;
            this.tabControl2.Size = new System.Drawing.Size(1123, 836);
            this.tabControl2.TabIndex = 30;
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.numEstados);
            this.tabPage3.Controls.Add(this.label4);
            this.tabPage3.Controls.Add(this.numTransEp);
            this.tabPage3.Controls.Add(this.dataGridView1);
            this.tabPage3.Controls.Add(this.label3);
            this.tabPage3.Location = new System.Drawing.Point(4, 34);
            this.tabPage3.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tabPage3.Size = new System.Drawing.Size(1115, 798);
            this.tabPage3.TabIndex = 0;
            this.tabPage3.Text = "AFN";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // numEstados
            // 
            this.numEstados.Location = new System.Drawing.Point(146, 41);
            this.numEstados.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.numEstados.Name = "numEstados";
            this.numEstados.ReadOnly = true;
            this.numEstados.Size = new System.Drawing.Size(48, 31);
            this.numEstados.TabIndex = 35;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(37, 45);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(112, 25);
            this.label4.TabIndex = 34;
            this.label4.Text = "# estados:";
            // 
            // numTransEp
            // 
            this.numTransEp.Location = new System.Drawing.Point(389, 41);
            this.numTransEp.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.numTransEp.Name = "numTransEp";
            this.numTransEp.ReadOnly = true;
            this.numTransEp.Size = new System.Drawing.Size(49, 31);
            this.numTransEp.TabIndex = 33;
            // 
            // dataGridView1
            // 
            this.dataGridView1.BackgroundColor = System.Drawing.SystemColors.ControlLightLight;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(43, 92);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(1025, 661);
            this.dataGridView1.TabIndex = 31;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(224, 45);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(169, 25);
            this.label3.TabIndex = 32;
            this.label3.Text = "# transiciones ε:";
            // 
            // tabPage4
            // 
            this.tabPage4.Controls.Add(this.dataGridView2);
            this.tabPage4.Controls.Add(this.label5);
            this.tabPage4.Controls.Add(this.numEdosAFD);
            this.tabPage4.Location = new System.Drawing.Point(4, 34);
            this.tabPage4.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tabPage4.Size = new System.Drawing.Size(1115, 798);
            this.tabPage4.TabIndex = 1;
            this.tabPage4.Text = "AFD";
            this.tabPage4.UseVisualStyleBackColor = true;
            // 
            // dataGridView2
            // 
            this.dataGridView2.BackgroundColor = System.Drawing.SystemColors.ControlLightLight;
            this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView2.Location = new System.Drawing.Point(42, 90);
            this.dataGridView2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.RowHeadersWidth = 51;
            this.dataGridView2.RowTemplate.Height = 24;
            this.dataGridView2.Size = new System.Drawing.Size(1027, 658);
            this.dataGridView2.TabIndex = 31;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(37, 44);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(112, 25);
            this.label5.TabIndex = 33;
            this.label5.Text = "# estados:";
            // 
            // numEdosAFD
            // 
            this.numEdosAFD.Location = new System.Drawing.Point(150, 40);
            this.numEdosAFD.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.numEdosAFD.Name = "numEdosAFD";
            this.numEdosAFD.ReadOnly = true;
            this.numEdosAFD.Size = new System.Drawing.Size(48, 31);
            this.numEdosAFD.TabIndex = 34;
            // 
            // val_Lexema
            // 
            this.val_Lexema.Location = new System.Drawing.Point(394, 596);
            this.val_Lexema.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.val_Lexema.Name = "val_Lexema";
            this.val_Lexema.Size = new System.Drawing.Size(156, 48);
            this.val_Lexema.TabIndex = 37;
            this.val_Lexema.Text = "Validar";
            this.val_Lexema.UseVisualStyleBackColor = true;
            // 
            // Lexema_Text
            // 
            this.Lexema_Text.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.Lexema_Text.Location = new System.Drawing.Point(33, 519);
            this.Lexema_Text.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Lexema_Text.Multiline = true;
            this.Lexema_Text.Name = "Lexema_Text";
            this.Lexema_Text.Size = new System.Drawing.Size(861, 52);
            this.Lexema_Text.TabIndex = 36;
            // 
            // LExema
            // 
            this.LExema.AutoSize = true;
            this.LExema.Location = new System.Drawing.Point(29, 484);
            this.LExema.Name = "LExema";
            this.LExema.Size = new System.Drawing.Size(101, 25);
            this.LExema.TabIndex = 35;
            this.LExema.Text = "Lexema:";
            // 
            // ConstAFD
            // 
            this.ConstAFD.Location = new System.Drawing.Point(501, 369);
            this.ConstAFD.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.ConstAFD.Name = "ConstAFD";
            this.ConstAFD.Size = new System.Drawing.Size(179, 48);
            this.ConstAFD.TabIndex = 32;
            this.ConstAFD.Text = "Construir AFD";
            this.ConstAFD.TextImageRelation = System.Windows.Forms.TextImageRelation.TextAboveImage;
            this.ConstAFD.UseVisualStyleBackColor = true;
            // 
            // construirAFN
            // 
            this.construirAFN.Location = new System.Drawing.Point(254, 369);
            this.construirAFN.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.construirAFN.Name = "construirAFN";
            this.construirAFN.Size = new System.Drawing.Size(179, 48);
            this.construirAFN.TabIndex = 26;
            this.construirAFN.Text = "Construir AFN";
            this.construirAFN.TextImageRelation = System.Windows.Forms.TextImageRelation.TextAboveImage;
            this.construirAFN.UseVisualStyleBackColor = true;
            // 
            // txtPosfija
            // 
            this.txtPosfija.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtPosfija.Location = new System.Drawing.Point(34, 285);
            this.txtPosfija.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtPosfija.Multiline = true;
            this.txtPosfija.Name = "txtPosfija";
            this.txtPosfija.ReadOnly = true;
            this.txtPosfija.Size = new System.Drawing.Size(860, 56);
            this.txtPosfija.TabIndex = 25;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(29, 245);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(91, 25);
            this.label2.TabIndex = 24;
            this.label2.Text = "Posfija:";
            // 
            // btnConvertir
            // 
            this.btnConvertir.Location = new System.Drawing.Point(342, 152);
            this.btnConvertir.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnConvertir.Name = "btnConvertir";
            this.btnConvertir.Size = new System.Drawing.Size(241, 48);
            this.btnConvertir.TabIndex = 22;
            this.btnConvertir.Text = "Convertir a Posfija";
            this.btnConvertir.TextImageRelation = System.Windows.Forms.TextImageRelation.TextAboveImage;
            this.btnConvertir.UseVisualStyleBackColor = true;
            // 
            // txtExpresionRegular
            // 
            this.txtExpresionRegular.Location = new System.Drawing.Point(33, 72);
            this.txtExpresionRegular.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtExpresionRegular.Multiline = true;
            this.txtExpresionRegular.Name = "txtExpresionRegular";
            this.txtExpresionRegular.Size = new System.Drawing.Size(861, 52);
            this.txtExpresionRegular.TabIndex = 21;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(29, 38);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(205, 25);
            this.label1.TabIndex = 20;
            this.label1.Text = "Expresión regular:";
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.textBox4);
            this.tabPage2.Controls.Add(this.textBox2);
            this.tabPage2.Controls.Add(this.button1);
            this.tabPage2.Controls.Add(this.label7);
            this.tabPage2.Controls.Add(this.label8);
            this.tabPage2.Controls.Add(this.label6);
            this.tabPage2.Controls.Add(this.dataGridView3);
            this.tabPage2.Controls.Add(this.textBox3);
            this.tabPage2.Location = new System.Drawing.Point(4, 34);
            this.tabPage2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tabPage2.Size = new System.Drawing.Size(2107, 924);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Programa TINY";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // tabPage5
            // 
            this.tabPage5.Controls.Add(this.dataGridView5);
            this.tabPage5.Controls.Add(this.label12);
            this.tabPage5.Controls.Add(this.label11);
            this.tabPage5.Controls.Add(this.label10);
            this.tabPage5.Controls.Add(this.label9);
            this.tabPage5.Controls.Add(this.dataGridView4);
            this.tabPage5.Controls.Add(this.button2);
            this.tabPage5.Location = new System.Drawing.Point(4, 34);
            this.tabPage5.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tabPage5.Name = "tabPage5";
            this.tabPage5.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tabPage5.Size = new System.Drawing.Size(2107, 924);
            this.tabPage5.TabIndex = 2;
            this.tabPage5.Text = "Análisis Sintáctico";
            this.tabPage5.UseVisualStyleBackColor = true;
            // 
            // dataGridView5
            // 
            this.dataGridView5.BackgroundColor = System.Drawing.SystemColors.ControlLightLight;
            this.dataGridView5.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView5.Location = new System.Drawing.Point(36, 495);
            this.dataGridView5.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dataGridView5.Name = "dataGridView5";
            this.dataGridView5.RowHeadersWidth = 51;
            this.dataGridView5.RowTemplate.Height = 24;
            this.dataGridView5.Size = new System.Drawing.Size(1100, 396);
            this.dataGridView5.TabIndex = 43;
            this.dataGridView5.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView5_CellContentClick);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.ForeColor = System.Drawing.Color.Black;
            this.label12.Location = new System.Drawing.Point(1231, 276);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(102, 25);
            this.label12.TabIndex = 42;
            this.label12.Text = "In = {....}";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.ForeColor = System.Drawing.Color.Black;
            this.label11.Location = new System.Drawing.Point(1231, 188);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(102, 25);
            this.label11.TabIndex = 41;
            this.label11.Text = "I2 = {....}";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.ForeColor = System.Drawing.Color.Black;
            this.label10.Location = new System.Drawing.Point(1231, 150);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(102, 25);
            this.label10.TabIndex = 40;
            this.label10.Text = "I1 = {....}";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.ForeColor = System.Drawing.Color.Black;
            this.label9.Location = new System.Drawing.Point(1231, 111);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(102, 25);
            this.label9.TabIndex = 39;
            this.label9.Text = "I0 = {....}";
            // 
            // dataGridView4
            // 
            this.dataGridView4.BackgroundColor = System.Drawing.SystemColors.ControlLightLight;
            this.dataGridView4.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView4.Location = new System.Drawing.Point(36, 95);
            this.dataGridView4.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dataGridView4.Name = "dataGridView4";
            this.dataGridView4.RowHeadersWidth = 51;
            this.dataGridView4.RowTemplate.Height = 24;
            this.dataGridView4.Size = new System.Drawing.Size(1100, 379);
            this.dataGridView4.TabIndex = 32;
            this.dataGridView4.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView4_CellContentClick);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(36, 28);
            this.button2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(477, 48);
            this.button2.TabIndex = 23;
            this.button2.Text = "Construir Colección LR(0) Canónica";
            this.button2.TextImageRelation = System.Windows.Forms.TextImageRelation.TextAboveImage;
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // tabPage6
            // 
            this.tabPage6.AutoScroll = true;
            this.tabPage6.Controls.Add(this.textBox6);
            this.tabPage6.Controls.Add(this.treeView1);
            this.tabPage6.Controls.Add(this.button3);
            this.tabPage6.Controls.Add(this.textBox5);
            this.tabPage6.Location = new System.Drawing.Point(4, 34);
            this.tabPage6.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tabPage6.Name = "tabPage6";
            this.tabPage6.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tabPage6.Size = new System.Drawing.Size(2107, 924);
            this.tabPage6.TabIndex = 3;
            this.tabPage6.Tag = "Análisis Léxico y Sintáctico";
            this.tabPage6.Text = "Análisis Léxico-Sintáctico";
            this.tabPage6.UseVisualStyleBackColor = true;
            // 
            // textBox6
            // 
            this.textBox6.BackColor = System.Drawing.Color.White;
            this.textBox6.Location = new System.Drawing.Point(505, 34);
            this.textBox6.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox6.Name = "textBox6";
            this.textBox6.ReadOnly = true;
            this.textBox6.Size = new System.Drawing.Size(455, 31);
            this.textBox6.TabIndex = 3;
            this.textBox6.Text = "Árbol de analisis sintactico resultante";
            this.textBox6.TextChanged += new System.EventHandler(this.textBox6_TextChanged);
            // 
            // treeView1
            // 
            this.treeView1.Location = new System.Drawing.Point(505, 85);
            this.treeView1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.treeView1.Name = "treeView1";
            this.treeView1.Size = new System.Drawing.Size(1376, 754);
            this.treeView1.TabIndex = 2;
            this.treeView1.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.treeView1_AfterSelect);
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(20, 34);
            this.button3.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(425, 50);
            this.button3.TabIndex = 1;
            this.button3.Text = "Análisis Léxico y Sintáctico";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // textBox5
            // 
            this.textBox5.Location = new System.Drawing.Point(20, 109);
            this.textBox5.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox5.Multiline = true;
            this.textBox5.Name = "textBox5";
            this.textBox5.Size = new System.Drawing.Size(425, 730);
            this.textBox5.TabIndex = 0;
            this.textBox5.TextChanged += new System.EventHandler(this.textBox5_TextChanged);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // object_eaa30f5a_03a4_4fb4_887a_de5d525fc523
            // 
            this.object_eaa30f5a_03a4_4fb4_887a_de5d525fc523.AccessibleDescription = "V";
            this.object_eaa30f5a_03a4_4fb4_887a_de5d525fc523.AccessibleName = "Análisis Léxico y Sintáctico";
            this.object_eaa30f5a_03a4_4fb4_887a_de5d525fc523.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.object_eaa30f5a_03a4_4fb4_887a_de5d525fc523.Location = new System.Drawing.Point(14, 125);
            this.object_eaa30f5a_03a4_4fb4_887a_de5d525fc523.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.object_eaa30f5a_03a4_4fb4_887a_de5d525fc523.Name = "object_eaa30f5a_03a4_4fb4_887a_de5d525fc523";
            this.object_eaa30f5a_03a4_4fb4_887a_de5d525fc523.SelectedIndex = 0;
            this.object_eaa30f5a_03a4_4fb4_887a_de5d525fc523.Size = new System.Drawing.Size(2115, 962);
            this.object_eaa30f5a_03a4_4fb4_887a_de5d525fc523.TabIndex = 29;
            this.object_eaa30f5a_03a4_4fb4_887a_de5d525fc523.Visible = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.ClientSize = new System.Drawing.Size(1924, 1055);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.textBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView3)).EndInit();
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tabControl2.ResumeLayout(false);
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.tabPage4.ResumeLayout(false);
            this.tabPage4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            this.tabPage5.ResumeLayout(false);
            this.tabPage5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView4)).EndInit();
            this.tabPage6.ResumeLayout(false);
            this.tabPage6.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.DataGridView dataGridView3;
        private System.Windows.Forms.TextBox textBox4;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Label val_Lex;
        private System.Windows.Forms.Button val_Lexema;
        private System.Windows.Forms.TextBox Lexema_Text;
        private System.Windows.Forms.Label LExema;
        private System.Windows.Forms.Button ConstAFD;
        private System.Windows.Forms.Button construirAFN;
        private System.Windows.Forms.TextBox txtPosfija;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnConvertir;
        private System.Windows.Forms.TextBox txtExpresionRegular;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox numEdosAFD;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DataGridView dataGridView2;
        private System.Windows.Forms.TabControl tabControl2;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.TabPage tabPage4;
        private System.Windows.Forms.TextBox numEstados;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox numTransEp;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TabPage tabPage5;
        private System.Windows.Forms.DataGridView dataGridView4;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.DataGridView dataGridView5;
        private System.Windows.Forms.TabPage tabPage6;
        private System.Windows.Forms.TreeView treeView1;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.TextBox textBox5;
        private System.Windows.Forms.TabControl object_eaa30f5a_03a4_4fb4_887a_de5d525fc523;
        private System.Windows.Forms.TextBox textBox6;
    }
}

