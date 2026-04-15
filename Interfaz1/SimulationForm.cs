using System;
using System.Drawing;
using System.Windows.Forms;
using FlightLib;

namespace Interfaz1
{
    public partial class SimulationForm : Form
    {
        FlightPlan planA;
        FlightPlan planB;
        double tiempoCiclo;
        double distanciaSeguridad = 20;
        System.Windows.Forms.Timer timerSimulacion;

        public SimulationForm(FlightPlan a, FlightPlan b, double t)
        {
            InitializeComponent();
            planA = a;
            planB = b;
            this.tiempoCiclo = t;
            this.Paint += SimulationForm_Paint;

            timerSimulacion = new System.Windows.Forms.Timer();
            timerSimulacion.Interval = 100;
            timerSimulacion.Tick += TimerSimulacion_Tick;
        }

        private void SimulationForm_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            g.DrawRectangle(Pens.Black, 20, 20, 500, 400);

            Pen penTrayectoria = new Pen(Color.Gray, 1);
            penTrayectoria.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;

            if (planA != null)
            {
                float origenAX = 20 + (float)planA.GetCurrentPosition().GetX();
                float origenAY = 20 + (float)planA.GetCurrentPosition().GetY();
                float destinoAX = 20 + (float)planA.GetFinalPosition().GetX();
                float destinoAY = 20 + (float)planA.GetFinalPosition().GetY();

                g.DrawLine(penTrayectoria, origenAX, origenAY, destinoAX, destinoAY);

                int x1 = 20 + (int)planA.GetCurrentPosition().GetX();
                int y1 = 20 + (int)planA.GetCurrentPosition().GetY();

                g.FillEllipse(Brushes.Blue, x1 - 5, y1 - 5, 10, 10);
                float dA = (float)distanciaSeguridad;

                float leftA = x1 - dA;
                float topA = y1 - dA;
                float diametroA = 2 * dA;

                g.DrawEllipse(Pens.Black, leftA, topA, diametroA, diametroA);
                g.DrawString(planA.GetId(), this.Font, Brushes.Blue, x1 + 12, y1);
            }

            if (planB != null)
            {
                float origenBX = 20 + (float)planB.GetCurrentPosition().GetX();
                float origenBY = 20 + (float)planB.GetCurrentPosition().GetY();
                float destinoBX = 20 + (float)planB.GetFinalPosition().GetX();
                float destinoBY = 20 + (float)planB.GetFinalPosition().GetY();

                g.DrawLine(penTrayectoria, origenBX, origenBY, destinoBX, destinoBY);

                int x2 = 20 + (int)planB.GetCurrentPosition().GetX();
                int y2 = 20 + (int)planB.GetCurrentPosition().GetY();

                g.FillEllipse(Brushes.Red, x2 - 5, y2 - 5, 10, 10);
                float dB = (float)distanciaSeguridad;

                float leftB = x2 - dB;
                float topB = y2 - dB;
                float diametroB = 2 * dB;

                g.DrawEllipse(Pens.Black, leftB, topB, diametroB, diametroB);
                g.DrawString(planB.GetId(), this.Font, Brushes.Red, x2 + 12, y2);
            }
        }

        private void btnAvanzar_Click(object sender, EventArgs e)
        {
            if (planA != null)
            {
                planA.Mover(tiempoCiclo);
            }

            if (planB != null)
            {
                planB.Mover(tiempoCiclo);
            }

            this.Invalidate();
        }

        private void SimulationForm_Load(object sender, EventArgs e)
        {
        }

