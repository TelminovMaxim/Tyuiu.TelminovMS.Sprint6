using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.TelminovMS.Sprint6.Task6.V7.Lib
{
    public class DataService : ISprint6Task6V7
    {
        public string CollectTextFromFile(string path)
        {
            string res = "";
            string[] lines = File.ReadAllLines(path);

            for (int i = 0; i < lines.Length; i++)
            {
                string[] words = lines[i].Trim().Split(' ');
                if (words.Length >= 3)
                {
                    res += words[2] + " ";
                }
            }

            return res.Trim();
        }
    }
}
