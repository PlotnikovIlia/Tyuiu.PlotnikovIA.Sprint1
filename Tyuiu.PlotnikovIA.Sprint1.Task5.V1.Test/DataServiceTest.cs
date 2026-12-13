using Tyuiu.PlotnikovIA.Sprint1.Task5.V1.Lib;

namespace Tyuiu.PlotnikovIA.Sprint1.Task5.V1.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();

            // Точки (0, 0) и (3, 4): расстояние = 5
            var res = ds.DistanceBetweenDots(0, 0, 3, 4);

            Assert.AreEqual(5, res);
        }
    }
}