using Tyuiu.PlotnikovIA.Sprint1.Task1.V29.Lib;

namespace Tyuiu.PlotnikovIA.Sprint1.Task1.V29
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
            Console.WriteLine("* Задание #1                                                              *");
            Console.WriteLine("* Вариант #29                                                             *");
            Console.WriteLine("* Выполнил: Плотников Илья Алексеевич | НТм25-1                           *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Написать программу, которая запрашивает у пользователя исходные данные, *");
            Console.WriteLine("* вычисляет результат по формуле a*b*c/(a+b+c) и печатает его на экране.  *");
            Console.WriteLine("*                                                                         *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            Console.WriteLine("Введите a:");
            var aStr = Console.ReadLine();
            if (aStr is null)
            {
                Console.WriteLine("Введите нормально в следующий раз");
                return;
            }

            aStr = aStr.Replace(".", ",");
            var a = Convert.ToDouble(aStr);

            Console.WriteLine("Введите b:");
            var bStr = Console.ReadLine();
            if (bStr is null)
            {
                Console.WriteLine("Введите нормально в следующий раз");
                return;
            }

            bStr = bStr.Replace(".", ",");
            var b = Convert.ToDouble(bStr);

            Console.WriteLine("Введите c:");
            var cStr = Console.ReadLine();
            if (cStr is null)
            {
                Console.WriteLine("Введите нормально в следующий раз");
                return;
            }

            cStr = cStr.Replace(".", ",");
            var c = Convert.ToDouble(cStr);

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            Console.WriteLine(ds.Calculate(a, b, c));

            Console.Read();
        }
    }
}