using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using FlightLib;

namespace Interfaz1
{
    public partial class FlightDataForm : Form
    {
        public FlightPlan planA;
        public FlightPlan planB;

        public FlightDataForm()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string id1 = Id1.Text;
                double cpx1 = Convert.ToDouble(Cpx1.Text);
                double cpy1 = Convert.ToDouble(Cpy1.Text);
                double fpx1 = Convert.ToDouble(Fpx1.Text);
                double fpy1 = Convert.ToDouble(Fpy1.Text);
                double vel1 = Convert.ToDouble(Velocity1.Text);

                string id2 = Id2.Text;
                double cpx2 = Convert.ToDouble(Cpx2.Text);
                double cpy2 = Convert.ToDouble(Cpy2.Text);
                double fpx2 = Convert.ToDouble(Fpx2.Text);
                double fpy2 = Convert.ToDouble(Fpy2.Text);
                double vel2 = Convert.ToDouble(Velocity2.Text);

                planA = new FlightPlan(id1, cpx1, cpy1, fpx1, fpy1, vel1);
                planB = new FlightPlan(id2, cpx2, cpy2, fpx2, fpy2, vel2);

                this.Close();
            }
            catch
            {
                MessageBox.Show("Error en los datos introducidos");
            }
        }

        private void Cpx1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
