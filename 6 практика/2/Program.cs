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
            //Заменить все положительные элементы вещественного массива
            //значением максимального отрицательного элемента. 
            double[] two = { 4.67, 7.6, 7, 0.78, -2.52, -1, 2 };
            double min = two[1];
            for (int i = 0; i < two.Length; i++)
            {
                if (two[i] < min)
                    min = two[i];
                
            }
            for (int i = 0; i < two.Length; i++)
            {
                if (two[i] > 0)
                    two[i] = min;
                Console.WriteLine(two[i]);
            }

        }
    }
}
