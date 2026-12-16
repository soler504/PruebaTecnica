using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace BodegaMantenimientoApp
{
    public partial class FormMenu : Form
    {
        public FormMenu()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FormReporte form = new FormReporte();
            form.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            FormPersistenciaDatos form = new FormPersistenciaDatos();
            form.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            FormConexionDb form = new FormConexionDb();
            form.ShowDialog();
        }
    }
}
