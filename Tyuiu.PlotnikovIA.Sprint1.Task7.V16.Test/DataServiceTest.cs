using Tyuiu.PlotnikovIA.Sprint1.Task7.V16.Lib;

namespace Tyuiu.PlotnikovIA.Sprint1.Task7.V16.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();

            var res = ds.Calculate(2.0);

            // z = sin(sqrt(4)) + cos(4)/(3*8) - sin(sqrt(3))
            // = sin(2) + cos(4)/24 - sin(1.7320508075688772)
            Assert.AreEqual(-0.685, res, 1e-3);
        }
    }
}
