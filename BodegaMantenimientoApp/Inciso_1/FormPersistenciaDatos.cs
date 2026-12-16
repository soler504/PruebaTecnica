using BodegaMantenimientoApp.Models;

namespace BodegaMantenimientoApp
{
    public partial class FormPersistenciaDatos : Form
    {
        public static List<Prestamo> Prestamos { get; set; } = [];

        public FormPersistenciaDatos()
        {
            InitializeComponent();
        }

        private void FormPersistenciaDatos_Load(object sender, EventArgs e)
        {
            cmbTecnico.DataSource = ObtenerTecnicos();
            cmbTecnico.DisplayMember = "Nombre";
            cmbTecnico.ValueMember = "Id";

            cmbHerramienta.DataSource = ObtenerHerramientas();
            cmbHerramienta.DisplayMember = "Nombre";
            cmbHerramienta.ValueMember = "Id";
        }

        private void GuardarPrestamo()
        {
            try
            {
                int tecnicoId = Convert.ToInt32(cmbTecnico.SelectedValue?.ToString());
                int herramientaId = Convert.ToInt32(cmbHerramienta.SelectedValue?.ToString());
                double valorReposicion = Convert.ToDouble(txtReposicion.Text);
                int cantidad = Convert.ToInt32(txtCantidad.Text);
                int diasPrestamos = Convert.ToInt32(txtDiasPrestamos.Text);
                DateTime fechaSalida = Convert.ToDateTime(dtpFechaSalida.Value.ToString());

                Prestamos ??= [];
                Prestamos.Add(new()
                {
                    TecnicoId = tecnicoId,
                    HerramientaId = herramientaId,
                    ValorReposicion = valorReposicion,
                    Cantidad = cantidad,
                    DiasPrestamos = diasPrestamos,
                    FechaSalida = fechaSalida
                });
            }
            catch (Exception)
            {
                MessageBox.Show("Ocurrió un error al guardar");
            }
        }

        private static List<Herramientas> ObtenerHerramientas()
        {
            return
            [
                new()
                {
                    Id = 1,
                    Nombre = "Taladro",
                    CategoriaId = 1
                },
                new()
                {
                    Id = 2,
                    Nombre = "Sierra",
                    CategoriaId = 1
                }
            ];
        }

        private static List<Tecnicos> ObtenerTecnicos()
        {
            return
            [
                new()
                {
                    Id = 1,
                    Nombre = "Marie",
                    Apellido = "Alvarez",
                    CuadrillaId = 1,
                },
                new()
                {
                    Id = 2,
                    Nombre = "Josue",
                    Apellido = "Alvarado",
                    CuadrillaId = 1,
                },
                new()
                {
                    Id = 3,
                    Nombre = "Martha",
                    Apellido = "Flores",
                    CuadrillaId = 2,
                }
            ];
        }

        private void CargarPrestamos()
        {
            dgvPrestamo.DataSource = Prestamos;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            GuardarPrestamo();
            CargarPrestamos();
        }
    }
}
