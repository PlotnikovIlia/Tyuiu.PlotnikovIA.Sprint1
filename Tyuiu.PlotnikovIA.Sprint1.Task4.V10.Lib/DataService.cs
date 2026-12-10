using tyuiu.cources.programming.interfaces.Sprint1;

namespace Tyuiu.PlotnikovIA.Sprint1.Task4.V10.Lib
{
    public class DataService : ISprint1Task4V8
    {
        public double Calculate(double x, double y)
        {
            var res = Math.Atan(x) / Math.Exp(y);
            return Math.Round(res, 3);
        }

       
    }
}