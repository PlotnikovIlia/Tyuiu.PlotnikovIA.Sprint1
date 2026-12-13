using Tyuiu.PlotnikovIA.Sprint1.Task1.V29.Lib;

namespace Tyuiu.PlotnikovIA.Sprint1.Task1.V29.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();

            var res = ds.Calculate(1, 2, 3);

            Assert.AreEqual(1.0, res, 1e-10);
        }
    }
}