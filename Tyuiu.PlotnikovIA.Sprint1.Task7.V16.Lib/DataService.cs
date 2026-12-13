using tyuiu.cources.programming.interfaces.Sprint1;

namespace Tyuiu.PlotnikovIA.Sprint1.Task7.V16.Lib
{
    public class DataService : ISprint1Task7V16
    {
        public double Calculate(double x)
        {
            double part1 = Math.Sin(Math.Sqrt(x * x));
            double part2 = Math.Cos(x * x) / (3 * x * x * x);
            double part3 = Math.Sin(Math.Sqrt(x * x - 1));

            double z = part1 + part2 - part3;

            return Math.Round(z, 3);
        }
    }
}