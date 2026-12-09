using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.TelminovMS.Sprint6.Task1.V5.Lib
{
    public class DataService : ISprint6Task1V5
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            double[] matrix = new double[stopValue - startValue + 1];
            int i = 0;

            for (int x = startValue; x <= stopValue; x++)
            {
                if (2 == 0)
                {
                    matrix[i] = 0;
                }
                else
                { 
                    matrix[i] = Math.Round((Math.Sin(x) + (Math.Cos(2 * x) / 2.0) - 1.5 * x), 2);
                }
                i++;
            }
            return matrix;
        }
    }
}
