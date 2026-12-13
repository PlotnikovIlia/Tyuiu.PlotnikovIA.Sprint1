using Tyuiu.PlotnikovIA.Sprint1.Task2.V12.Lib;

namespace Tyuiu.PlotnikovIA.Sprint1.Task2.V12
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #1 | Выполнил: Плотников И. А. | НТм25-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #1                                                               *");
            Console.WriteLine("* Тема: Базовые навыки работы в С#                                        *");
            Console.WriteLine("* Задание #2                                                              *");
            Console.WriteLine("* Вариант #12                                                             *");
            Console.WriteLine("* Выполнил: Плотников Илья Алексеевич | НТм25-1                           *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Известны длины стороны параллелепипеда.                                 *");
            Console.WriteLine("* Вычислить объем параллелепипеда.                                        *");
            Console.WriteLine("*                                                                         *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            Console.WriteLine("Введите длину параллелепипеда:");
            var lengthStr = Console.ReadLine();
            if (lengthStr is null)
            {
                Console.WriteLine("Введите нормально в следующий раз");
                return;
            }
            var length = Convert.ToInt32(lengthStr);

            Console.WriteLine("Введите ширину параллелепипеда:");
            var widthStr = Console.ReadLine();
            if (widthStr is null)
            {
                Console.WriteLine("Введите нормально в следующий раз");
                return;
            }
            var width = Convert.ToInt32(widthStr);

            Console.WriteLine("Введите высоту параллелепипеда:");
            var heightStr = Console.ReadLine();
            if (heightStr is null)
            {
                Console.WriteLine("Введите нормально в следующий раз");
                return;
            }
            var height = Convert.ToInt32(heightStr);

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            Console.WriteLine(ds.CalculateParallelepipedVolume(length, width, height));

            Console.Read();
        }
    }
}