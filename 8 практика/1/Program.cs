using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.IO; 

namespace _1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.BackgroundColor = ConsoleColor.White;
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.Clear();
            string filePath = "1.txt"; 
            string s = File.ReadAllText(filePath);
            Console.WriteLine("Исходный текст:");
            Console.WriteLine(s);
            Console.WriteLine("Текст после преобразования:");

            string s1 = Regex.Replace(s, @"\.\s?\w", gh);
            // \. точка, \s пробел, \w буква
            Console.WriteLine(s1);
        }

        static string gh(Match n)
        {
            return n.Value.ToUpper();
        }
    }
}
