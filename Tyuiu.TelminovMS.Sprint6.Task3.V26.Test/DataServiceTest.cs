using Tyuiu.TelminovMS.Sprint6.Task3.V26.Lib;

namespace Tyuiu.TelminovMS.Sprint6.Task3.V26.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void CheckValid()
        {
            DataService ds = new DataService();

            int[,] matrix = new int[5, 5]
            {
                {  16,  19,  17,   2,   8 },
                { -17,   8, -17,  -8,   1 },
                {  -7,  17,  -2,   1,  -3 },
                { -12,   0, -17,  15,   6 },
                {  17,  -6, -17,  18, -19 }
            };

            int[,] wait = new int[5, 5]
            {
                {  16,  19,  17,   2,   8 },
                { -17,   8, -17,  -8,   1 },
                {  -7,  17,   0,   1,  -3 },
                { -12,   0, -17,  15,   6 },
                {  17,  -6, -17,  18, -19 }
            };

            int[,] res = ds.Calculate(matrix);
            CollectionAssert.AreEqual(wait, res);
        }
    }
}
