using tyuiu.cources.programming.interfaces.Sprint1;

namespace Tyuiu.PlotnikovIA.Sprint1.Task6.V15.Lib
{
    public class DataService : ISprint1Task6V15
    {
        public bool CheckLettersCount(string value)
        {
            int letters = 0;
            int punctuation = 0;

            foreach (char ch in value)
            {
                if (char.IsLetter(ch))
                {
                    letters++;
                }
                else if (char.IsPunctuation(ch))
                {
                    punctuation++;
                }
            }

            return letters > punctuation;
        }
    }
}