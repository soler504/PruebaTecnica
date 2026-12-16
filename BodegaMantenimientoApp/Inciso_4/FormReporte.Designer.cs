namespace BodegaMantenimientoApp
{
    partial class FormReporte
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
            label1 = new Label();
            cmbTecnico = new ComboBox();
            label2 = new Label();
            dtpFechaDesde = new DateTimePicker();
            label3 = new Label();
            dtpFechaHasta = new DateTimePicker();
            label4 = new Label();
            cmbHerramienta = new ComboBox();
            cmbEstado = new ComboBox();
            label5 = new Label();
            button1 = new Button();
            dataGridView1 = new DataGridView();
            button2 = new Button();
            label6 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(62, 116);
            label1.Name = "label1";
            label1.Size = new Size(69, 25);
            label1.TabIndex = 0;
            label1.Text = "Tecnico";
            // 
            // cmbTecnico
            // 
            cmbTecnico.FormattingEnabled = true;
            cmbTecnico.Location = new Point(68, 149);
            cmbTecnico.Name = "cmbTecnico";
            cmbTecnico.Size = new Size(182, 33);
            cmbTecnico.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(320, 117);
            label2.Name = "label2";
            label2.Size = new Size(112, 25);
            label2.TabIndex = 2;
            label2.Text = "Fecha Desde";
            // 
            // dtpFechaDesde
            // 
            dtpFechaDesde.Location = new Point(320, 149);
            dtpFechaDesde.Name = "dtpFechaDesde";
            dtpFechaDesde.Size = new Size(182, 31);
            dtpFechaDesde.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(577, 116);
            label3.Name = "label3";
            label3.Size = new Size(107, 25);
            label3.TabIndex = 4;
            label3.Text = "Fecha Hasta";
            // 
            // dtpFechaHasta
            // 
            dtpFechaHasta.Location = new Point(577, 147);
            dtpFechaHasta.Name = "dtpFechaHasta";
            dtpFechaHasta.Size = new Size(182, 31);
            dtpFechaHasta.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(791, 107);
            label4.Name = "label4";
            label4.Size = new Size(109, 25);
            label4.TabIndex = 6;
            label4.Text = "Herramienta";
            // 
            // cmbHerramienta
            // 
            cmbHerramienta.FormattingEnabled = true;
            cmbHerramienta.Location = new Point(791, 145);
            cmbHerramienta.Name = "cmbHerramienta";
            cmbHerramienta.Size = new Size(182, 33);
            cmbHerramienta.TabIndex = 7;
            // 
            // cmbEstado
            // 
            cmbEstado.FormattingEnabled = true;
            cmbEstado.Location = new Point(1043, 145);
            cmbEstado.Name = "cmbEstado";
            cmbEstado.Size = new Size(182, 33);
            cmbEstado.TabIndex = 8;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(1043, 107);
            label5.Name = "label5";
            label5.Size = new Size(66, 25);
            label5.TabIndex = 9;
            label5.Text = "Estado";
            // 
            // button1
            // 
            button1.Location = new Point(437, 230);
            button1.Name = "button1";
            button1.Size = new Size(182, 35);
            button1.TabIndex = 10;
            button1.Text = "Buscar";
            button1.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(47, 288);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(1179, 463);
            dataGridView1.TabIndex = 11;
            // 
            // button2
            // 
            button2.Location = new Point(640, 230);
            button2.Name = "button2";
            button2.Size = new Size(182, 35);
            button2.TabIndex = 12;
            button2.Text = "Exportar Excel";
            button2.UseVisualStyleBackColor = true;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(545, 9);
            label6.Name = "label6";
            label6.Size = new Size(140, 45);
            label6.TabIndex = 13;
            label6.Text = "Reporte";
            // 
            // FormReporte
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1279, 773);
            Controls.Add(label6);
            Controls.Add(button2);
            Controls.Add(dataGridView1);
            Controls.Add(button1);
            Controls.Add(label5);
            Controls.Add(cmbEstado);
            Controls.Add(cmbHerramienta);
            Controls.Add(label4);
            Controls.Add(dtpFechaHasta);
            Controls.Add(label3);
            Controls.Add(dtpFechaDesde);
            Controls.Add(label2);
            Controls.Add(cmbTecnico);
            Controls.Add(label1);
            Name = "FormReporte";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormReporte";
            Load += FormReporte_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox cmbTecnico;
        private Label label2;
        private DateTimePicker dtpFechaDesde;
        private Label label3;
        private DateTimePicker dtpFechaHasta;
        private Label label4;
        private ComboBox cmbHerramienta;
        private ComboBox cmbEstado;
        private Label label5;
        private Button button1;
        private DataGridView dataGridView1;
        private Button button2;
        private Label label6;
    }
}