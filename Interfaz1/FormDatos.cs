using System;
using System.Windows.Forms;
using FlightLib;

namespace Interfaz1
{
    public partial class FormDatos : Form
    {
        FlightPlan planA;
        FlightPlan planB;
        SimulationForm formSimulador;

        public FormDatos(FlightPlan a, FlightPlan b, SimulationForm simulador)
        {
            InitializeComponent();
            this.planA = a;
            this.planB = b;
            this.formSimulador = simulador;

            CargarDatos();
        }

        private void CargarDatos()
        {
            dataGridView1.Columns.Clear();
            dataGridView1.Columns.Add("ID", "ID del Vuelo");
            dataGridView1.Columns.Add("Velocidad", "Velocidad actual");

            dataGridView1.Columns["ID"].ReadOnly = true;

            if (planA != null)
            {
                dataGridView1.Rows.Add(planA.GetId(), planA.GetVelocidad().ToString());
            }

            if (planB != null)
            {
                dataGridView1.Rows.Add(planB.GetId(), planB.GetVelocidad().ToString());
            }

            dataGridView1.CellValueChanged += DataGridView1_CellValueChanged;
        }

        private void DataGridView1_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 1 && e.RowIndex >= 0)
            {
                double nuevaVel = Convert.ToDouble(dataGridView1.Rows[e.RowIndex].Cells[1].Value);
                string idVuelo = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();

                if (planA != null && planA.GetId() == idVuelo)
                {
                    planA.SetVelocidad(nuevaVel);
                }
                else if (planB != null && planB.GetId() == idVuelo)
                {
                    planB.SetVelocidad(nuevaVel);
                }

                formSimulador.ReiniciarSimulacionPorCambioVelocidad();
            }
        }
    }
}