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
            Colection collection = new Colection();
            Collection input = collection.Input;
            Collection displayall = collection.DisplayAll;
            CollectionNum remove = collection.Remove;
            CollectionNum displayone = collection.DisplayOne;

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
            }


            Console.BackgroundColor = ConsoleColor.White;
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.Clear();
            OP word = new OP("Иванов", 2020, 2, YN.да, YN.нет, YN.да);
            word.DisplayOP();
            OP clonword = (OP)word.Clone();
            clonword.version = 3;
            Console.WriteLine("Клонированный объект");
            clonword.DisplayOP();
            NP type = new NP("Воскресенский", 2005, 5, "Биология", YN.да, R.платное);
            type.DisplayOP();
            GP ras = new GP("Равданская", 2025, 1, "Детектив", 16, YN.да);
            ras.DisplayOP();
        }
    }
}
