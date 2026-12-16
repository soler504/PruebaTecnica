namespace BodegaMantenimientoApp
{
    partial class FormPersistenciaDatos
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            cmbTecnico = new ComboBox();
            label1 = new Label();
            cmbHerramienta = new ComboBox();
            label2 = new Label();
            txtReposicion = new TextBox();
            label3 = new Label();
            txtCantidad = new TextBox();
            label4 = new Label();
            label5 = new Label();
            txtDiasPrestamos = new TextBox();
            label6 = new Label();
            dtpFechaSalida = new DateTimePicker();
            button1 = new Button();
            dgvPrestamo = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvPrestamo).BeginInit();
            SuspendLayout();
            // 
            // cmbTecnico
            // 
            cmbTecnico.FormattingEnabled = true;
            cmbTecnico.Location = new Point(29, 62);
            cmbTecnico.Name = "cmbTecnico";
            cmbTecnico.Size = new Size(251, 33);
            cmbTecnico.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(30, 25);
            label1.Name = "label1";
            label1.Size = new Size(77, 25);
            label1.TabIndex = 1;
            label1.Text = "Tecnicos";
            // 
            // cmbHerramienta
            // 
            cmbHerramienta.FormattingEnabled = true;
            cmbHerramienta.Location = new Point(327, 60);
            cmbHerramienta.Name = "cmbHerramienta";
            cmbHerramienta.Size = new Size(253, 33);
            cmbHerramienta.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(328, 26);
            label2.Name = "label2";
            label2.Size = new Size(117, 25);
            label2.TabIndex = 3;
            label2.Text = "Herramientas";
            // 
            // txtReposicion
            // 
            txtReposicion.Location = new Point(627, 64);
            txtReposicion.Name = "txtReposicion";
            txtReposicion.Size = new Size(253, 31);
            txtReposicion.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(627, 31);
            label3.Name = "label3";
            label3.Size = new Size(143, 25);
            label3.TabIndex = 5;
            label3.Text = "Valor Reposición";
            // 
            // txtCantidad
            // 
            txtCantidad.Location = new Point(328, 193);
            txtCantidad.Name = "txtCantidad";
            txtCantidad.Size = new Size(252, 31);
            txtCantidad.TabIndex = 6;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(327, 165);
            label4.Name = "label4";
            label4.Size = new Size(83, 25);
            label4.TabIndex = 7;
            label4.Text = "Cantidad";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(627, 156);
            label5.Name = "label5";
            label5.Size = new Size(160, 25);
            label5.TabIndex = 8;
            label5.Text = "Días de prestamos";
            // 
            // txtDiasPrestamos
            // 
            txtDiasPrestamos.Location = new Point(627, 193);
            txtDiasPrestamos.Name = "txtDiasPrestamos";
            txtDiasPrestamos.Size = new Size(253, 31);
            txtDiasPrestamos.TabIndex = 9;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(30, 165);
            label6.Name = "label6";
            label6.Size = new Size(132, 25);
            label6.TabIndex = 10;
            label6.Text = "Fecha de salida";
            // 
            // dtpFechaSalida
            // 
            dtpFechaSalida.Location = new Point(29, 193);
            dtpFechaSalida.Name = "dtpFechaSalida";
            dtpFechaSalida.Size = new Size(251, 31);
            dtpFechaSalida.TabIndex = 11;
            // 
            // button1
            // 
            button1.Location = new Point(355, 334);
            button1.Name = "button1";
            button1.Size = new Size(214, 58);
            button1.TabIndex = 12;
            button1.Text = "Guardar Prestamo";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // dgvPrestamo
            // 
            dgvPrestamo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPrestamo.Location = new Point(29, 427);
            dgvPrestamo.Name = "dgvPrestamo";
            dgvPrestamo.RowHeadersWidth = 62;
            dgvPrestamo.Size = new Size(851, 444);
            dgvPrestamo.TabIndex = 13;
            // 
            // FormPersistenciaDatos
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(921, 914);
            Controls.Add(dgvPrestamo);
            Controls.Add(button1);
            Controls.Add(dtpFechaSalida);
            Controls.Add(label6);
            Controls.Add(txtDiasPrestamos);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(txtCantidad);
            Controls.Add(label3);
            Controls.Add(txtReposicion);
            Controls.Add(label2);
            Controls.Add(cmbHerramienta);
            Controls.Add(label1);
            Controls.Add(cmbTecnico);
            Name = "FormPersistenciaDatos";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Formulario #1";
            Load += FormPersistenciaDatos_Load;
            ((System.ComponentModel.ISupportInitialize)dgvPrestamo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbTecnico;
        private Label label1;
        private ComboBox cmbHerramienta;
        private Label label2;
        private TextBox txtReposicion;
        private Label label3;
        private TextBox txtCantidad;
        private Label label4;
        private Label label5;
        private TextBox txtDiasPrestamos;
        private Label label6;
        private DateTimePicker dtpFechaSalida;
        private Button button1;
        private DataGridView dgvPrestamo;
    }
}
