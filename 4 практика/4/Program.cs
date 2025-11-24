using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4
{

internal class Program
{
static void Main(string[] args)
{
    Console.WriteLine("Задайте счет 1:");
    Count count1 = Count.NewValue();
    Console.WriteLine(count1);
    Console.WriteLine("\nЗадайте счет 2:");
    Count count2 = Count.NewValue();
    Console.WriteLine(count2);

    while (true)
    {
        Console.WriteLine("Выберите действие: \n" +
        "1 - слияние счетов \n" +
        "2 - снятие денег со счета \n" +
        "3 - пополнение счета\n" +
        "4 - сравнение счетов \n" +
        "5 - начислить на счет +5% \n" +
        "0 - выход");

        int a;
        while (true)
        {
            string input = Console.ReadLine();

            try
            {
                a = int.Parse(input);
                if (a < 0 || a > 7)
                {
                    Console.WriteLine("Введите число в диапазоне от 0 до 7.");
                }
                else
                {
                    break;
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка: Введено некорректное число. Пожалуйста, попробуйте снова.");
            }
        }

        switch (a)
        {
            case 1:
                //Count sli = count1 + count2;
                Count sli = Count.Plus(count1, count2);
                Console.WriteLine(sli);
                break;
            case 2:
                while (true)
                {
                    Console.WriteLine("Введите с какого счета вы хотите снять деньги (1 или 2):");
                    int v = int.Parse(Console.ReadLine());
                    if (v == 1)
                    {
                        Console.WriteLine("Введите сколько вы хотите снять со счета 1:");
                        int m = int.Parse(Console.ReadLine());
                        count1 -= m;
                        Console.WriteLine(count1);
                        break;
                    }
                    else if (v == 2)
                    {
                        Console.WriteLine("Введите сколько вы хотите снять со счета 2:");
                        int m = int.Parse(Console.ReadLine());
                        count2 -= m;
                        Console.WriteLine(count2);
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Введите или 1 или 2!");
                        continue;
                    }
                            
                }
                break;
                   
            case 3:
                while (true)
                {
                    Console.WriteLine("Введите какой счет вы хотите пополнить (1 или 2):");
                    int v = int.Parse(Console.ReadLine());
                    if (v == 1)
                    {
                        Console.WriteLine("Введите на сколько вы хотите пополнить счет 1:");
                        int m = int.Parse(Console.ReadLine());
                        count1 += m;
                        Console.WriteLine(count1);
                        break;
                    }
                    else if (v == 2)
                    {
                        Console.WriteLine("Введите на сколько вы хотите пополнить счет 2:");
                        int m = int.Parse(Console.ReadLine());
                        count2 += m;
                        Console.WriteLine(count2);
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Введите или 1 или 2!");
                        continue;
                    }
                }
                break;
                                           
            case 4:
                if (count1 <= count2)
                    Console.WriteLine("Счет 2 больше");
                else if (count1 >= count2)
                    Console.WriteLine("Счет 1 больше");
                break;
            case 5:
                while (true)
                {
                    Console.WriteLine("Введите какой счет вы хотите пополнить (1 или 2):");
                    int v = int.Parse(Console.ReadLine());
                    if (v == 1)
                    {
                        Count countpr = +count1;
                        Console.WriteLine(countpr);
                        Console.WriteLine(50/100);
                        break;
                    }
                    else if (v == 2)
                    {
                        Count countpr = +count2;
                        Console.WriteLine(countpr);
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Введите или 1 или 2!");
                        continue;
                    }
                }
                break;
            case 0:
                return;
        }}}}}

