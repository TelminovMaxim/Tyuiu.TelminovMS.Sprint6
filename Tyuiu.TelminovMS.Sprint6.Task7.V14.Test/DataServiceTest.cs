using Tyuiu.TelminovMS.Sprint6.Task7.V14.Lib;

namespace Tyuiu.TelminovMS.Sprint6.Task7.V14.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void CheckValid()
        {
            string path = Path.Combine(Path.GetTempPath(), "TestTask7V14.csv");
            File.WriteAllText(path, "1;2;3\n4;5;6\n7;8;9");

            DataService ds = new DataService();
            int[,] res = ds.GetMatrix(path);

            int[,] wait = new int[3, 3]
            {
                { 1, 2, 3 },
                { 44, 5, 44 },
                { 7, 8, 9 }
            };

            CollectionAssert.AreEqual(wait, res);
            File.Delete(path);
        }
    }
}
