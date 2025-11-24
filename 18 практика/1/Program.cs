using System;
using System.Runtime.InteropServices;

namespace _1
{
    internal class Program
    {
        [DllImport("grapf.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern double Calcul(double x);

        static void Main()
        {
            double x = 1;
            double result = Calcul(x);
            Console.WriteLine($"Значение функции при x = {x}: {result}");
        }
    }
}