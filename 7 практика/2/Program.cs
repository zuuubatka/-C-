using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Дана строка предложение.Удалить из предложения все слова, 
            //которых символ С встречается три и более раза.
            string result = "";
            string s = "соседская собака с удовольствием ела сосиску";
            Console.WriteLine(s);
            foreach (string d in s.Split(' '))
            {
                int count = 0;
                foreach (char c in d)
                {
                    if (c == 'с')
                        count++;
                }
                if (count < 3)
                    result += d + " ";
            }
            Console.WriteLine(result);
        }
    }
}
