using System;

namespace FlightLib
{
    public class FlightPlan
    {
        string id;
        Position currentPosition;
        Position initialPosition;
        Position finalPosition;
        double velocidad;

        public FlightPlan(string id, double cpx, double cpy, double fpx, double fpy, double velocidad)
        {
            this.id = id;
            this.currentPosition = new Position(cpx, cpy);
            this.initialPosition = new Position(cpx, cpy);
            this.finalPosition = new Position(fpx, fpy);
            this.velocidad = velocidad;
        }

        public void SetVelocidad(double velocidad)
        {
            this.velocidad = velocidad;
        }

        public void ResetPosition()
        {
            this.currentPosition = new Position(this.initialPosition.GetX(), this.initialPosition.GetY());
        }

        public void Mover(double tiempo)
        {
            double distancia = tiempo * this.velocidad / 60;
            double hipotenusa = Math.Sqrt((finalPosition.GetX() - currentPosition.GetX()) * (finalPosition.GetX() - currentPosition.GetX()) + (finalPosition.GetY() - currentPosition.GetY()) * (finalPosition.GetY() - currentPosition.GetY()));

            if (hipotenusa > 0)
            {
                double coseno = (finalPosition.GetX() - currentPosition.GetX()) / hipotenusa;
                double seno = (finalPosition.GetY() - currentPosition.GetY()) / hipotenusa;

                double x = currentPosition.GetX() + distancia * coseno;
                double y = currentPosition.GetY() + distancia * seno;

                Position nextPosition = new Position(x, y);

                if (currentPosition.Distancia(nextPosition) < hipotenusa)
                    currentPosition = nextPosition;
                else
                    currentPosition = finalPosition;
            }
        }

        public bool Destino()
        {
            return (currentPosition.GetX() == finalPosition.GetX() && currentPosition.GetY() == finalPosition.GetY());
        }

        public bool Conflicto(FlightPlan b, double distanciaSeguridad)
        {
            return (this.currentPosition.Distancia(b.currentPosition) < distanciaSeguridad);
        }

        public bool PredictConflict(FlightPlan b, double distanciaSeguridad, double cycleTime)
        {
            Position tempPosA = new Position(this.currentPosition.GetX(), this.currentPosition.GetY());
            Position tempPosB = new Position(b.currentPosition.GetX(), b.currentPosition.GetY());

            FlightPlan virtualA = new FlightPlan(this.id, tempPosA.GetX(), tempPosA.GetY(), this.finalPosition.GetX(), this.finalPosition.GetY(), this.velocidad);
            FlightPlan virtualB = new FlightPlan(b.id, tempPosB.GetX(), tempPosB.GetY(), b.finalPosition.GetX(), b.finalPosition.GetY(), b.velocidad);

            while (!virtualA.Destino() || !virtualB.Destino())
            {
                virtualA.Mover(cycleTime);
                virtualB.Mover(cycleTime);
                if (virtualA.Conflicto(virtualB, distanciaSeguridad))
                    return true;
            }
            return false;
        }

        public Position GetCurrentPosition()
        {
            return currentPosition;
        }

        public string GetId()
        {
            return id;
        }

        public Position GetFinalPosition()
        {
            return finalPosition;
        }

        public double GetVelocidad()
        {
            return velocidad;
        }

        public string GetDatos()
        {
            return $"ID: {this.id}\nPosición: ({this.currentPosition.GetX():F2}, {this.currentPosition.GetY():F2})\nVelocidad: {this.velocidad:F2}";
        }

        public void EscribeConsola()
        {
            Console.WriteLine("******************************");
            Console.WriteLine("Datos del vuelo: ");
            Console.WriteLine("Identificador: {0}", id);
            Console.WriteLine("Velocidad: {0:F2}", velocidad);
            Console.WriteLine("Posición actual: ({0:F2};{1:F2})", currentPosition.GetX(), currentPosition.GetY());
            if (this.Destino())
                Console.WriteLine("El vuelo ha llegado a su destino");
            Console.WriteLine("******************************");
        }

        public double DistanciaA(FlightPlan otro)
        {
            return this.currentPosition.Distancia(otro.currentPosition);
        }
    }
}