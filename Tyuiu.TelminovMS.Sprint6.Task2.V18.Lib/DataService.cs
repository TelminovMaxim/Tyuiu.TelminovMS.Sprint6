using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.TelminovMS.Sprint6.Task2.V18.Lib
{
    public class DataService : ISprint6Task2V18
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            double[] matrix = new double[stopValue - startValue + 1];
            int i = 0;

            for(int x = startValue; x <= stopValue; x++)
            {
                if (4 * x - 0.5 == 0)
                {
                    matrix[i] = 0;
                }
                else
                {
                    matrix[i] = Math.Round(((3 * Math.Cos(x)) / (4 * x - 0.5) + Math.Sin(x) - 5 * x - 2), 2);
                }
                i++;
            }
            return matrix;
        }
    }
}
