using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public delegate void Collection();
    public delegate void CollectionNum(int num);
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.BackgroundColor = ConsoleColor.White;
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.Clear();
            Colection collection = new Colection();
            OP word = new OP("Иванов", 2020, 2, YN.да, YN.нет, YN.да);
            collection.Add(word);
            NP type = new NP("Воскресенский", 2005, 5, "Биология", YN.да, R.платное);
            collection.Add(type);
            GP ras = new GP("Равданская", 2025, 1, "Детектив", 16, YN.да);
            collection.Add(ras);
            Collection input = collection.Input;
            
            Collection displayall = collection.DisplayAll;
            CollectionNum remove = collection.Remove;
            CollectionNum displayone = collection.DisplayOne;
            while (true)
            {
                Console.WriteLine("Введите номер: \n" +
                "1 - ввод элемента, \n" +
                "2 - вывод всех элементов, \n" +
                "3 - вывести элемент по номеру, \n" +
                "4 - удалить элемент по номеру");
            int i = int.Parse(Console.ReadLine());
            
                switch (i)
                {
                    case 1:
                        input();
                        break;
                    case 2:
                        displayall();
                        break;
                    case 3:
                        Console.WriteLine("Введите номер который вывести: ");
                        int n = int.Parse(Console.ReadLine());
                        displayone(n);
                        break;
                    case 4:
                        Console.WriteLine("Введите номер который удалить: ");
                        n = int.Parse(Console.ReadLine());
                        remove(n);
                        break;
                }
            }
        }
    }
}
