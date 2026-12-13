using Tyuiu.PlotnikovIA.Sprint1.Task2.V12.Lib;

namespace Tyuiu.PlotnikovIA.Sprint1.Task2.V12.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();

            var res = ds.CalculateParallelepipedVolume(2, 3, 4);

            Assert.AreEqual(24, res);
        }
    }
}
