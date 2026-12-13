using Tyuiu.PlotnikovIA.Sprint1.Task6.V15.Lib;

namespace Tyuiu.PlotnikovIA.Sprint1.Task6.V15.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();

            // Букв 5 ("Привет"), знаков 1 ("!")
            var res = ds.CheckLettersCount("Привет!");

            Assert.AreEqual(true, res);
        }

        [TestMethod]
        public void MorePunctuationThanLetters()
        {
            DataService ds = new DataService();

            // Букв 1 ("a"), знаков 3
            var res = ds.CheckLettersCount("a,.;");

            Assert.AreEqual(false, res);
        }
    }
}
