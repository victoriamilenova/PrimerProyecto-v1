using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Interfaz1
{
    public partial class ConfigForm : Form
    {
        public double distanciaSeguridad;
        public double tiempoCiclo;

        public ConfigForm()
        {
            InitializeComponent();
        }

        private void AceptarBtn_Click(object sender, EventArgs e)
        {
            try
            {
                distanciaSeguridad = Convert.ToDouble(DSeguridad.Text);
                tiempoCiclo = Convert.ToDouble(TCiclo.Text);

                this.Close();
            }
            catch
            {
                MessageBox.Show("Error en los datos introducidos");
            }
        }

        private void CancelarBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}