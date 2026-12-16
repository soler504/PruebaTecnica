namespace BodegaMantenimientoApp
{
    partial class FormConexionDb
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            button1 = new Button();
            dateTimePicker1 = new DateTimePicker();
            label6 = new Label();
            textBox3 = new TextBox();
            label5 = new Label();
            label4 = new Label();
            textBox2 = new TextBox();
            label3 = new Label();
            textBox1 = new TextBox();
            label2 = new Label();
            cmbHerramienta = new ComboBox();
            label1 = new Label();
            cmbTecnico = new ComboBox();
            dataGridView1 = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(363, 359);
            button1.Name = "button1";
            button1.Size = new Size(214, 58);
            button1.TabIndex = 25;
            button1.Text = "Guardar Prestamo";
            button1.UseVisualStyleBackColor = true;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(37, 218);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(251, 31);
            dateTimePicker1.TabIndex = 24;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(38, 190);
            label6.Name = "label6";
            label6.Size = new Size(132, 25);
            label6.TabIndex = 23;
            label6.Text = "Fecha de salida";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(635, 218);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(253, 31);
            textBox3.TabIndex = 22;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(635, 181);
            label5.Name = "label5";
            label5.Size = new Size(160, 25);
            label5.TabIndex = 21;
            label5.Text = "Días de prestamos";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(335, 190);
            label4.Name = "label4";
            label4.Size = new Size(83, 25);
            label4.TabIndex = 20;
            label4.Text = "Cantidad";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(336, 218);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(252, 31);
            textBox2.TabIndex = 19;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(635, 56);
            label3.Name = "label3";
            label3.Size = new Size(143, 25);
            label3.TabIndex = 18;
            label3.Text = "Valor Reposición";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(635, 89);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(253, 31);
            textBox1.TabIndex = 17;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(336, 51);
            label2.Name = "label2";
            label2.Size = new Size(117, 25);
            label2.TabIndex = 16;
            label2.Text = "Herramientas";
            // 
            // cmbHerramienta
            // 
            cmbHerramienta.FormattingEnabled = true;
            cmbHerramienta.Location = new Point(335, 85);
            cmbHerramienta.Name = "cmbHerramienta";
            cmbHerramienta.Size = new Size(253, 33);
            cmbHerramienta.TabIndex = 15;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(38, 50);
            label1.Name = "label1";
            label1.Size = new Size(77, 25);
            label1.TabIndex = 14;
            label1.Text = "Tecnicos";
            // 
            // cmbTecnico
            // 
            cmbTecnico.FormattingEnabled = true;
            cmbTecnico.Location = new Point(37, 87);
            cmbTecnico.Name = "cmbTecnico";
            cmbTecnico.Size = new Size(251, 33);
            cmbTecnico.TabIndex = 13;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(37, 433);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(851, 489);
            dataGridView1.TabIndex = 26;
            // 
            // FormConexionDb
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(919, 939);
            Controls.Add(dataGridView1);
            Controls.Add(button1);
            Controls.Add(dateTimePicker1);
            Controls.Add(label6);
            Controls.Add(textBox3);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(textBox2);
            Controls.Add(label3);
            Controls.Add(textBox1);
            Controls.Add(label2);
            Controls.Add(cmbHerramienta);
            Controls.Add(label1);
            Controls.Add(cmbTecnico);
            Name = "FormConexionDb";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormConexionDb";
            Load += FormConexionDb_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private DateTimePicker dateTimePicker1;
        private Label label6;
        private TextBox textBox3;
        private Label label5;
        private Label label4;
        private TextBox textBox2;
        private Label label3;
        private TextBox textBox1;
        private Label label2;
        private ComboBox cmbHerramienta;
        private Label label1;
        private ComboBox cmbTecnico;
        private DataGridView dataGridView1;
    }
}