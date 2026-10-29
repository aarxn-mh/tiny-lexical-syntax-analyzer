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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.textBox4 = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.dataGridView3 = new System.Windows.Forms.DataGridView();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.val_Lex = new System.Windows.Forms.Label();
            this.val_Lexema = new System.Windows.Forms.Button();
            this.Lexema_Text = new System.Windows.Forms.TextBox();
            this.LExema = new System.Windows.Forms.Label();
            this.numEdosAFD = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.dataGridView2 = new System.Windows.Forms.DataGridView();
            this.ConstAFD = new System.Windows.Forms.Button();
            this.numEstados = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.numTransEp = new System.Windows.Forms.TextBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.label3 = new System.Windows.Forms.Label();
            this.construirAFN = new System.Windows.Forms.Button();
            this.txtPosfija = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btnConvertir = new System.Windows.Forms.Button();
            this.txtExpresionRegular = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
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
            this.textBox1.Size = new System.Drawing.Size(2093, 104);
            this.textBox1.TabIndex = 0;
            this.textBox1.Text = "Fundamentos de compiladores - Los M&M\r\nMercado Rodriguez Ricardo Antonio\r\nMontalv" +
    "o Hernandez Christian Aaron\r\n\r\n\r\n\r\n\r\n";
            this.textBox1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.groupBox1.Controls.Add(this.textBox4);
            this.groupBox1.Controls.Add(this.button1);
            this.groupBox1.Controls.Add(this.dataGridView3);
            this.groupBox1.Controls.Add(this.textBox3);
            this.groupBox1.Controls.Add(this.textBox2);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.val_Lex);
            this.groupBox1.Controls.Add(this.val_Lexema);
            this.groupBox1.Controls.Add(this.Lexema_Text);
            this.groupBox1.Controls.Add(this.LExema);
            this.groupBox1.Controls.Add(this.numEdosAFD);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.dataGridView2);
            this.groupBox1.Controls.Add(this.ConstAFD);
            this.groupBox1.Controls.Add(this.numEstados);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.numTransEp);
            this.groupBox1.Controls.Add(this.dataGridView1);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.construirAFN);
            this.groupBox1.Controls.Add(this.txtPosfija);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.btnConvertir);
            this.groupBox1.Controls.Add(this.txtExpresionRegular);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(58, 112);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.groupBox1.Size = new System.Drawing.Size(1974, 1119);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Analisis Lexico";
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // textBox4
            // 
            this.textBox4.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.textBox4.Location = new System.Drawing.Point(1845, 51);
            this.textBox4.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox4.Multiline = true;
            this.textBox4.Name = "textBox4";
            this.textBox4.Size = new System.Drawing.Size(91, 52);
            this.textBox4.TabIndex = 28;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(1727, 375);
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
            this.dataGridView3.Location = new System.Drawing.Point(1458, 468);
            this.dataGridView3.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dataGridView3.Name = "dataGridView3";
            this.dataGridView3.RowHeadersWidth = 51;
            this.dataGridView3.RowTemplate.Height = 24;
            this.dataGridView3.Size = new System.Drawing.Size(464, 605);
            this.dataGridView3.TabIndex = 26;
            // 
            // textBox3
            // 
            this.textBox3.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.textBox3.Location = new System.Drawing.Point(1606, 51);
            this.textBox3.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox3.Multiline = true;
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(91, 52);
            this.textBox3.TabIndex = 24;
            // 
            // textBox2
            // 
            this.textBox2.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.textBox2.Location = new System.Drawing.Point(1458, 170);
            this.textBox2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox2.Multiline = true;
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(463, 188);
            this.textBox2.TabIndex = 23;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(1454, 129);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(285, 25);
            this.label8.TabIndex = 22;
            this.label8.Text = "Programa de lenguaje TINY:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(1730, 64);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(91, 25);
            this.label7.TabIndex = 21;
            this.label7.Text = "número:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(1454, 64);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(136, 25);
            this.label6.TabIndex = 20;
            this.label6.Text = "identificador:";
            // 
            // val_Lex
            // 
            this.val_Lex.AutoSize = true;
            this.val_Lex.ForeColor = System.Drawing.Color.Blue;
            this.val_Lex.Location = new System.Drawing.Point(854, 212);
            this.val_Lex.Name = "val_Lex";
            this.val_Lex.Size = new System.Drawing.Size(403, 25);
            this.val_Lex.TabIndex = 19;
            this.val_Lex.Text = "[Si o No] pertenece al lenguaje de la ER ";
            this.val_Lex.Click += new System.EventHandler(this.label6_Click);
            // 
            // val_Lexema
            // 
            this.val_Lexema.Location = new System.Drawing.Point(993, 151);
            this.val_Lexema.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.val_Lexema.Name = "val_Lexema";
            this.val_Lexema.Size = new System.Drawing.Size(156, 48);
            this.val_Lexema.TabIndex = 18;
            this.val_Lexema.Text = "Validar";
            this.val_Lexema.UseVisualStyleBackColor = true;
            this.val_Lexema.Click += new System.EventHandler(this.val_Lexema_Click);
            // 
            // Lexema_Text
            // 
            this.Lexema_Text.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.Lexema_Text.Location = new System.Drawing.Point(899, 86);
            this.Lexema_Text.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Lexema_Text.Multiline = true;
            this.Lexema_Text.Name = "Lexema_Text";
            this.Lexema_Text.Size = new System.Drawing.Size(331, 52);
            this.Lexema_Text.TabIndex = 17;
            this.Lexema_Text.TextChanged += new System.EventHandler(this.Lexema_Text_TextChanged);
            // 
            // LExema
            // 
            this.LExema.AutoSize = true;
            this.LExema.Location = new System.Drawing.Point(896, 51);
            this.LExema.Name = "LExema";
            this.LExema.Size = new System.Drawing.Size(95, 25);
            this.LExema.TabIndex = 16;
            this.LExema.Text = "Lexema:";
            // 
            // numEdosAFD
            // 
            this.numEdosAFD.Location = new System.Drawing.Point(844, 418);
            this.numEdosAFD.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.numEdosAFD.Name = "numEdosAFD";
            this.numEdosAFD.ReadOnly = true;
            this.numEdosAFD.Size = new System.Drawing.Size(48, 30);
            this.numEdosAFD.TabIndex = 15;
            this.numEdosAFD.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(731, 421);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(112, 25);
            this.label5.TabIndex = 14;
            this.label5.Text = "# estados:";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // dataGridView2
            // 
            this.dataGridView2.BackgroundColor = System.Drawing.SystemColors.ControlLightLight;
            this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView2.Location = new System.Drawing.Point(736, 468);
            this.dataGridView2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.RowHeadersWidth = 51;
            this.dataGridView2.RowTemplate.Height = 24;
            this.dataGridView2.Size = new System.Drawing.Size(641, 324);
            this.dataGridView2.TabIndex = 10;
            this.dataGridView2.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView2_CellContentClick);
            // 
            // ConstAFD
            // 
            this.ConstAFD.Location = new System.Drawing.Point(840, 332);
            this.ConstAFD.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.ConstAFD.Name = "ConstAFD";
            this.ConstAFD.Size = new System.Drawing.Size(179, 48);
            this.ConstAFD.TabIndex = 11;
            this.ConstAFD.Text = "Construir AFD";
            this.ConstAFD.TextImageRelation = System.Windows.Forms.TextImageRelation.TextAboveImage;
            this.ConstAFD.UseVisualStyleBackColor = true;
            this.ConstAFD.Click += new System.EventHandler(this.button1_Click_2);
            // 
            // numEstados
            // 
            this.numEstados.Location = new System.Drawing.Point(126, 416);
            this.numEstados.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.numEstados.Name = "numEstados";
            this.numEstados.ReadOnly = true;
            this.numEstados.Size = new System.Drawing.Size(48, 30);
            this.numEstados.TabIndex = 9;
            this.numEstados.TextChanged += new System.EventHandler(this.numEstados_TextChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(17, 420);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(112, 25);
            this.label4.TabIndex = 8;
            this.label4.Text = "# estados:";
            // 
            // numTransEp
            // 
            this.numTransEp.Location = new System.Drawing.Point(369, 416);
            this.numTransEp.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.numTransEp.Name = "numTransEp";
            this.numTransEp.ReadOnly = true;
            this.numTransEp.Size = new System.Drawing.Size(49, 30);
            this.numTransEp.TabIndex = 7;
            // 
            // dataGridView1
            // 
            this.dataGridView1.BackgroundColor = System.Drawing.SystemColors.ControlLightLight;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(22, 468);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(641, 324);
            this.dataGridView1.TabIndex = 2;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(204, 420);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(169, 25);
            this.label3.TabIndex = 6;
            this.label3.Text = "# transiciones ε:";
            // 
            // construirAFN
            // 
            this.construirAFN.Location = new System.Drawing.Point(126, 332);
            this.construirAFN.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.construirAFN.Name = "construirAFN";
            this.construirAFN.Size = new System.Drawing.Size(179, 48);
            this.construirAFN.TabIndex = 5;
            this.construirAFN.Text = "Construir AFN";
            this.construirAFN.TextImageRelation = System.Windows.Forms.TextImageRelation.TextAboveImage;
            this.construirAFN.UseVisualStyleBackColor = true;
            this.construirAFN.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // txtPosfija
            // 
            this.txtPosfija.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtPosfija.Location = new System.Drawing.Point(130, 252);
            this.txtPosfija.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtPosfija.Multiline = true;
            this.txtPosfija.Name = "txtPosfija";
            this.txtPosfija.ReadOnly = true;
            this.txtPosfija.Size = new System.Drawing.Size(397, 46);
            this.txtPosfija.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(126, 212);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(84, 25);
            this.label2.TabIndex = 3;
            this.label2.Text = "Posfija:";
            // 
            // btnConvertir
            // 
            this.btnConvertir.Location = new System.Drawing.Point(209, 151);
            this.btnConvertir.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnConvertir.Name = "btnConvertir";
            this.btnConvertir.Size = new System.Drawing.Size(241, 48);
            this.btnConvertir.TabIndex = 2;
            this.btnConvertir.Text = "Convertir a Posfija";
            this.btnConvertir.TextImageRelation = System.Windows.Forms.TextImageRelation.TextAboveImage;
            this.btnConvertir.UseVisualStyleBackColor = true;
            this.btnConvertir.Click += new System.EventHandler(this.button1_Click);
            // 
            // txtExpresionRegular
            // 
            this.txtExpresionRegular.Location = new System.Drawing.Point(129, 86);
            this.txtExpresionRegular.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtExpresionRegular.Multiline = true;
            this.txtExpresionRegular.Name = "txtExpresionRegular";
            this.txtExpresionRegular.Size = new System.Drawing.Size(397, 52);
            this.txtExpresionRegular.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(126, 51);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(188, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "Expresión regular:";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // Form1
            // 
            this.AcceptButton = this.btnConvertir;
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.ClientSize = new System.Drawing.Size(2085, 1280);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.textBox1);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button btnConvertir;
        private System.Windows.Forms.TextBox txtExpresionRegular;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtPosfija;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button construirAFN;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox numTransEp;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox numEstados;
        private System.Windows.Forms.TextBox numEdosAFD;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DataGridView dataGridView2;
        private System.Windows.Forms.Button ConstAFD;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.TextBox Lexema_Text;
        private System.Windows.Forms.Label LExema;
        private System.Windows.Forms.Button val_Lexema;
        private System.Windows.Forms.Label val_Lex;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.DataGridView dataGridView3;
        private System.Windows.Forms.TextBox textBox4;
    }
}

