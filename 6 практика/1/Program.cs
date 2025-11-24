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
            //В целочисленном массиве уменьшить все элементы с четным
            //значением, в два раза.
            int[] one = { 1, 2, 3, 4, 5, 7, 6, 3, 2};
            for (int i=0; i<one.Length; i++)
            {
                if (one[i] % 2 == 0)
                {
                    one[i] = one[i] * 2;
                    Console.WriteLine(one[i]);
                }
                else
                    Console.WriteLine(one[i]);
            }

     
            
        }
    }
}
