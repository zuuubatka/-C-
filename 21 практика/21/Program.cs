using System;
using System.Linq;
using System.Threading.Tasks;

namespace _21
{
internal class Program
{
    static int[,] matrix;
    static int N, M;
    static void Main(string[] args)
    {
        Console.BackgroundColor = ConsoleColor.White;
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.Clear();
        bool m = false;
        while (m == false){
            Console.Write("Введите количество столбцов: ");
            string input = Console.ReadLine();
            if (int.TryParse(input, out M) && M > 0){
                m = true;
            }
            else
                Console.WriteLine("Ошибка: Вводите только положительные целые числа.");
        }
        bool n = false;
        while (n == false){
            Console.Write("Введите количество строк: ");
            string input = Console.ReadLine();
            if (int.TryParse(input, out N) && N > 0){
                n = true;
            }
            else
                Console.WriteLine("Ошибка: Вводите только положительные целые числа.");
        }
        Random rand = new Random();
        matrix = new int[N, M];
        for (int i = 0; i < N; i++){
            for (int j = 0; j < M; j++){
                matrix[i, j] = rand.Next(1, 100);
            }
        }
        Console.WriteLine("Исходная матрица:");
        PrintMatrix(matrix);
        var evenSums = new int[M];
        bool[] hasEven = new bool[M];

        Parallel.For(0, M, j =>
        {
            var evenColumnElements = Enumerable.Range(0, N)
                .Where(i => matrix[i, j] % 2 == 0)
                .ToArray();

            if (evenColumnElements.Length > 0) {
                evenSums[j] = evenColumnElements.Sum(i => matrix[i, j]);
                hasEven[j] = true; 
            }
            else{
                evenSums[j] = int.MaxValue; 
            }
        });

        int minIndex = Array.IndexOf(evenSums, evenSums.Min());
        if (!hasEven[minIndex]) {
            Console.WriteLine("Ошибка: В выбранном столбце нет четных элементов.");
            return;
        }
        int[] tempColumn = new int[N];
        Parallel.For(0, N, i =>
        {
            tempColumn[i] = matrix[i, minIndex];
        });
        Array.Reverse(tempColumn);
        Parallel.For(0, N, i =>
        {
            matrix[i, minIndex] = tempColumn[i];
        });
        Console.WriteLine();
        Console.WriteLine("Измененная матрица:");
        PrintMatrix(matrix);
    }

    static void PrintMatrix(int[,] matrix){
        for (int i = 0; i < N; i++)  {
            for (int j = 0; j < M; j++) {
                Console.Write(matrix[i, j] + "\t");
            }
            Console.WriteLine();
        }
    }
}
}