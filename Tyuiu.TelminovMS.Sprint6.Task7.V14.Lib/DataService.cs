using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.TelminovMS.Sprint6.Task7.V14.Lib
{
    public class DataService : ISprint6Task7V14
    {
        public int[,] GetMatrix(string path)
        {
            

            string[] lines = File.ReadAllLines(path);
            int rows = lines.Length;
            int cols = lines[0].Split(';').Length;

            int[,] matrix = new int[rows, cols];

            for (int r = 0; r < rows; r++)
            {
                string[] nums = lines[r].Split(';');
                for (int c = 0; c < cols; c++)
                {
                    int val = int.Parse(nums[c]);
                    if (r == 1 && val % 2 == 0)
                    {
                        val = 44;
                    }
                    matrix[r, c] = val;
                }
            }

            return matrix;
        }
    }
}
