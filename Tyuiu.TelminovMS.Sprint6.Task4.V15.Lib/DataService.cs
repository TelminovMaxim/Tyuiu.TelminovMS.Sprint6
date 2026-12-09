using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.TelminovMS.Sprint6.Task4.V15.Lib
{
    public class DataService : ISprint6Task4V15
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            double[] mass = new double[stopValue - startValue + 1];
            int i = 0;

            for (int x = startValue; x <= stopValue; x++)
            {
                double y = Math.Sin(x) + (2.0 * x) / 3.0 - Math.Cos(x) * 4.0 * x;
                mass[i] = Math.Round(y, 2);
                i++;
            }
            return mass;
        }
    }
}
