using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2
{
    internal class Program
    {
        static void Main(string[] args){
            Console.BackgroundColor = ConsoleColor.White;
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.Clear();
            StreamReader reader = new StreamReader("num.txt");
            string line;
            double s = 0;
            double count = 0;
            while ((line = reader.ReadLine()) != null){
                double x = Convert.ToDouble(line);
                s += x;
                count++;
                Console.WriteLine(x);
            }
            double sr = s / count;
            Console.WriteLine();
            Console.WriteLine(sr);
            Console.WriteLine();

            StreamReader reader1 = new StreamReader("num.txt");
            while ((line = reader1.ReadLine()) != null){
                double x = Convert.ToDouble(line);
                if (x < sr)
                    x = x * 2;
                Console.WriteLine(x);
            }
        }
    }
}
