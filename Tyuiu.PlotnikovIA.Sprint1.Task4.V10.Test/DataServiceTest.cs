
using Tyuiu.PlotnikovIA.Sprint1.Task4.V10.Lib;

namespace Tyuiu.PlotnikovIA.Sprint1.Task4.V10.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();
            var res = ds.Calculate(4, 0.3);

            Assert.AreEqual(0.982, res);
        }
    }
}
