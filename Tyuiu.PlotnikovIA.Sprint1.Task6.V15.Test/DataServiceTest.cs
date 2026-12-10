
using Tyuiu.PlotnikovIA.Sprint1.Task6.V1.Lib;

namespace Tyuiu.PlotnikovIA.Sprint1.Task6.V1.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();
            var res = ds.DeleteLastLetter("hello world");

            Assert.AreEqual("hell worl", res);
        }
    }
}
