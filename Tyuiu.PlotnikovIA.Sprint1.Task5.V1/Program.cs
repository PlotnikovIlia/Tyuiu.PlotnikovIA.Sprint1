using Tyuiu.PlotnikovIA.Sprint1.Task5.V1.Lib;

namespace Tyuiu.PlotnikovIA.Sprint1.Task5.V1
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
            Console.WriteLine("* Задание #5                                                              *");
            Console.WriteLine("* Вариант #1                                                              *");
            Console.WriteLine("* Выполнил: Плотников Илья Алексеевич | НТм25-1                           *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Найти расстояние между двумя точками с заданными координатами (x, y).   *");
            Console.WriteLine("* Ответ привести к целому с помощью класса Convert.                       *");
            Console.WriteLine("*                                                                         *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            Console.WriteLine("Введите x1:");
            var x1Str = Console.ReadLine();
            if (x1Str is null)
            {
                Console.WriteLine("Введите нормально в следующий раз");
                return;
            }
            x1Str = x1Str.Replace(".", ",");
            var x1 = Convert.ToDouble(x1Str);

            Console.WriteLine("Введите y1:");
            var y1Str = Console.ReadLine();
            if (y1Str is null)
            {
                Console.WriteLine("Введите нормально в следующий раз");
                return;
            }
            y1Str = y1Str.Replace(".", ",");
            var y1 = Convert.ToDouble(y1Str);

            Console.WriteLine("Введите x2:");
            var x2Str = Console.ReadLine();
            if (x2Str is null)
            {
                Console.WriteLine("Введите нормально в следующий раз");
                return;
            }
            x2Str = x2Str.Replace(".", ",");
            var x2 = Convert.ToDouble(x2Str);

            Console.WriteLine("Введите y2:");
            var y2Str = Console.ReadLine();
            if (y2Str is null)
            {
                Console.WriteLine("Введите нормально в следующий раз");
                return;
            }
            y2Str = y2Str.Replace(".", ",");
            var y2 = Convert.ToDouble(y2Str);

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            Console.WriteLine(ds.DistanceBetweenDots(x1, y1, x2, y2));

            Console.Read();
        }
    }
}