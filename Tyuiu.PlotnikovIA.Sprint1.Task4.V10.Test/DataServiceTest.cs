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

            double a = Math.PI / 3;
            var res = ds.Calculate(a);

            Assert.AreEqual(2.0, res, 1e-10);
        }
    }
}
