using tyuiu.cources.programming.interfaces.Sprint1;

namespace Tyuiu.PlotnikovIA.Sprint1.Task3.V13.Lib
{
    public class DataService : ISprint1Task3V13
    {
        public double MultiplyOfDigits(double number)
        {
            int n = (int)number;

            int hundreds = n / 100;
            int tens = (n / 10) % 10;
            int units = n % 10;

            double product = hundreds * tens * units;

            return Math.Round(product, 3);
        }
    }
}