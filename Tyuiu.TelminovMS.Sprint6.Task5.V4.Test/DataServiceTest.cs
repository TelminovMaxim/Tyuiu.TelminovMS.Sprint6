using Tyuiu.TelminovMS.Sprint6.Task5.V4.Lib;

namespace Tyuiu.TelminovMS.Sprint6.Task5.V4.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void CheckValid()
        {
            string path = @"C:\DataSprint6\InPutDataFileTask5V4.txt";

            DataService ds = new DataService();
            double[] res = ds.LoadFromDataFile(path);
            double[] wait = { -1, 3, -1, -3, 0, -5, 6, 7, -7, 8, -8, -9, 10, -10, 0 };

            CollectionAssert.AreEqual(wait, res);
        }
    }
}
