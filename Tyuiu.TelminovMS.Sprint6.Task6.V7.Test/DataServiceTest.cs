using Tyuiu.TelminovMS.Sprint6.Task6.V7.Lib;

namespace Tyuiu.TelminovMS.Sprint6.Task6.V7.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void CheckValid()
        {
            string path = Path.Combine(Path.GetTempPath(), "InPutFileTask6V7_Test.txt");
            File.WriteAllLines(path, new[]
            {
                "Первое второе третье четвертое",
                "Один два три",
                "Короткая строка"
            });

            DataService ds = new DataService();
            string res = ds.CollectTextFromFile(path);
            string wait = "третье три";

            File.Delete(path);
            Assert.AreEqual(wait, res);
        }
    }
}
