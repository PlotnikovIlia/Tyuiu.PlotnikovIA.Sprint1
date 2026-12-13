using tyuiu.cources.programming.interfaces.Sprint1;

namespace Tyuiu.PlotnikovIA.Sprint1.Task2.V12.Lib
{
    public class DataService : ISprint1Task2V12
    {
        public int CalculateParallelepipedVolume(int length, int width, int height)
        {
            return length * width * height;
        }
    }
}