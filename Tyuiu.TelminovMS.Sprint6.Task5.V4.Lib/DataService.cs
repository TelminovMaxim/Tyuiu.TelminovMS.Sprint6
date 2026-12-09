using System.Globalization;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.TelminovMS.Sprint6.Task5.V4.Lib
{
    public class DataService : ISprint6Task5V4
    {
        public double[] LoadFromDataFile(string path)
        {
            string[] lines = File.ReadAllLines(path);
            double[] nums = new double[lines.Length];

            int i = 0;
            foreach (string line in lines)
            {
                double num = Convert.ToDouble(line.Trim().Replace('.', ','));
                if (num % 1 == 0)
                {
                    nums[i] = num;
                    i++;
                }
                    
            }
            Array.Resize(ref nums, i);
            return nums;
        }
    }
}
