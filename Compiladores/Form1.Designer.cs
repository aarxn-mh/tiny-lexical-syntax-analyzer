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
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView3)).BeginInit();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.tabPage2.SuspendLayout();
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
            this.textBox1.Size = new System.Drawing.Size(1912, 84);
            this.textBox1.TabIndex = 0;
            this.textBox1.Text = "Fundamentos de compiladores - Los M&M\r\nMercado Rodriguez Ricardo Antonio\r\nMontalv" +
    "o Hernandez Christian Aaron\r\n\r\n\r\n\r\n\r\n";
            this.textBox1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // textBox4
            // 
            this.textBox4.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.textBox4.Location = new System.Drawing.Point(187, 113);
            this.textBox4.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox4.Multiline = true;
            this.textBox4.Name = "textBox4";
            this.textBox4.Size = new System.Drawing.Size(712, 42);
            this.textBox4.TabIndex = 28;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(726, 693);
            this.button1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(173, 38);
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
            this.dataGridView3.Location = new System.Drawing.Point(953, 44);
            this.dataGridView3.Name = "dataGridView3";
            this.dataGridView3.RowHeadersWidth = 51;
            this.dataGridView3.RowTemplate.Height = 24;
            this.dataGridView3.Size = new System.Drawing.Size(544, 687);
            this.dataGridView3.TabIndex = 26;
            // 
            // textBox3
            // 
            this.textBox3.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.textBox3.Location = new System.Drawing.Point(187, 44);
            this.textBox3.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox3.Multiline = true;
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(712, 42);
            this.textBox3.TabIndex = 24;
            // 
            // textBox2
            // 
            this.textBox2.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.textBox2.Location = new System.Drawing.Point(36, 236);
            this.textBox2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox2.Multiline = true;
            this.textBox2.Name = "textBox2";
            this.textBox2.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBox2.Size = new System.Drawing.Size(863, 443);
            this.textBox2.TabIndex = 23;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(32, 203);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(244, 20);
            this.label8.TabIndex = 22;
            this.label8.Text = "Programa de lenguaje TINY:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(32, 116);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(77, 20);
            this.label7.TabIndex = 21;
            this.label7.Text = "número:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(33, 57);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(119, 20);
            this.label6.TabIndex = 20;
            this.label6.Text = "identificador:";
            // 
            // tabControl1
            // 
            this.tabControl1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabControl1.Location = new System.Drawing.Point(12, 100);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1880, 770);
            this.tabControl1.TabIndex = 29;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.val_Lex);
            this.tabPage1.Controls.Add(this.val_Lexema);
            this.tabPage1.Controls.Add(this.Lexema_Text);
            this.tabPage1.Controls.Add(this.LExema);
            this.tabPage1.Controls.Add(this.numEdosAFD);
            this.tabPage1.Controls.Add(this.label5);
            this.tabPage1.Controls.Add(this.dataGridView2);
            this.tabPage1.Controls.Add(this.ConstAFD);
            this.tabPage1.Controls.Add(this.numEstados);
            this.tabPage1.Controls.Add(this.label4);
            this.tabPage1.Controls.Add(this.numTransEp);
            this.tabPage1.Controls.Add(this.dataGridView1);
            this.tabPage1.Controls.Add(this.label3);
            this.tabPage1.Controls.Add(this.construirAFN);
            this.tabPage1.Controls.Add(this.txtPosfija);
            this.tabPage1.Controls.Add(this.label2);
            this.tabPage1.Controls.Add(this.btnConvertir);
            this.tabPage1.Controls.Add(this.txtExpresionRegular);
            this.tabPage1.Controls.Add(this.label1);
            this.tabPage1.Location = new System.Drawing.Point(4, 29);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1872, 737);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Análisis Léxico";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // val_Lex
            // 
            this.val_Lex.AutoSize = true;
            this.val_Lex.ForeColor = System.Drawing.Color.Blue;
            this.val_Lex.Location = new System.Drawing.Point(1106, 159);
            this.val_Lex.Name = "val_Lex";
            this.val_Lex.Size = new System.Drawing.Size(353, 20);
            this.val_Lex.TabIndex = 38;
            this.val_Lex.Text = "[Si o No] pertenece al lenguaje de la ER ";
            // 
            // val_Lexema
            // 
            this.val_Lexema.Location = new System.Drawing.Point(1230, 110);
            this.val_Lexema.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.val_Lexema.Name = "val_Lexema";
            this.val_Lexema.Size = new System.Drawing.Size(139, 38);
            this.val_Lexema.TabIndex = 37;
            this.val_Lexema.Text = "Validar";
            this.val_Lexema.UseVisualStyleBackColor = true;
            // 
            // Lexema_Text
            // 
            this.Lexema_Text.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.Lexema_Text.Location = new System.Drawing.Point(1146, 58);
            this.Lexema_Text.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Lexema_Text.Multiline = true;
            this.Lexema_Text.Name = "Lexema_Text";
            this.Lexema_Text.Size = new System.Drawing.Size(295, 42);
            this.Lexema_Text.TabIndex = 36;
            // 
            // LExema
            // 
            this.LExema.AutoSize = true;
            this.LExema.Location = new System.Drawing.Point(1143, 30);
            this.LExema.Name = "LExema";
            this.LExema.Size = new System.Drawing.Size(80, 20);
            this.LExema.TabIndex = 35;
            this.LExema.Text = "Lexema:";
            // 
            // numEdosAFD
            // 
            this.numEdosAFD.Location = new System.Drawing.Point(1097, 323);
            this.numEdosAFD.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.numEdosAFD.Name = "numEdosAFD";
            this.numEdosAFD.ReadOnly = true;
            this.numEdosAFD.Size = new System.Drawing.Size(43, 27);
            this.numEdosAFD.TabIndex = 34;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(997, 326);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(87, 20);
            this.label5.TabIndex = 33;
            this.label5.Text = "# estados:";
            // 
            // dataGridView2
            // 
            this.dataGridView2.BackgroundColor = System.Drawing.SystemColors.ControlLightLight;
            this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView2.Location = new System.Drawing.Point(1001, 363);
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.RowHeadersWidth = 51;
            this.dataGridView2.RowTemplate.Height = 24;
            this.dataGridView2.Size = new System.Drawing.Size(837, 353);
            this.dataGridView2.TabIndex = 31;
            // 
            // ConstAFD
            // 
            this.ConstAFD.Location = new System.Drawing.Point(1094, 255);
            this.ConstAFD.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.ConstAFD.Name = "ConstAFD";
            this.ConstAFD.Size = new System.Drawing.Size(159, 38);
            this.ConstAFD.TabIndex = 32;
            this.ConstAFD.Text = "Construir AFD";
            this.ConstAFD.TextImageRelation = System.Windows.Forms.TextImageRelation.TextAboveImage;
            this.ConstAFD.UseVisualStyleBackColor = true;
            // 
            // numEstados
            // 
            this.numEstados.Location = new System.Drawing.Point(130, 322);
            this.numEstados.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.numEstados.Name = "numEstados";
            this.numEstados.ReadOnly = true;
            this.numEstados.Size = new System.Drawing.Size(43, 27);
            this.numEstados.TabIndex = 30;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(33, 325);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(87, 20);
            this.label4.TabIndex = 29;
            this.label4.Text = "# estados:";
            // 
            // numTransEp
            // 
            this.numTransEp.Location = new System.Drawing.Point(346, 322);
            this.numTransEp.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.numTransEp.Name = "numTransEp";
            this.numTransEp.ReadOnly = true;
            this.numTransEp.Size = new System.Drawing.Size(44, 27);
            this.numTransEp.TabIndex = 28;
            // 
            // dataGridView1
            // 
            this.dataGridView1.BackgroundColor = System.Drawing.SystemColors.ControlLightLight;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(38, 363);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(837, 353);
            this.dataGridView1.TabIndex = 23;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(199, 325);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(133, 20);
            this.label3.TabIndex = 27;
            this.label3.Text = "# transiciones ε:";
            // 
            // construirAFN
            // 
            this.construirAFN.Location = new System.Drawing.Point(130, 255);
            this.construirAFN.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.construirAFN.Name = "construirAFN";
            this.construirAFN.Size = new System.Drawing.Size(159, 38);
            this.construirAFN.TabIndex = 26;
            this.construirAFN.Text = "Construir AFN";
            this.construirAFN.TextImageRelation = System.Windows.Forms.TextImageRelation.TextAboveImage;
            this.construirAFN.UseVisualStyleBackColor = true;
            // 
            // txtPosfija
            // 
            this.txtPosfija.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtPosfija.Location = new System.Drawing.Point(134, 191);
            this.txtPosfija.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtPosfija.Multiline = true;
            this.txtPosfija.Name = "txtPosfija";
            this.txtPosfija.ReadOnly = true;
            this.txtPosfija.Size = new System.Drawing.Size(353, 38);
            this.txtPosfija.TabIndex = 25;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(130, 159);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(73, 20);
            this.label2.TabIndex = 24;
            this.label2.Text = "Posfija:";
            // 
            // btnConvertir
            // 
            this.btnConvertir.Location = new System.Drawing.Point(204, 110);
            this.btnConvertir.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnConvertir.Name = "btnConvertir";
            this.btnConvertir.Size = new System.Drawing.Size(214, 38);
            this.btnConvertir.TabIndex = 22;
            this.btnConvertir.Text = "Convertir a Posfija";
            this.btnConvertir.TextImageRelation = System.Windows.Forms.TextImageRelation.TextAboveImage;
            this.btnConvertir.UseVisualStyleBackColor = true;
            // 
            // txtExpresionRegular
            // 
            this.txtExpresionRegular.Location = new System.Drawing.Point(133, 58);
            this.txtExpresionRegular.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtExpresionRegular.Multiline = true;
            this.txtExpresionRegular.Name = "txtExpresionRegular";
            this.txtExpresionRegular.Size = new System.Drawing.Size(353, 42);
            this.txtExpresionRegular.TabIndex = 21;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(130, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(163, 20);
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
            this.tabPage2.Location = new System.Drawing.Point(4, 29);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1872, 737);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Programa TINY";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.ClientSize = new System.Drawing.Size(1894, 878);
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
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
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
        private System.Windows.Forms.TextBox numEdosAFD;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DataGridView dataGridView2;
        private System.Windows.Forms.Button ConstAFD;
        private System.Windows.Forms.TextBox numEstados;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox numTransEp;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button construirAFN;
        private System.Windows.Forms.TextBox txtPosfija;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnConvertir;
        private System.Windows.Forms.TextBox txtExpresionRegular;
        private System.Windows.Forms.Label label1;
    }
}

