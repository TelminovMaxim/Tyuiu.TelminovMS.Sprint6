using Tyuiu.TelminovMS.Sprint6.Task0.V28.Lib;

namespace Tyuiu.TelminovMS.Sprint6.Task0.V28.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void CheckValid()
        {
            DataService ds = new DataService();

            int x = 1;
            double res = ds.Calculate(x);
            double wait = 7.37;
            Assert.AreEqual(wait, res);

        }
    }
}
