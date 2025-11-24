using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4
{

internal class Program
{
internal class Count<T> where T : struct, IComparable
{
    private T sum;
    private string mon;

    public T Sum
    {
        get { return sum; }
        set
        {
            sum = value;
        }
    }

    public string Mon
    {
        get { return mon; }
        set { mon = value; }
    }

    public Count(T sum, string mon)
    {
        this.Sum = sum;
        this.Mon = mon;
    }

    public static Count<T> NewValue()
    {
        while (true)
        {
            try
            {
                Console.WriteLine("Введите сумму:");
                T sumInput = (T)Convert.ChangeType(Console.ReadLine(), typeof(T));
                Console.WriteLine("Введите валюту:");
                string Mon = Console.ReadLine();
                return new Count<T>(sumInput, Mon);
            }
            catch (FormatException)
            {
                Console.WriteLine("Введите корректное число!");
            }
        }
    }
    public override string ToString()
    {
        return $"Сумма {Sum} валюта {Mon}";
    }

    public static Count<T> Plus(Count<T> a, Count<T> b)
    {
        if (a.Mon == b.Mon)
        {
            dynamic sumA = a.Sum;
            dynamic sumB = b.Sum;
            return new Count<T>(sumA + sumB, a.Mon);
        }
        else
        {
            Console.WriteLine("Валюта должна быть одинаковой!");
            return new Count<T>(default(T), "Ошибка");
        }
    }
    public static Count<T> operator +(Count<T> a, Count<T> b)
    {
        if (!a.Mon.Equals(b.Mon))
        {
            throw new InvalidOperationException("Валюта должна быть одинаковой!");
        }

        dynamic sumA = a.Sum;
        dynamic sumB = b.Sum;

        return new Count<T>(sumA + sumB, a.Mon);
    }

    public static Count<T> operator -(Count<T> a, double amount)
    {
        dynamic sumA = a.Sum;
        return new Count<T>(sumA - amount, a.Mon);
    }

    public static Count<T> operator +(Count<T> a, double amount)
    {
        dynamic sumA = a.Sum;
        return new Count<T>(sumA + amount, a.Mon);
    }

    public static bool operator >(Count<T> a, Count<T> b)
    {
        if (!a.Mon.Equals(b.Mon))
        {
            throw new InvalidOperationException("Валюта должна быть одинаковой!");
        }

        return a.Sum.CompareTo(b.Sum) > 0;
    }

    public static bool operator <(Count<T> a, Count<T> b)
    {
        if (!a.Mon.Equals(b.Mon))
        {
            throw new InvalidOperationException("Валюта должна быть одинаковой!");
        }

        return a.Sum.CompareTo(b.Sum) < 0;
    }

    public static Count<T> operator ++(Count<T> a)
    {
        dynamic sumA = a.Sum;
        double interest = sumA * 0.05; // 5% от суммы
        return new Count<T>(sumA + interest, a.Mon);
    }
        }
        static void Main(string[] args)
{
            Console.BackgroundColor = ConsoleColor.White;
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.Clear();
            Console.WriteLine("Задайте счет 1:");
    Count<double> count1 = Count<double>.NewValue();
    Console.WriteLine(count1);
    Console.WriteLine("\nЗадайте счет 2:");
    Count<double> count2 = Count<double>.NewValue();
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
                Count<double> sli = Count<double>.Plus(count1, count2);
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
                if (count1 < count2)
                    Console.WriteLine("Счет 2 больше");
                else if (count1 > count2)
                    Console.WriteLine("Счет 1 больше");
                break;
            case 5:
                while (true)
                {
                    Console.WriteLine("Введите какой счет вы хотите пополнить (1 или 2):");
                    int v = int.Parse(Console.ReadLine());
                    if (v == 1)
                    {
                        Count<double> countpr = ++count1;
                        Console.WriteLine(countpr);
                        Console.WriteLine(50/100);
                        break;
                    }
                    else if (v == 2)
                    {
                        Count<double> countpr = ++count2;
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

