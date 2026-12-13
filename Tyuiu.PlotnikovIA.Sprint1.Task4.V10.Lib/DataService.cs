using tyuiu.cources.programming.interfaces.Sprint1;

namespace Tyuiu.PlotnikovIA.Sprint1.Task4.V10.Lib
{
    public class DataService : ISprint1Task4V10
    {
        public double Calculate(double a)
        {
            double sin = Math.Sin(a);
            double result = (1 + Math.Cos(a)) / (sin * sin);

            return Math.Round(result, 3);
        }
    }
}