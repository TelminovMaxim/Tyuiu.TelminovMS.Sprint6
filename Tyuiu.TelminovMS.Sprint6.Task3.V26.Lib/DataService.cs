using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.TelminovMS.Sprint6.Task3.V26.Lib
{
    public class DataService : ISprint6Task3V26
    {
        public int[,] Calculate(int[,] matrix)
        {
            int i = 2;
            for (int j = 0; j < matrix.GetLength(1); j++)
            {
                if (matrix[i, j] % 2 == 0)
                {
                    matrix[i, j] = 0;
                }
            }
            return matrix;
        }
    }
}