        private void SimulationForm_MouseClick(object sender, MouseEventArgs e)
        {
            if (planA != null)
            {
                double avionAX = 20 + planA.GetCurrentPosition().GetX();
                double avionAY = 20 + planA.GetCurrentPosition().GetY();

                double distanciaA = Math.Sqrt(Math.Pow(e.X - avionAX, 2) + Math.Pow(e.Y - avionAY, 2));

                if (distanciaA < 15)
                {
                    MessageBox.Show(planA.GetDatos(), "Información Avión A", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
            }

            if (planB != null)
            {
                double avionBX = 20 + planB.GetCurrentPosition().GetX();
                double avionBY = 20 + planB.GetCurrentPosition().GetY();

                double distanciaB = Math.Sqrt(Math.Pow(e.X - avionBX, 2) + Math.Pow(e.Y - avionBY, 2));

                if (distanciaB < 15)
                {
                    MessageBox.Show(planB.GetDatos(), "Información Avión B", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void TimerSimulacion_Tick(object sender, EventArgs e)
        {
            if (planA != null)
                planA.Mover(tiempoCiclo);

            if (planB != null)
                planB.Mover(tiempoCiclo);

            if (planA != null && planB != null)
            {
                if (planA.Conflicto(planB, distanciaSeguridad))
                {
                    timerSimulacion.Stop();

                    MessageBox.Show("Pérdida de separación entre "
                        + planA.GetId() + " y " + planB.GetId(),
                        "ALERTA",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }

            this.Invalidate();
        }

        private bool HabraConflicto()
        {
            double tiempo = 0;
            double tiempoMax = 1000;
            double dt = 1;

            FlightPlan copiaA = new FlightPlan(
                planA.GetId(),
                planA.GetCurrentPosition().GetX(),
                planA.GetCurrentPosition().GetY(),
                planA.GetFinalPosition().GetX(),
                planA.GetFinalPosition().GetY(),
                planA.GetVelocidad()
            );

            FlightPlan copiaB = new FlightPlan(
                planB.GetId(),
                planB.GetCurrentPosition().GetX(),
                planB.GetCurrentPosition().GetY(),
                planB.GetFinalPosition().GetX(),
                planB.GetFinalPosition().GetY(),
                planB.GetVelocidad()
            );

            while (tiempo < tiempoMax)
            {
                copiaA.Mover(dt);
                copiaB.Mover(dt);

                if (copiaA.Conflicto(copiaB, distanciaSeguridad))
                    return true;

                tiempo += dt;
            }

            return false;
        }

        private void ResolverConflicto()
        {
            double velocidadOriginalA = planA.GetVelocidad();
            double velocidadOriginalB = planB.GetVelocidad();

            double paso = 0.5;

            for (double v = velocidadOriginalA * 0.5; v <= velocidadOriginalA * 1.5; v += paso)
            {
                planA.SetVelocidad(v);

                if (!HabraConflicto())
                {
                    MessageBox.Show($"Velocidad de {planA.GetId()} ajustada a {v:F2}");
                    return;
                }
            }

            planA.SetVelocidad(velocidadOriginalA);

            for (double v = velocidadOriginalB * 0.5; v <= velocidadOriginalB * 1.5; v += paso)
            {
                planB.SetVelocidad(v);

                if (!HabraConflicto())
                {
                    MessageBox.Show($"Velocidad de {planB.GetId()} ajustada a {v:F2}");
                    return;
                }
            }

            planB.SetVelocidad(velocidadOriginalB);

            MessageBox.Show("No se pudo resolver el conflicto automáticamente");
        }

        private void btnIniciar_Click(object sender, EventArgs e)
        {
            if (HabraConflicto())
            {
                DialogResult resultado = MessageBox.Show(
                    "Los vuelos entrarán en conflicto.\n¿Deseas resolverlo automáticamente?",
                    "Conflicto detectado",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (resultado == DialogResult.Yes)
                {
                    ResolverConflicto();
                    MessageBox.Show("Conflicto resuelto modificando la velocidad");
                }
            }
            timerSimulacion.Start();
        }

        private void btnDetener_Click(object sender, EventArgs e)
        {
            timerSimulacion.Stop();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FormDatos f = new FormDatos(planA, planB, this);
            f.Show();
        }

        private void btnConflicto_Click(object sender, EventArgs e)
        {
            if (HabraConflicto())
            {
                MessageBox.Show("Los vuelos entrarán en conflicto");
            }
            else
            {
                MessageBox.Show("No habrá conflicto");
            }
        }

        public void ReiniciarSimulacionPorCambioVelocidad()
        {
            timerSimulacion.Stop();
            planA.ResetPosition();
            planB.ResetPosition();
            this.Invalidate();
            timerSimulacion.Start();
        }
    }
}