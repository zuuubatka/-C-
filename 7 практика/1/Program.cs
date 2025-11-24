using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Дана строка. Если ее длина больше 10, то оставить в строке только
            //первые 6 символов, иначе дополнить строку символами 'o' до длины 12.

            Console.WriteLine("Введите строку:");
            string s = Console.ReadLine();
            if (s.Length > 10)
            {
                Console.WriteLine(s.Remove(6));
            }
            if (s.Length < 10)
            {
                Console.WriteLine(s.PadRight(12,'о'));
            }
        }
    }
}
