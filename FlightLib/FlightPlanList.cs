using System;

namespace FlightLib
{
    public class FlightPlanList
    {
        FlightPlan[] vector = new FlightPlan[10];
        int number = 0;

        public int AddFlightPlan(FlightPlan p)
        {
            if (number == 10)
            {
                return -1;
            }
            else
            {
                vector[number] = p;
                number++;
                return 0;
            }
        }

        public FlightPlan GetFlightPlan(int i)
        {
            if (i < 0 || i >= number)
            {
                return null;
            }
            else
            {
                return vector[i];
            }
        }

        public void Mover(double tiempo)
        {
            for (int i = 0; i < number; i++)
            {
                vector[i].Mover(tiempo);
            }
        }

        public void ResetAll()
        {
            for (int i = 0; i < number; i++)
            {
                vector[i].ResetPosition();
            }
        }

        public int GetNum()
        {
            return number;
        }

        public void EscribeConsola()
        {
            for (int i = 0; i < number; i++)
            {
                vector[i].EscribeConsola();
            }
        }
    }
}