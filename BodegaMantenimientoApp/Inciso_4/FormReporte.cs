using BodegaMantenimientoApp.Models;
using BodegaMantenimientoApp.Services;

namespace BodegaMantenimientoApp
{
    public partial class FormReporte : Form
    {
        public FormReporte()
        {
            InitializeComponent();
        }

        private async void FormReporte_Load(object sender, EventArgs e)
        {
            cmbEstado.DataSource = await GetEstados();
            cmbEstado.DisplayMember = "Nombre";
            cmbEstado.ValueMember = "Id";

            cmbTecnico.DataSource = await ObtenerTecnicos();
            cmbTecnico.DisplayMember = "Nombre";
            cmbTecnico.ValueMember = "Id";

            cmbHerramienta.DataSource = await ObtenerHerramientas();
            cmbHerramienta.DisplayMember = "Nombre";
            cmbHerramienta.ValueMember = "Id";

            dtpFechaDesde.Value = DateTime.Now;
            dtpFechaDesde.CustomFormat = "dd-MM-yyyy";

            dtpFechaHasta.Value = DateTime.Now;
            dtpFechaHasta.CustomFormat = "dd-MM-yyyy";
        }

        private static async Task<List<Estados>> GetEstados()
        {
            var response = await EstadoService.ObtenerEstados();

            if (!response.IsOk)
            {
                MessageBox.Show(response.Message);
                return [];
            }

            return response.Data ?? [];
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
