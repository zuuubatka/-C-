using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Перед предложением, содержащим слово, являющееся первым
            // словом по алфавиту во всем тексте, вставить строку «First word!». 
            string s = "сегодня солнечный день, и я планирую прогуляться в парке";
            string first1 = "";
            int find=-1;
            int m=35;
            int n;
            foreach (string word in s.Split(' '))
            {
                char first = word[0];
                if (first >= 'а' && first <= 'я')
                {
                    n = first - 'а' + 1;
                    if (n < m)
                    {
                        n = m;
                        first1 = word;
                        find = s.IndexOf(first);
                    }
                }

            }
            s = s.Insert(find, " First word! ");
            Console.WriteLine(s);
        }
    }
}
