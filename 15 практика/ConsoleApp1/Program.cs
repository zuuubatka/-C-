using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static int[,] matrix;
        static int N=3;
        static int M = 3;
        static void Main(string[] args)
        {
            Random rand = new Random();
            matrix = new int[N, M];
            for (int i = 0; i < N; i++)
            {
                for (int j = 0; j < M; j++)
                {
                    matrix[i, j] = rand.Next(1, 100);
                }
            }
            Console.WriteLine("Исходная матрица:");
            PrintMatrix(matrix);

            Thread[] threads = new Thread[N];
            for (int i = 0; i < N; i++)
            {
                threads[i] = new Thread(ProcessRow);
                threads[i].Name = "Поток № " + Convert.ToInt32(i + 1);
                threads[i].Priority = ThreadPriority.Normal;
                threads[i].Start(i);
            }

            foreach (var thread in threads)
            {
                thread.Join();
            }



        }
        static void ProcessRow(object rowIndexObj)
        {
            
            int rowIndex = (int)rowIndexObj;
            
            
                int count = 0;
                for (int j = 0; j < M; j++)
                {
                    if (matrix[rowIndex, j] %2 != 0)
                        count++;
                }
                Console.WriteLine($"Поток {Thread.CurrentThread.Name} обрабатывает строку {rowIndex + 1}");
                Console.WriteLine($"Количество нечетных элементов в строке {rowIndex + 1}: {count}");

           
            
            
            
           
        }
        static void PrintMatrix(int[,] matrix)
        {
            for (int i = 0; i < N; i++)
            {
                for (int j = 0; j < M; j++)
                {
                    Console.Write(matrix[i, j] + "\t");
                }
                Console.WriteLine();
            }
        }
    }
}
