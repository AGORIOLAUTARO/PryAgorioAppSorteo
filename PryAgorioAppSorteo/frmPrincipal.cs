using static System.Runtime.InteropServices.JavaScript.JSType;

namespace PryAgorioAppSorteo
{
    public partial class frmPrincipal : Form
    {
        public frmPrincipal()
        {
            InitializeComponent();
        }

        //definición de variables
        string Nombre = "";
        int Cantidad = 0;

        struct datosSorteo
        {

            public string Nombre;
            public int Cantidad;

        }

        datosSorteo[] vecSorteos = new datosSorteo[5];
        int indice = 0;

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            //Validamos que el array no este lleno
            if (indice >= vecSorteos.Length)
            {
                MessageBox.Show("El array se encuentra lleno, no se puede grabar más datos.", "Array lleno",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnRegistrar.Enabled = false;
            }

            vecSorteos[indice].Nombre = txtNombreParticipante.Text;
            vecSorteos[indice].Cantidad = Convert.ToInt32(txtCantidadParticipantes.Text);
            Nombre = txtNombreParticipante.Text;
            Cantidad = Convert.ToInt32(txtCantidadParticipantes.Text);


            //Muestro resultados
            lstResultado.Items.Add("Nombre Sorteo:" + vecSorteos[indice].Nombre +
                "|Total Participantes:" + vecSorteos[indice].Cantidad);
            indice++;
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            txtCantidadParticipantes.Text = "";
            txtNombreParticipante.Text = "";
        }

        private void txtNombreParticipante_TextChanged(object sender, EventArgs e)
        {
            if (txtNombreParticipante.Text != "")
            {
                txtCantidadParticipantes.Enabled = true;
            }
            else
                txtCantidadParticipantes.Enabled = false;
        }

        private void txtCantidadParticipantes_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsNumber(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }
    }
}
