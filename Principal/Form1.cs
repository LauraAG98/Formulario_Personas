using Datos;
using Logica;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace Principal
{
    public partial class Form1 : Form
    {
        PersonaController controller;

        public Form1()
        {
            controller = new PersonaController();
            InitializeComponent();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string id = txtId.Text;
            string nombre = txtNombre.Text;
            string edad = txtEdad.Text;
            string telefono = txtTelefono.Text;

            string resultado = controller.GuardarDatos(id,nombre,edad,telefono);

            MessageBox.Show(resultado);
            txtId.Text = "";
            txtNombre.Text = "";
            txtEdad.Text = "";
            txtTelefono.Text = "";
        }

        private void btnVer_Click(object sender, EventArgs e)
        {
            var listaPersonas = controller.VerPersonas();

            string resultado = "";

            foreach (var persona in listaPersonas)
            {
                resultado += "Id: " + persona.id + " Nombre: " + persona.nombre + " Edad: " + persona.edad + " Telefono: " + persona.telefono+Environment.NewLine;
                ;
            }

            MessageBox.Show(resultado);
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            var persona = controller.buscarDatos(txtId.Text);

            if (persona != null)
            {
                MessageBox.Show("Persona encontrada");
                txtId.Text = persona.id;
                txtNombre.Text = persona.nombre;
                txtEdad.Text = persona.edad;
                txtTelefono.Text = persona.telefono;
            }
            else {
                MessageBox.Show("Persona no encontrada");
            }
        }

        private void btnActualiz_Click(object sender, EventArgs e)
        {
            string id = txtId.Text;
            string nombre = txtNombre.Text;
            string edad = txtEdad.Text;
            string telefono = txtTelefono.Text;

            string resultado = controller.actualizarDatos(id,nombre,edad,telefono);
            MessageBox.Show(resultado);
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            string id = txtId.Text;

            string resultado = controller.eliminarDatos(id);
            MessageBox.Show(resultado);

                txtId.Text="";
                txtNombre.Text = "";
                txtEdad.Text = "";
                txtTelefono.Text = "";
        }
    }
}