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
            //Дан двумерный массив.Первый нечетный элемент каждой строки
            //удвоить(предполагается, что в каждой строке есть нечетный элемент).
            //Последний нулевой элемент каждого столбца заменить на число 100
            //(предполагается, что в каждом столбце есть нулевой элемент).
            int[,] tr =
            {
                {2, 5, 10, 0, 0},
                {1, 4, 0, 5, 0},
                {0, 0, 2, 4, 5}
            };
            for (int i = 0; i < tr.GetLength(0); i++)
            {
                bool a = false;
                bool b = false;
                for (int j = 0; j < tr.GetLength(1); j++)
                {
                    if (a == false)
                    {
                        if (tr[i,j] %2!=0)
                        {
                            a = true;
                            tr[i,j] = tr[i, j]*2;
                        }
                    }
                }


                    for (int j = tr.GetLength(1)-1; j >= 0 ; j--)
                    {
                    if (b == false)
                    {
                        if (tr[i, j] == 0)
                        {
                            b = true;
                            tr[i, j] = 100;
                        }
                    }
                   


                }

            }

            for (int i = 0; i < tr.GetLength(0); i++) { 
                for (int j = 0; j < tr.GetLength(1); j++)
                {
                    Console.Write(tr[i, j]);
                    Console.Write(" ");
                }
                Console.WriteLine(" ");
            }
        }
    }
}
