using Tyuiu.TelminovMS.Sprint6.Task4.V15.Lib;

namespace Tyuiu.TelminovMS.Sprint6.Task4.V15.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void CheckValid()
        {
            DataService ds = new DataService();

            int startValue = -5;
            int stopValue = 5;

            int len = stopValue - startValue + 1;
            double[] wait = new double[len];

            wait[0] = 3.30;
            wait[1] = -12.37;
            wait[2] = -14.02;
            wait[3] = -5.57;
            wait[4] = 0.65;
            wait[5] = 0.00;
            wait[6] = -0.65;
            wait[7] = 5.57;
            wait[8] = 14.02;
            wait[9] = 12.37;
            wait[10] = -3.30;

            double[] res = ds.GetMassFunction(startValue, stopValue);
            CollectionAssert.AreEqual(wait, res);
        }
    }
}
