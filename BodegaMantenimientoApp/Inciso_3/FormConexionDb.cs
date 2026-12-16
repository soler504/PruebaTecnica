using BodegaMantenimientoApp.Models;
using BodegaMantenimientoApp.Services;

namespace BodegaMantenimientoApp
{
    public partial class FormConexionDb : Form
    {
        public FormConexionDb()
        {
            InitializeComponent();
        }

        private async void FormConexionDb_Load(object sender, EventArgs e)
        {
            cmbTecnico.DataSource = await ObtenerTecnicos();
            cmbTecnico.DisplayMember = "Nombre";
            cmbTecnico.ValueMember = "Id";

            cmbHerramienta.DataSource = await ObtenerHerramientas();
            cmbHerramienta.DisplayMember = "Nombre";
            cmbHerramienta.ValueMember = "Id";
        }

        private static async Task<List<Tecnicos>> ObtenerTecnicos()
        {
            var response = await TecnicoService.ObtenerTecnicos();

            if (!response.IsOk)
            {
                MessageBox.Show(response.Message);
                return [];
            }

            return response.Data ?? [];
        }

        private static async Task<List<Herramientas>> ObtenerHerramientas()
        {
            var response = await HerramientaService.ObtenerHerramientas();

            if (!response.IsOk)
            {
                MessageBox.Show(response.Message);
                return [];
            }

            return response.Data ?? [];
        }
    }
}
