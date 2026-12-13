using Tyuiu.PlotnikovIA.Sprint1.Task3.V13.Lib;

namespace Tyuiu.PlotnikovIA.Sprint1.Task3.V13.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();

            var res = ds.MultiplyOfDigits(234);

            Assert.AreEqual(24.0, res, 1e-10);
        }
    }
}
