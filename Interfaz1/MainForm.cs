using FlightLib;
using System;
using System.Windows.Forms;

namespace Interfaz1
{
    public partial class MainForm : Form
    {
        FlightPlan planA;
        FlightPlan planB;
        double distanciaSeguridad;
        double tiempoCiclo;

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
        }

        private void introducirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FlightDataForm ventana = new FlightDataForm();
            ventana.ShowDialog();

            planA = ventana.planA;
            planB = ventana.planB;
        }

        private void introducirConfiguraciónToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            ConfigForm ventana = new ConfigForm();
            ventana.ShowDialog();

            distanciaSeguridad = ventana.distanciaSeguridad;
            tiempoCiclo = ventana.tiempoCiclo;
        }

        // Nueva función que predice si chocarán en el futuro
        private bool PredecirConflicto()
        {
            // Creamos copias invisibles de los aviones para simular su futuro
            FlightPlan copiaA = new FlightPlan(planA.GetId(), planA.GetCurrentPosition().GetX(), planA.GetCurrentPosition().GetY(), planA.GetFinalPosition().GetX(), planA.GetFinalPosition().GetY(), planA.GetVelocidad());
            FlightPlan copiaB = new FlightPlan(planB.GetId(), planB.GetCurrentPosition().GetX(), planB.GetCurrentPosition().GetY(), planB.GetFinalPosition().GetX(), planB.GetFinalPosition().GetY(), planB.GetVelocidad());

            // Avanzamos el tiempo 1000 ciclos para ver si en algún momento se acercan demasiado
            for (int t = 0; t < 1000; t++)
            {
                copiaA.Mover(1);
                copiaB.Mover(1);

                if (copiaA.Conflicto(copiaB, distanciaSeguridad))
                {
                    return true; // ¡Chocarán!
                }
            }
            return false; // Viaje seguro
        }

        private void iniciarSimulaciónToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            if (planA == null || planB == null)
            {
                MessageBox.Show("Primero debes introducir los datos de los vuelos.");
                return;
            }

            // Usamos la predicción en lugar de mirar solo el momento inicial
            bool hayConflicto = PredecirConflicto();

            if (hayConflicto)
            {
                double nuevaVelocidadV2 = planB.GetVelocidad() * 0.8;

                string mensaje = "¡ATENCIÓN! Se detecta un conflicto en la ruta.\n\n" +
                                 "Sugerimos cambiar la velocidad del vuelo " + planB.GetId() + " a " + nuevaVelocidadV2.ToString("F2") + " para evitarlo.\n\n" +
                                 "¿Quieres continuar con la simulación de todos modos?";

                DialogResult result = MessageBox.Show(mensaje, "Alerta de Conflicto", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (result == DialogResult.No)
                {
                    // Si el usuario dice NO, cancelamos la apertura del simulador
                    return;
                }
            }

            // Si no hay conflicto o el usuario aceptó el riesgo, abrimos la simulación
            SimulationForm simForm = new SimulationForm(planA, planB, tiempoCiclo);
            simForm.Show();
        }
    }
}