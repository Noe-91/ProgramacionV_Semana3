using System;
using System.Windows.Forms;

namespace Semana3_NoeliaRamos
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnMostrar_Click(object sender, EventArgs e)
        {
            string texto = txtNombre.Text;

            if (chkSaludo.Checked)
            {
                MessageBox.Show("Hola " + texto);
            }
            else
            {
                MessageBox.Show("Ingresaste: " + texto);
            }
        }
    }
}
