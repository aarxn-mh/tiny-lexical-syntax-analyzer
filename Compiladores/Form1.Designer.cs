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
                Console.WriteLine("Hola a todos");
                //Hola
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms


        private void InitializeComponent()
        {
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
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
            this.groupBox1.SuspendLayout();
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
            this.textBox1.Size = new System.Drawing.Size(722, 84);
            this.textBox1.TabIndex = 0;
            this.textBox1.Text = "Fundamentos de compiladores - Los M&M\r\nMercado Rodriguez Ricardo Antonio\r\nMontalv" +
    "o Hernandez Christian Aaron\r\n\r\n\r\n\r\n\r\n";
            this.textBox1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.SystemColors.ControlLightLight;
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
            this.groupBox1.Location = new System.Drawing.Point(52, 90);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.groupBox1.Size = new System.Drawing.Size(610, 660);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Analisis Lexico";
            // 
            // numEstados
            // 
            this.numEstados.Location = new System.Drawing.Point(112, 333);
            this.numEstados.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.numEstados.Name = "numEstados";
            this.numEstados.ReadOnly = true;
            this.numEstados.Size = new System.Drawing.Size(43, 26);
            this.numEstados.TabIndex = 9;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(15, 336);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(87, 20);
            this.label4.TabIndex = 8;
            this.label4.Text = "# estados:";
            // 
            // numTransEp
            // 
            this.numTransEp.Location = new System.Drawing.Point(328, 333);
            this.numTransEp.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.numTransEp.Name = "numTransEp";
            this.numTransEp.ReadOnly = true;
            this.numTransEp.Size = new System.Drawing.Size(44, 26);
            this.numTransEp.TabIndex = 7;
            // 
            // dataGridView1
            // 
            this.dataGridView1.BackgroundColor = System.Drawing.SystemColors.ControlLightLight;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(20, 374);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(570, 259);
            this.dataGridView1.TabIndex = 2;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(181, 336);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(133, 20);
            this.label3.TabIndex = 6;
            this.label3.Text = "# transiciones ε:";
            // 
            // construirAFN
            // 
            this.construirAFN.Location = new System.Drawing.Point(108, 260);
            this.construirAFN.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.construirAFN.Name = "construirAFN";
            this.construirAFN.Size = new System.Drawing.Size(159, 38);
            this.construirAFN.TabIndex = 5;
            this.construirAFN.Text = "Construir AFN";
            this.construirAFN.TextImageRelation = System.Windows.Forms.TextImageRelation.TextAboveImage;
            this.construirAFN.UseVisualStyleBackColor = true;
            this.construirAFN.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // txtPosfija
            // 
            this.txtPosfija.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtPosfija.Location = new System.Drawing.Point(20, 208);
            this.txtPosfija.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtPosfija.Multiline = true;
            this.txtPosfija.Name = "txtPosfija";
            this.txtPosfija.ReadOnly = true;
            this.txtPosfija.Size = new System.Drawing.Size(353, 38);
            this.txtPosfija.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(16, 177);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(73, 20);
            this.label2.TabIndex = 3;
            this.label2.Text = "Posfija:";
            // 
            // btnConvertir
            // 
            this.btnConvertir.Location = new System.Drawing.Point(108, 131);
            this.btnConvertir.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnConvertir.Name = "btnConvertir";
            this.btnConvertir.Size = new System.Drawing.Size(214, 38);
            this.btnConvertir.TabIndex = 2;
            this.btnConvertir.Text = "Convertir a Posfija";
            this.btnConvertir.TextImageRelation = System.Windows.Forms.TextImageRelation.TextAboveImage;
            this.btnConvertir.UseVisualStyleBackColor = true;
            this.btnConvertir.Click += new System.EventHandler(this.button1_Click);
            // 
            // txtExpresionRegular
            // 
            this.txtExpresionRegular.Location = new System.Drawing.Point(19, 75);
            this.txtExpresionRegular.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtExpresionRegular.Multiline = true;
            this.txtExpresionRegular.Name = "txtExpresionRegular";
            this.txtExpresionRegular.Size = new System.Drawing.Size(353, 42);
            this.txtExpresionRegular.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(16, 47);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(163, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Expresión regular:";
            // 
            // Form1
            // 
            this.AcceptButton = this.btnConvertir;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.ClientSize = new System.Drawing.Size(711, 761);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.textBox1);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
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
    }
}

