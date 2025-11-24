using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace _15
{
    internal class Program
    {
        static int[,] matrix;
        static int N, M;
        static object lockObject = new object(); 

        static void Main(string[] args)
        {
            Console.BackgroundColor = ConsoleColor.White;
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.Clear();
            Console.Write("Введите количество строк: ");
            N = int.Parse(Console.ReadLine());
            Console.Write("Введите количество столбцов: ");
            M = int.Parse(Console.ReadLine());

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

            Console.WriteLine("Измененная матрица:");
            PrintMatrix(matrix);
        }

        static void ProcessRow(object rowIndexObj)
        {
            int rowIndex = (int)rowIndexObj;
            Console.WriteLine($"Поток {Thread.CurrentThread.Name} обрабатывает строку {rowIndex + 1}");
            int minEvenSumColumn = -1;
            int minEvenSum = int.MaxValue;

            for (int j = 0; j < M; j++)
            {
                int evenSum = 0;
                for (int i = 0; i < N; i++)
                {
                    if (matrix[i, j] % 2 == 0)
                    {
                        evenSum += matrix[i, j];
                    }
                }

                if (evenSum < minEvenSum)
                {
                    minEvenSum = evenSum;
                    minEvenSumColumn = j;
                }
            }

            if (minEvenSumColumn != -1)
            {
                lock (lockObject) 
                {
                    for (int i = 0; i < N / 2; i++)
                    {
                        int temp = matrix[i, minEvenSumColumn];
                        matrix[i, minEvenSumColumn] = matrix[N - 1 - i, minEvenSumColumn];
                        matrix[N - 1 - i, minEvenSumColumn] = temp;
                    }
                }
            }
            Console.WriteLine($"Поток {Thread.CurrentThread.Name} завершил обработку строки {rowIndex + 1}");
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
